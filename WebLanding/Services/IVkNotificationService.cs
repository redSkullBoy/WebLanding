namespace WebLanding.Services;

/// <summary>
/// Сервис отправки уведомлений через VK API (сообщения сообщества).
/// </summary>
public interface IVkNotificationService
{
    Task<NotificationResult> SendMessageAsync(string accessToken, string peerId, string message, CancellationToken cancellationToken = default);
}
