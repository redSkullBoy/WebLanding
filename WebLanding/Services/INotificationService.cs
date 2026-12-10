using WebLanding.Models;

namespace WebLanding.Services;

/// <summary>
/// Единый координатор уведомлений владельцу о новых заявках.
/// </summary>
public interface INotificationService
{
    Task NotifyNewLeadAsync(LeadRequest lead, CancellationToken cancellationToken = default);
}
