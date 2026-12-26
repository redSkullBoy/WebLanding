using System.Security.Claims;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebLanding.Data;
using WebLanding.Models;
using WebLanding.Services;
using WebLanding.ViewModel;

namespace WebLanding.Controllers;

public class AdminSettingsController(
    AppDbContext db,
    IImageStorageService imageStorage,
    ITelegramNotificationService telegramService,
    IVkNotificationService vkService,
    ILandingCacheService landingCache) : AdminBaseController(landingCache)
{
    [HttpGet]
    public async Task<IActionResult> Index()
    {
        var settings = await db.SiteSettings.AsNoTracking().FirstOrDefaultAsync()
            ?? new SiteSettings();

        var stats = imageStorage.GetUploadsStats();
        ViewBag.UploadsCount = stats.Count;
        ViewBag.UploadsSizeMb = stats.SizeMb;
        ViewBag.MustChangePassword = string.Equals(
            User.FindFirstValue("MustChangePassword"), "true", StringComparison.Ordinal);

        return View(settings);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Index(SiteSettings input)
    {
        var settings = await db.SiteSettings.FirstOrDefaultAsync();
        if (settings is null)
        {
            settings = new SiteSettings();
            db.SiteSettings.Add(settings);
        }

        settings.TelegramEnabled = input.TelegramEnabled;
        settings.TelegramBotToken = input.TelegramBotToken?.Trim();
        settings.TelegramChatId = input.TelegramChatId?.Trim();
        settings.VkEnabled = input.VkEnabled;
        settings.VkBotToken = input.VkBotToken?.Trim();
        settings.VkChatId = input.VkChatId?.Trim();

        await db.SaveChangesAsync();
        TempData["AdminMessage"] = "Настройки уведомлений (Telegram и ВКонтакте) сохранены.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> TestTelegram()
    {
        var settings = await db.SiteSettings.AsNoTracking().FirstOrDefaultAsync();
        if (settings is null || string.IsNullOrWhiteSpace(settings.TelegramBotToken) || string.IsNullOrWhiteSpace(settings.TelegramChatId))
        {
            TempData["AdminError"] = "Укажите токен бота и ID чата Telegram, затем сохраните настройки.";
            return RedirectToAction(nameof(Index));
        }

        var result = await telegramService.SendMessageAsync(
            settings.TelegramBotToken,
            settings.TelegramChatId,
            $"✅ Тестовое уведомление от сайта {settings.BrandName} {settings.BrandAccent} ({DateTime.Now:dd.MM.yyyy HH:mm}).");

        if (result.Success)
            TempData["AdminMessage"] = "Тестовое сообщение отправлено в Telegram.";
        else
            TempData["AdminError"] = $"Не удалось отправить в Telegram: {result.Error}";

        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> TestVk()
    {
        var settings = await db.SiteSettings.AsNoTracking().FirstOrDefaultAsync();
        if (settings is null || string.IsNullOrWhiteSpace(settings.VkBotToken) || string.IsNullOrWhiteSpace(settings.VkChatId))
        {
            TempData["AdminError"] = "Укажите токен сообщества и ID получателя/чата ВКонтакте, затем сохраните настройки.";
            return RedirectToAction(nameof(Index));
        }

        var result = await vkService.SendMessageAsync(
            settings.VkBotToken,
            settings.VkChatId,
            $"Тестовое уведомление от сайта {settings.BrandName} {settings.BrandAccent} ({DateTime.Now:dd.MM.yyyy HH:mm}).");

        TempData["AdminMessage"] = result.Success
            ? "Тестовое сообщение отправлено во ВКонтакте."
            : null;
        if (!result.Success)
            TempData["AdminError"] = $"Не удалось отправить во ВКонтакте: {result.Error}";

        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ChangePassword(ChangePasswordViewModel input)
    {
        if (!ModelState.IsValid)
        {
            SetFirstModelError("Проверьте корректность введённых паролей.");
            return RedirectToAction(nameof(Index));
        }

        var username = User.Identity?.Name;
        var user = string.IsNullOrWhiteSpace(username)
            ? null
            : await db.AdminUsers.FirstOrDefaultAsync(u => u.Username == username);

        if (user is null)
        {
            TempData["AdminError"] = "Учётная запись администратора не найдена.";
            return RedirectToAction(nameof(Index));
        }

        if (!string.Equals(user.Password, input.CurrentPassword, StringComparison.Ordinal))
        {
            TempData["AdminError"] = "Текущий пароль указан неверно.";
            return RedirectToAction(nameof(Index));
        }

        if (string.Equals(input.CurrentPassword, input.NewPassword, StringComparison.Ordinal))
        {
            TempData["AdminError"] = "Новый пароль должен отличаться от текущего.";
            return RedirectToAction(nameof(Index));
        }

        user.Password = input.NewPassword;
        user.MustChangePassword = false;
        user.SecurityStamp = Guid.NewGuid().ToString("N");
        await db.SaveChangesAsync();

        await AdminAuthHelper.SignInAdminAsync(HttpContext, user, isPersistent: false);

        TempData["AdminMessage"] = "Пароль администратора успешно обновлён, все остальные сессии завершены.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CleanupUnusedUploads()
    {
        var result = await imageStorage.CleanupUnusedUploadsAsync();
        if (!result.DirectoryExists)
        {
            TempData["AdminMessage"] = "Папка загрузок пуста.";
            return RedirectToAction(nameof(Index));
        }

        TempData["AdminMessage"] = result.DeletedCount > 0
            ? $"Удалено неиспользуемых файлов: {result.DeletedCount} (освобождено {result.FreedMb} МБ)."
            : "Неиспользуемых файлов не найдено.";

        return RedirectToAction(nameof(Index));
    }
}
