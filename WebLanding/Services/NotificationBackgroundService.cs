using Microsoft.EntityFrameworkCore;
using WebLanding.Data;

namespace WebLanding.Services;

/// <summary>
/// Фоновый обработчик очереди уведомлений. Очередь хранится в БД (outbox-поля LeadRequests):
/// ожидающие заявки переживают перезапуск и распределяются между экземплярами приложения
/// атомарным захватом через UPDATE с условием. До 2 попыток с паузой 2 секунды.
/// </summary>
public class NotificationBackgroundService(
    IServiceScopeFactory scopeFactory,
    ILogger<NotificationBackgroundService> logger) : BackgroundService
{
    private const int MaxAttempts = 2;
    private const int BatchSize = 10;
    private static readonly TimeSpan PollInterval = TimeSpan.FromSeconds(2);
    private static readonly TimeSpan RetryDelay = TimeSpan.FromSeconds(2);
    private static readonly TimeSpan LockDuration = TimeSpan.FromSeconds(30);

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                var processed = await ProcessBatchAsync(stoppingToken);
                if (processed > 0)
                    continue;
            }
            catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
            {
                return;
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Ошибка фоновой обработки очереди уведомлений.");
            }

            try
            {
                await Task.Delay(PollInterval, stoppingToken);
            }
            catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
            {
                return;
            }
        }
    }

    private async Task<int> ProcessBatchAsync(CancellationToken cancellationToken)
    {
        await using var scope = scopeFactory.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        var notifications = scope.ServiceProvider.GetRequiredService<INotificationService>();

        var now = DateTime.UtcNow;
        var candidates = await db.LeadRequests.AsNoTracking()
            .Where(l => l.NotificationProcessedAtUtc == null &&
                        (l.NotificationNextAttemptAtUtc == null || l.NotificationNextAttemptAtUtc <= now) &&
                        (l.NotificationLockedUntilUtc == null || l.NotificationLockedUntilUtc <= now))
            .OrderBy(l => l.Id)
            .Take(BatchSize)
            .Select(l => l.Id)
            .ToListAsync(cancellationToken);

        var processed = 0;
        foreach (var leadId in candidates)
        {
            var lockUntil = DateTime.UtcNow.Add(LockDuration);
            var claimed = await db.LeadRequests
                .Where(l => l.Id == leadId &&
                            l.NotificationProcessedAtUtc == null &&
                            (l.NotificationNextAttemptAtUtc == null || l.NotificationNextAttemptAtUtc <= now) &&
                            (l.NotificationLockedUntilUtc == null || l.NotificationLockedUntilUtc <= now))
                .ExecuteUpdateAsync(setters => setters
                    .SetProperty(l => l.NotificationLockedUntilUtc, lockUntil)
                    .SetProperty(l => l.NotificationAttempts, l => l.NotificationAttempts + 1),
                    cancellationToken);

            if (claimed == 0)
                continue;

            processed++;

            var lead = await db.LeadRequests.AsNoTracking()
                .FirstOrDefaultAsync(l => l.Id == leadId, cancellationToken);
            if (lead is null)
                continue;

            var attempt = lead.NotificationAttempts;
            try
            {
                var result = await notifications.NotifyNewLeadAsync(lead, cancellationToken);
                if (result.Success)
                {
                    await MarkProcessedAsync(db, leadId, cancellationToken);
                    continue;
                }

                if (attempt >= MaxAttempts)
                {
                    logger.LogError("Не удалось отправить уведомление по заявке #{LeadId} после {Attempts} попыток: {Error}.", leadId, MaxAttempts, result.Error);
                    await MarkProcessedAsync(db, leadId, cancellationToken);
                }
                else
                {
                    logger.LogWarning("Не удалось отправить уведомление по заявке #{LeadId} (попытка {Attempt}/{Attempts}): {Error}.", leadId, attempt, MaxAttempts, result.Error);
                    await ScheduleRetryAsync(db, leadId, cancellationToken);
                }
            }
            catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
            {
                await ReleaseLockWithoutConsumingAttemptAsync(leadId);
                return processed;
            }
            catch (Exception ex)
            {
                if (attempt >= MaxAttempts)
                {
                    logger.LogError(ex, "Ошибка фоновой отправки уведомления по заявке #{LeadId} после {Attempts} попыток.", leadId, MaxAttempts);
                    await MarkProcessedAsync(db, leadId, cancellationToken);
                }
                else
                {
                    logger.LogWarning(ex, "Ошибка фоновой отправки уведомления по заявке #{LeadId} (попытка {Attempt}/{Attempts}).", leadId, attempt, MaxAttempts);
                    await ScheduleRetryAsync(db, leadId, cancellationToken);
                }
            }
        }

        return processed;
    }

    private static Task<int> MarkProcessedAsync(AppDbContext db, int leadId, CancellationToken cancellationToken) =>
        db.LeadRequests
            .Where(l => l.Id == leadId)
            .ExecuteUpdateAsync(setters => setters
                .SetProperty(l => l.NotificationProcessedAtUtc, DateTime.UtcNow)
                .SetProperty(l => l.NotificationLockedUntilUtc, (DateTime?)null),
                cancellationToken);

    private static Task<int> ScheduleRetryAsync(AppDbContext db, int leadId, CancellationToken cancellationToken)
    {
        var nextAttempt = DateTime.UtcNow.Add(RetryDelay);
        return db.LeadRequests
            .Where(l => l.Id == leadId)
            .ExecuteUpdateAsync(setters => setters
                .SetProperty(l => l.NotificationLockedUntilUtc, (DateTime?)null)
                .SetProperty(l => l.NotificationNextAttemptAtUtc, nextAttempt),
                cancellationToken);
    }

    private async Task ReleaseLockWithoutConsumingAttemptAsync(int leadId)
    {
        try
        {
            await using var scope = scopeFactory.CreateAsyncScope();
            var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
            await db.LeadRequests
                .Where(l => l.Id == leadId)
                .ExecuteUpdateAsync(setters => setters
                    .SetProperty(l => l.NotificationLockedUntilUtc, (DateTime?)null)
                    .SetProperty(l => l.NotificationAttempts, l => l.NotificationAttempts - 1));
        }
        catch (Exception ex)
        {
            logger.LogWarning(ex, "Не удалось снять блокировку очереди уведомлений для заявки #{LeadId} при остановке.", leadId);
        }
    }
}
