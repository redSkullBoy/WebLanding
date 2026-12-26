using System.Text.Json;

namespace WebLanding.Services;

/// <summary>
/// Отправляет уведомления владельцу через официальный VK API (messages.send от имени бота сообщества).
/// </summary>
public class VkNotificationService(
    IHttpClientFactory httpClientFactory,
    ILogger<VkNotificationService> logger) : IVkNotificationService
{
    private const string VkApiVersion = "5.199";

    public async Task<NotificationResult> SendMessageAsync(string accessToken, string peerId, string message, CancellationToken cancellationToken = default)
    {
        var token = accessToken?.Trim() ?? string.Empty;
        if (string.IsNullOrWhiteSpace(token) || string.IsNullOrWhiteSpace(peerId))
            return new NotificationResult(false, "Не указан ключ доступа или ID получателя.");

        try
        {
            var client = httpClientFactory.CreateClient("VkBot");
            using var content = new FormUrlEncodedContent(new Dictionary<string, string>
            {
                ["access_token"] = token,
                ["peer_id"] = peerId.Trim(),
                ["random_id"] = Random.Shared.Next(1, int.MaxValue).ToString(),
                ["message"] = message,
                ["v"] = VkApiVersion
            });

            using var response = await client.PostAsync("https://api.vk.com/method/messages.send", content, cancellationToken);
            var body = await response.Content.ReadAsStringAsync(cancellationToken);

            if (!response.IsSuccessStatusCode)
            {
                logger.LogWarning("VK API вернул HTTP {StatusCode}: {Body}", (int)response.StatusCode, Redact(body, token));
                return new NotificationResult(false, $"HTTP {(int)response.StatusCode}");
            }

            // VK API возвращает HTTP 200 даже при ошибке авторизации/параметров, проверяем поле error в JSON
            using var doc = JsonDocument.Parse(body);
            if (doc.RootElement.TryGetProperty("error", out var errorElement))
            {
                var errorMsg = errorElement.TryGetProperty("error_msg", out var msgProp)
                    ? msgProp.GetString()
                    : errorElement.ToString();
                var errorText = errorElement.ToString();
                logger.LogWarning("VK API вернул ошибку: {Error}", Redact(errorText, token));
                var safeErrorMsg = Redact(errorMsg ?? errorText, token);
                return new NotificationResult(false, string.IsNullOrWhiteSpace(safeErrorMsg) ? "Ошибка VK API." : safeErrorMsg);
            }

            return new NotificationResult(true);
        }
        catch (Exception ex)
        {
            logger.LogError("Ошибка при отправке уведомления во ВКонтакте: {Error}", Redact(ex.ToString(), token));
            var error = Redact(ex.Message, token);
            return new NotificationResult(false, string.IsNullOrWhiteSpace(error) ? "Ошибка сети при обращении к VK API." : error);
        }
    }

    private static string Redact(string? value, string token)
    {
        if (string.IsNullOrEmpty(value))
            return string.Empty;
        return string.IsNullOrEmpty(token) ? value : value.Replace(token, "***", StringComparison.Ordinal);
    }
}
