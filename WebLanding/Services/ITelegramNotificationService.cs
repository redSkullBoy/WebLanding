namespace WebLanding.Services;

/// <summary>
/// Сервис отправки уведомлений через Telegram Bot API.
/// </summary>
public interface ITelegramNotificationService
{
    Task<NotificationResult> SendMessageAsync(string botToken, string chatId, string message, CancellationToken cancellationToken = default);
}
