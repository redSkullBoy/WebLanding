using System.Threading.Channels;
using WebLanding.Models;

namespace WebLanding.Services;

/// <summary>
/// Потокобезопасная очередь заявок для фоновой отправки уведомлений владельцу.
/// </summary>
public class NotificationBackgroundQueue
{
    private readonly Channel<LeadRequest> _channel = Channel.CreateUnbounded<LeadRequest>(
        new UnboundedChannelOptions { SingleReader = true });

    public void Enqueue(LeadRequest lead) => _channel.Writer.TryWrite(lead);

    public IAsyncEnumerable<LeadRequest> ReadAllAsync(CancellationToken cancellationToken) =>
        _channel.Reader.ReadAllAsync(cancellationToken);
}

/// <summary>
/// Фоновый обработчик очереди уведомлений (не задерживает ответ клиенту при отправке формы).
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
            try
            {
                await using var scope = scopeFactory.CreateAsyncScope();
                var notifications = scope.ServiceProvider.GetRequiredService<INotificationService>();
                await notifications.NotifyNewLeadAsync(lead, stoppingToken);
            }
            catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
            {
                break;
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Ошибка фоновой отправки уведомления по заявке #{LeadId}.", lead.Id);
            }
        }
    }
}
