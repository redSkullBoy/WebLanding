using WebLanding.Models;

namespace WebLanding.Services;

/// <summary>
/// Результат отправки уведомления во внешний канал.
/// </summary>
public record NotificationResult(bool Success, string? Error = null);

/// <summary>
/// Единый координатор уведомлений владельцу о новых заявках.
/// </summary>
public interface INotificationService
{
    Task<NotificationResult> NotifyNewLeadAsync(LeadRequest lead, CancellationToken cancellationToken = default);
}
