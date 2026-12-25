using System.Threading.Channels;
using WebLanding.Models;

namespace WebLanding.Services;

/// <summary>
/// Потокобезопасная ограниченная очередь заявок для фоновой отправки уведомлений владельцу.
/// </summary>
public class NotificationBackgroundQueue
{
    private readonly Channel<LeadRequest> _channel = Channel.CreateBounded<LeadRequest>(
        new BoundedChannelOptions(500)
        {
            SingleReader = true,
            FullMode = BoundedChannelFullMode.DropOldest
        });

    public void Enqueue(LeadRequest lead) => _channel.Writer.TryWrite(lead);

    public IAsyncEnumerable<LeadRequest> ReadAllAsync(CancellationToken cancellationToken) =>
        _channel.Reader.ReadAllAsync(cancellationToken);
}

/// <summary>
/// Фоновый обработчик очереди уведомлений с повторной попыткой при временном сбое.
/// </summary>
public class NotificationBackgroundService(
    NotificationBackgroundQueue queue,
    IServiceScopeFactory scopeFactory,
    ILogger<NotificationBackgroundService> logger) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        await foreach (var lead in queue.ReadAllAsync(stoppingToken))
        {
            const int maxAttempts = 2;
            for (var attempt = 1; attempt <= maxAttempts; attempt++)
            {
                try
                {
                    await using var scope = scopeFactory.CreateAsyncScope();
                    var notifications = scope.ServiceProvider.GetRequiredService<INotificationService>();
                    var result = await notifications.NotifyNewLeadAsync(lead, stoppingToken);
                    if (result.Success)
                        break;

                    if (attempt == maxAttempts)
                    {
                        logger.LogError("Не удалось отправить уведомление по заявке #{LeadId} после {Attempts} попыток: {Error}.", lead.Id, maxAttempts, result.Error);
                        break;
                    }

                    logger.LogWarning("Не удалось отправить уведомление по заявке #{LeadId} (попытка {Attempt}/{Attempts}): {Error}.", lead.Id, attempt, maxAttempts, result.Error);
                    await Task.Delay(TimeSpan.FromSeconds(2), stoppingToken);
                }
                catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
                {
                    return;
                }
                catch (Exception ex)
                {
                    if (attempt == maxAttempts)
                    {
                        logger.LogError(ex, "Ошибка фоновой отправки уведомления по заявке #{LeadId} после {Attempts} попыток.", lead.Id, maxAttempts);
                        break;
                    }

                    logger.LogWarning(ex, "Ошибка фоновой отправки уведомления по заявке #{LeadId} (попытка {Attempt}/{Attempts}).", lead.Id, attempt, maxAttempts);
                    await Task.Delay(TimeSpan.FromSeconds(2), stoppingToken);
                }
            }
        }
    }
}
