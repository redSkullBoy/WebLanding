using System.Net.Http.Json;
using System.Text.Json;

namespace WebLanding.Services;

/// <summary>
/// Отправляет уведомления владельцу через официальный Telegram Bot API (sendMessage).
/// </summary>
public class TelegramNotificationService(
    IHttpClientFactory httpClientFactory,
    ILogger<TelegramNotificationService> logger) : ITelegramNotificationService
{
    public async Task<NotificationResult> SendMessageAsync(string botToken, string chatId, string message, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(botToken) || string.IsNullOrWhiteSpace(chatId))
            return new NotificationResult(false, "Не указан токен бота или ID чата.");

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
            var body = await response.Content.ReadAsStringAsync(cancellationToken);

            if (!response.IsSuccessStatusCode)
            {
                var description = TryExtractDescription(body) ?? $"HTTP {(int)response.StatusCode}";
                logger.LogWarning("Telegram Bot API вернул статус {StatusCode}: {Body}", (int)response.StatusCode, body);
                return new NotificationResult(false, description);
            }

            return new NotificationResult(true);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Ошибка при отправке уведомления в Telegram.");
            return new NotificationResult(false, ex.Message);
        }
    }

    private static string? TryExtractDescription(string body)
    {
        try
        {
            using var doc = JsonDocument.Parse(body);
            if (doc.RootElement.TryGetProperty("description", out var desc))
                return desc.GetString();
        }
        catch
        {
            // Игнорируем не-JSON ответы
        }
        return null;
    }
}
