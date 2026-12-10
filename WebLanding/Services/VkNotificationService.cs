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

    public async Task SendMessageAsync(string accessToken, string peerId, string message, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(accessToken) || string.IsNullOrWhiteSpace(peerId))
            return;

        try
        {
            var client = httpClientFactory.CreateClient("VkBot");
            using var content = new FormUrlEncodedContent(new Dictionary<string, string>
            {
                ["access_token"] = accessToken.Trim(),
                ["peer_id"] = peerId.Trim(),
                ["random_id"] = Random.Shared.Next(1, int.MaxValue).ToString(),
                ["message"] = message,
                ["v"] = VkApiVersion
            });

            using var response = await client.PostAsync("https://api.vk.com/method/messages.send", content, cancellationToken);
            var body = await response.Content.ReadAsStringAsync(cancellationToken);

            if (!response.IsSuccessStatusCode)
            {
                logger.LogWarning("VK API вернул HTTP {StatusCode}: {Body}", (int)response.StatusCode, body);
                return;
            }

            // VK API возвращает HTTP 200 даже при ошибке авторизации/параметров, проверяем поле error в JSON
            using var doc = JsonDocument.Parse(body);
            if (doc.RootElement.TryGetProperty("error", out var errorElement))
            {
                logger.LogWarning("VK API вернул ошибку: {Error}", errorElement.ToString());
            }
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Ошибка при отправке уведомления во ВКонтакте.");
        }
    }
}
