using System.Text;
using Microsoft.EntityFrameworkCore;
using WebLanding.Data;
using WebLanding.Models;

namespace WebLanding.Services;

/// <summary>
/// Формирует текст уведомления о новой заявке и отправляет его в включённые каналы (Telegram и/или ВКонтакте).
/// </summary>
public class NotificationService(
    AppDbContext db,
    ITelegramNotificationService telegramService,
    IVkNotificationService vkService,
    ITokenProtector tokenProtector,
    IAppTimeService appTime) : INotificationService
{
    public async Task<NotificationResult> NotifyNewLeadAsync(LeadRequest lead, CancellationToken cancellationToken = default)
    {
        var settings = await db.SiteSettings.AsNoTracking().FirstOrDefaultAsync(cancellationToken);
        if (settings is null)
            return new NotificationResult(true);

        var message = BuildMessage(lead, settings, appTime);
        var telegramToken = tokenProtector.Unprotect(settings.TelegramBotToken);
        var vkToken = tokenProtector.Unprotect(settings.VkBotToken);
        var tasks = new List<Task<NotificationResult>>();

        if (settings.TelegramEnabled &&
            !string.IsNullOrWhiteSpace(telegramToken) &&
            !string.IsNullOrWhiteSpace(settings.TelegramChatId))
        {
            tasks.Add(telegramService.SendMessageAsync(
                telegramToken,
                settings.TelegramChatId,
                message,
                cancellationToken));
        }

        if (settings.VkEnabled &&
            !string.IsNullOrWhiteSpace(vkToken) &&
            !string.IsNullOrWhiteSpace(settings.VkChatId))
        {
            tasks.Add(vkService.SendMessageAsync(
                vkToken,
                settings.VkChatId,
                message,
                cancellationToken));
        }

        if (tasks.Count == 0)
            return new NotificationResult(true);

        var results = await Task.WhenAll(tasks);
        var errors = results
            .Where(r => !r.Success)
            .Select(r => r.Error ?? "Неизвестная ошибка отправки.")
            .ToArray();

        return errors.Length == 0
            ? new NotificationResult(true)
            : new NotificationResult(false, string.Join("; ", errors));
    }

    private static string BuildMessage(LeadRequest lead, SiteSettings settings, IAppTimeService appTime)
    {
        var sb = new StringBuilder();
        var brand = $"{settings.BrandName} {settings.BrandAccent}".Trim();
        sb.AppendLine($"🔔 Новая заявка #{lead.Id} ({brand})");
        sb.AppendLine($"👤 Имя: {lead.Name}");
        sb.AppendLine($"📞 Телефон: {lead.Phone}");

        if (!string.IsNullOrWhiteSpace(lead.Service))
            sb.AppendLine($"🛠 Услуга: {lead.Service}");

        if (!string.IsNullOrWhiteSpace(lead.ExtraInfo))
        {
            var extraLabel = string.IsNullOrWhiteSpace(settings.ExtraFieldLabel)
                ? "Доп. информация"
                : settings.ExtraFieldLabel;
            sb.AppendLine($"📋 {extraLabel}: {lead.ExtraInfo}");
        }

        if (!string.IsNullOrWhiteSpace(lead.Comment))
            sb.AppendLine($"💬 Комментарий: {lead.Comment}");

        sb.Append($"🕒 Время: {appTime.ToAppTime(lead.CreatedAtUtc):dd.MM.yyyy HH:mm}");
        return sb.ToString();
    }
}
