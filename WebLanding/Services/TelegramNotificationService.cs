using System.Net.Http.Json;

namespace WebLanding.Services;

/// <summary>
/// Отправляет уведомления владельцу через официальный Telegram Bot API (sendMessage).
/// </summary>
public class TelegramNotificationService(
    IHttpClientFactory httpClientFactory,
    ILogger<TelegramNotificationService> logger) : ITelegramNotificationService
{
    public async Task SendMessageAsync(string botToken, string chatId, string message, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(botToken) || string.IsNullOrWhiteSpace(chatId))
            return;

        try
        {
            var client = httpClientFactory.CreateClient("TelegramBot");
            var url = $"https://api.telegram.org/bot{botToken.Trim()}/sendMessage";

            var payload = new
            {
                chat_id = chatId.Trim(),
                text = message
            };

            using var response = await client.PostAsJsonAsync(url, payload, cancellationToken);
            if (!response.IsSuccessStatusCode)
            {
                var body = await response.Content.ReadAsStringAsync(cancellationToken);
                logger.LogWarning("Telegram Bot API вернул статус {StatusCode}: {Body}", (int)response.StatusCode, body);
            }
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Ошибка при отправке уведомления в Telegram.");
        }
    }
}
