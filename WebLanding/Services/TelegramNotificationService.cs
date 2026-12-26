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
        var token = botToken?.Trim() ?? string.Empty;
        if (string.IsNullOrWhiteSpace(token) || string.IsNullOrWhiteSpace(chatId))
            return new NotificationResult(false, "Не указан токен бота или ID чата.");

        try
        {
            var client = httpClientFactory.CreateClient("TelegramBot");
            var url = $"https://api.telegram.org/bot{token}/sendMessage";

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
                logger.LogWarning("Telegram Bot API вернул статус {StatusCode}: {Body}", (int)response.StatusCode, Redact(body, token));
                return new NotificationResult(false, Redact(description, token));
            }

            return new NotificationResult(true);
        }
        catch (Exception ex)
        {
            logger.LogError("Ошибка при отправке уведомления в Telegram: {Error}", Redact(ex.ToString(), token));
            var error = Redact(ex.Message, token);
            return new NotificationResult(false, string.IsNullOrWhiteSpace(error) ? "Ошибка сети при обращении к Telegram API." : error);
        }
    }

    private static string Redact(string? value, string token)
    {
        if (string.IsNullOrEmpty(value))
            return string.Empty;
        return string.IsNullOrEmpty(token) ? value : value.Replace(token, "***", StringComparison.Ordinal);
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
