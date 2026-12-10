using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebLanding.Data;
using WebLanding.Models;
using WebLanding.Services;
using WebLanding.ViewModel;

namespace WebLanding.Controllers;

[Authorize]
public class AdminController(
    AppDbContext db,
    IWebHostEnvironment env,
    ITelegramNotificationService telegramService,
    IVkNotificationService vkService) : Controller
{
    private static readonly HashSet<string> AllowedImageExtensions = new(StringComparer.OrdinalIgnoreCase)
    {
        ".jpg", ".jpeg", ".png", ".webp", ".gif"
    };

    [HttpGet]
    public async Task<IActionResult> Index(LeadStatus? status = null)
    {
        var allLeads = await db.LeadRequests.AsNoTracking()
            .OrderByDescending(l => l.CreatedAtUtc)
            .ToListAsync();

        var extraLabel = await db.SiteSettings.AsNoTracking()
            .Select(s => s.ExtraFieldLabel)
            .FirstOrDefaultAsync();

        var filtered = status.HasValue
            ? allLeads.Where(l => l.Status == status.Value).ToList()
            : allLeads;

        var model = new AdminLeadsViewModel
        {
            SelectedStatus = status,
            Leads = filtered,
            TotalCount = allLeads.Count,
            NewCount = allLeads.Count(l => l.Status == LeadStatus.New),
            InProgressCount = allLeads.Count(l => l.Status == LeadStatus.InProgress),
            CompletedCount = allLeads.Count(l => l.Status == LeadStatus.Completed),
            CancelledCount = allLeads.Count(l => l.Status == LeadStatus.Cancelled),
            ExtraFieldLabel = string.IsNullOrWhiteSpace(extraLabel) ? "Доп. информация" : extraLabel
        };

        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> UpdateLeadStatus(int id, LeadStatus status, LeadStatus? filterStatus = null)
    {
        var lead = await db.LeadRequests.FindAsync(id);
        if (lead is not null)
        {
            lead.Status = status;
            await db.SaveChangesAsync();
            TempData["AdminMessage"] = $"Статус заявки #{id} обновлён.";
        }

        return RedirectToAction(nameof(Index), new { status = filterStatus });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteLead(int id, LeadStatus? filterStatus = null)
    {
        var lead = await db.LeadRequests.FindAsync(id);
        if (lead is not null)
        {
            db.LeadRequests.Remove(lead);
            await db.SaveChangesAsync();
            TempData["AdminMessage"] = $"Заявка #{id} удалена.";
        }

        return RedirectToAction(nameof(Index), new { status = filterStatus });
    }

    // =========================================================================
    // Настройки сайта и ботов (Telegram / ВКонтакте)
    // =========================================================================

    [HttpGet]
    public async Task<IActionResult> Settings()
    {
        var settings = await db.SiteSettings.AsNoTracking().FirstOrDefaultAsync()
            ?? new SiteSettings();
        return View(settings);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Settings(SiteSettings input)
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
        return RedirectToAction(nameof(Settings));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> TestTelegram()
    {
        var settings = await db.SiteSettings.AsNoTracking().FirstOrDefaultAsync();
        if (settings is null || string.IsNullOrWhiteSpace(settings.TelegramBotToken) || string.IsNullOrWhiteSpace(settings.TelegramChatId))
        {
            TempData["AdminError"] = "Укажите токен бота и ID чата Telegram, затем сохраните настройки.";
            return RedirectToAction(nameof(Settings));
        }

        await telegramService.SendMessageAsync(
            settings.TelegramBotToken,
            settings.TelegramChatId,
            $"✅ Тестовое уведомление от сайта {settings.BrandName} {settings.BrandAccent} ({DateTime.Now:dd.MM.yyyy HH:mm}).");

        TempData["AdminMessage"] = "Тестовое сообщение отправлено в Telegram (проверьте чат или логи при ошибке).";
        return RedirectToAction(nameof(Settings));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> TestVk()
    {
        var settings = await db.SiteSettings.AsNoTracking().FirstOrDefaultAsync();
        if (settings is null || string.IsNullOrWhiteSpace(settings.VkBotToken) || string.IsNullOrWhiteSpace(settings.VkChatId))
        {
            TempData["AdminError"] = "Укажите токен сообщества и ID получателя/чата ВКонтакте, затем сохраните настройки.";
            return RedirectToAction(nameof(Settings));
        }

        await vkService.SendMessageAsync(
            settings.VkBotToken,
            settings.VkChatId,
            $"Тестовое уведомление от сайта {settings.BrandName} {settings.BrandAccent} ({DateTime.Now:dd.MM.yyyy HH:mm}).");

        TempData["AdminMessage"] = "Тестовое сообщение отправлено во ВКонтакте (проверьте диалог или логи при ошибке).";
        return RedirectToAction(nameof(Settings));
    }

    // =========================================================================
    // Управление контентом сайта (Услуги, Фото, Почему мы, FAQ, Отзывы, Статистика)
    // =========================================================================

    [HttpGet]
    public async Task<IActionResult> Content()
    {
        var model = new AdminContentViewModel
        {
            Settings = await db.SiteSettings.AsNoTracking().FirstOrDefaultAsync() ?? new SiteSettings(),
            Services = await db.Services.AsNoTracking().OrderBy(x => x.SortOrder).ToListAsync(),
            Gallery = await db.GalleryPhotos.AsNoTracking().OrderBy(x => x.SortOrder).ToListAsync(),
            Advantages = await db.Advantages.AsNoTracking().OrderBy(x => x.SortOrder).ToListAsync(),
            Faqs = await db.Faqs.AsNoTracking().OrderBy(x => x.SortOrder).ToListAsync(),
            Reviews = await db.Reviews.AsNoTracking().OrderBy(x => x.SortOrder).ToListAsync(),
            Stats = await db.StatItems.AsNoTracking().OrderBy(x => x.SortOrder).ToListAsync(),
            SocialLinks = await db.SocialLinks.AsNoTracking().OrderBy(x => x.SortOrder).ThenBy(x => x.Id).ToListAsync()
        };
        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> SaveSiteTexts(
        [Bind(Prefix = "Settings")] SiteSettings input,
        IFormFile? heroImageFile,
        IFormFile? aboutMainImageFile,
        IFormFile? aboutSmallImageFile)
    {
        var settings = await db.SiteSettings.FirstOrDefaultAsync();
        if (settings is null)
        {
            settings = new SiteSettings();
            db.SiteSettings.Add(settings);
        }

        var uploadedHero = await SaveUploadedImageAsync(heroImageFile);
        if (uploadedHero is not null) input.HeroImagePath = uploadedHero;

        var uploadedAboutMain = await SaveUploadedImageAsync(aboutMainImageFile);
        if (uploadedAboutMain is not null) input.AboutMainImagePath = uploadedAboutMain;

        var uploadedAboutSmall = await SaveUploadedImageAsync(aboutSmallImageFile);
        if (uploadedAboutSmall is not null) input.AboutSmallImagePath = uploadedAboutSmall;

        // Метаданные и бренд
        settings.PageTitle = input.PageTitle;
        settings.MetaDescription = input.MetaDescription;
        settings.BrandName = input.BrandName;
        settings.BrandAccent = input.BrandAccent;
        settings.BrandShortLetter = input.BrandShortLetter;
        settings.HeaderBookButtonText = input.HeaderBookButtonText;
        settings.CopyrightText = input.CopyrightText;

        // Hero
        settings.HeroEyebrow = input.HeroEyebrow;
        settings.HeroEyebrowLocation = input.HeroEyebrowLocation;
        settings.HeroTitle = input.HeroTitle;
        settings.HeroTitleMuted = input.HeroTitleMuted;
        settings.HeroTitleEnding = input.HeroTitleEnding;
        settings.HeroLead = input.HeroLead;
        settings.HeroPrimaryButtonText = input.HeroPrimaryButtonText;
        settings.HeroCallButtonText = input.HeroCallButtonText;
        settings.HeroNote = input.HeroNote;
        settings.HeroImagePath = input.HeroImagePath;
        settings.HeroImageAlt = input.HeroImageAlt;
        settings.HeroSideCaption = input.HeroSideCaption;
        settings.RatingBadgeValue = input.RatingBadgeValue;
        settings.RatingBadgeLabel = input.RatingBadgeLabel;

        // Заголовки разделов и блок «О нас»
        settings.ServicesEyebrow = input.ServicesEyebrow;
        settings.ServicesToplineNote = input.ServicesToplineNote;
        settings.ServicesTitle = input.ServicesTitle;
        settings.ServicesTitleMuted = input.ServicesTitleMuted;
        settings.ServicesSubtitle = input.ServicesSubtitle;

        settings.AboutEyebrow = input.AboutEyebrow;
        settings.AboutToplineNote = input.AboutToplineNote;
        settings.AboutTitle = input.AboutTitle;
        settings.AboutTitleMuted = input.AboutTitleMuted;
        settings.AboutLead = input.AboutLead;
        settings.AboutDescription = input.AboutDescription;
        settings.AboutMainImagePath = input.AboutMainImagePath;
        settings.AboutMainImageAlt = input.AboutMainImageAlt;
        settings.AboutSmallImagePath = input.AboutSmallImagePath;
        settings.AboutSmallImageAlt = input.AboutSmallImageAlt;
        settings.AboutStampNumber = input.AboutStampNumber;
        settings.AboutStampLabel = input.AboutStampLabel;
        settings.AboutTagsRaw = input.AboutTagsRaw;
        settings.AboutLinkText = input.AboutLinkText;

        settings.GalleryEyebrow = input.GalleryEyebrow;
        settings.GalleryToplineNote = input.GalleryToplineNote;
        settings.GalleryTitle = input.GalleryTitle;
        settings.GalleryTitleMuted = input.GalleryTitleMuted;
        settings.GallerySubtitle = input.GallerySubtitle;

        settings.WhyEyebrow = input.WhyEyebrow;
        settings.WhyToplineNote = input.WhyToplineNote;
        settings.WhyTitle = input.WhyTitle;
        settings.WhyTitleAccent = input.WhyTitleAccent;
        settings.WhySubtitle = input.WhySubtitle;

        settings.FaqEyebrow = input.FaqEyebrow;
        settings.FaqTitle = input.FaqTitle;
        settings.FaqTitleMuted = input.FaqTitleMuted;
        settings.FaqSubtitle = input.FaqSubtitle;
        settings.FaqButtonText = input.FaqButtonText;

        settings.ReviewsEyebrow = input.ReviewsEyebrow;
        settings.ReviewsToplineNote = input.ReviewsToplineNote;
        settings.ReviewsTitle = input.ReviewsTitle;
        settings.ReviewsTitleMuted = input.ReviewsTitleMuted;
        settings.ReviewsSubtitle = input.ReviewsSubtitle;
        settings.RatingScore = input.RatingScore;
        settings.RatingSummaryText = input.RatingSummaryText;
        settings.RatingSourceText = input.RatingSourceText;
        settings.ExternalReviewsUrl = input.ExternalReviewsUrl;
        settings.ReviewsBottomNote = input.ReviewsBottomNote;
        settings.ReviewsBottomLinkText = input.ReviewsBottomLinkText;

        // Контакты и CTA
        settings.CtaEyebrow = input.CtaEyebrow;
        settings.CtaTitle = input.CtaTitle;
        settings.CtaDescription = input.CtaDescription;
        settings.CtaButtonText = input.CtaButtonText;
        settings.CtaOrbitCaption = input.CtaOrbitCaption;
        settings.Address = input.Address;
        settings.AddressShort = input.AddressShort;
        settings.MapUrl = input.MapUrl;
        settings.WorkingHours = input.WorkingHours;
        settings.Phone = input.Phone;
        settings.PhoneRaw = input.PhoneRaw;
        settings.WebsiteText = input.WebsiteText;
        settings.WebsiteUrl = input.WebsiteUrl;
        settings.ContactBookButtonText = input.ContactBookButtonText;

        // Модалка записи
        settings.ModalKicker = input.ModalKicker;
        settings.ModalTitle = input.ModalTitle;
        settings.ModalTitleMuted = input.ModalTitleMuted;
        settings.ModalDescription = input.ModalDescription;
        settings.ExtraFieldLabel = input.ExtraFieldLabel;
        settings.ExtraFieldPlaceholder = input.ExtraFieldPlaceholder;
        settings.ModalSuccessTitle = input.ModalSuccessTitle;
        settings.ModalSuccessMessage = input.ModalSuccessMessage;

        await db.SaveChangesAsync();
        TempData["AdminMessage"] = "Тексты, контакты и изображения сайта сохранены.";
        return RedirectToAction(nameof(Content));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> SaveService(ServiceItem input, IFormFile? imageFile)
    {
        var uploaded = await SaveUploadedImageAsync(imageFile);
        if (input.Id == 0)
        {
            if (uploaded is not null) input.ImagePath = uploaded;
            db.Services.Add(input);
            TempData["AdminMessage"] = "Услуга добавлена.";
        }
        else
        {
            var item = await db.Services.FindAsync(input.Id);
            if (item is not null)
            {
                item.Title = input.Title;
                item.Description = input.Description;
                item.IsFeatured = input.IsFeatured;
                item.Kicker = input.Kicker;
                item.ImagePath = uploaded ?? input.ImagePath;
                item.ImageAlt = input.ImageAlt;
                item.ImageCaption = input.ImageCaption;
                item.Fact1Value = input.Fact1Value;
                item.Fact1Label = input.Fact1Label;
                item.Fact2Value = input.Fact2Value;
                item.Fact2Label = input.Fact2Label;
                item.Fact3Value = input.Fact3Value;
                item.Fact3Label = input.Fact3Label;
                item.ActionText = input.ActionText;
                item.SortOrder = input.SortOrder;
                TempData["AdminMessage"] = "Услуга обновлена.";
            }
        }

        await db.SaveChangesAsync();
        return RedirectToAction(nameof(Content));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteService(int id)
    {
        var item = await db.Services.FindAsync(id);
        if (item is not null)
        {
            db.Services.Remove(item);
            await db.SaveChangesAsync();
            TempData["AdminMessage"] = "Услуга удалена.";
        }
        return RedirectToAction(nameof(Content));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> SaveGalleryPhoto(int id, string altText, bool isLarge, int sortOrder, string? imagePath, IFormFile? imageFile)
    {
        var uploaded = await SaveUploadedImageAsync(imageFile);
        if (id == 0)
        {
            var finalPath = uploaded ?? imagePath?.Trim();
            if (string.IsNullOrWhiteSpace(finalPath))
            {
                TempData["AdminError"] = "Выберите файл изображения для загрузки.";
                return RedirectToAction(nameof(Content));
            }
            db.GalleryPhotos.Add(new GalleryPhoto
            {
                ImagePath = finalPath,
                AltText = altText ?? string.Empty,
                IsLarge = isLarge,
                SortOrder = sortOrder
            });
            TempData["AdminMessage"] = "Фотография добавлена в галерею.";
        }
        else
        {
            var item = await db.GalleryPhotos.FindAsync(id);
            if (item is not null)
            {
                if (uploaded is not null) item.ImagePath = uploaded;
                else if (!string.IsNullOrWhiteSpace(imagePath)) item.ImagePath = imagePath.Trim();
                item.AltText = altText ?? string.Empty;
                item.IsLarge = isLarge;
                item.SortOrder = sortOrder;
                TempData["AdminMessage"] = "Фотография обновлена.";
            }
        }

        await db.SaveChangesAsync();
        return RedirectToAction(nameof(Content));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteGalleryPhoto(int id)
    {
        var item = await db.GalleryPhotos.FindAsync(id);
        if (item is not null)
        {
            db.GalleryPhotos.Remove(item);
            await db.SaveChangesAsync();
            TempData["AdminMessage"] = "Фотография удалена.";
        }
        return RedirectToAction(nameof(Content));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> SaveAdvantage(AdvantageItem input)
    {
        if (input.Id == 0)
        {
            db.Advantages.Add(input);
            TempData["AdminMessage"] = "Преимущество добавлено.";
        }
        else
        {
            var item = await db.Advantages.FindAsync(input.Id);
            if (item is not null)
            {
                item.Title = input.Title;
                item.Description = input.Description;
                item.SortOrder = input.SortOrder;
                TempData["AdminMessage"] = "Преимущество обновлено.";
            }
        }

        await db.SaveChangesAsync();
        return RedirectToAction(nameof(Content));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteAdvantage(int id)
    {
        var item = await db.Advantages.FindAsync(id);
        if (item is not null)
        {
            db.Advantages.Remove(item);
            await db.SaveChangesAsync();
            TempData["AdminMessage"] = "Преимущество удалено.";
        }
        return RedirectToAction(nameof(Content));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> SaveFaq(FaqItem input)
    {
        if (input.Id == 0)
        {
            db.Faqs.Add(input);
            TempData["AdminMessage"] = "Вопрос FAQ добавлен.";
        }
        else
        {
            var item = await db.Faqs.FindAsync(input.Id);
            if (item is not null)
            {
                item.Question = input.Question;
                item.Answer = input.Answer;
                item.IsOpenByDefault = input.IsOpenByDefault;
                item.SortOrder = input.SortOrder;
                TempData["AdminMessage"] = "Вопрос FAQ обновлён.";
            }
        }

        await db.SaveChangesAsync();
        return RedirectToAction(nameof(Content));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteFaq(int id)
    {
        var item = await db.Faqs.FindAsync(id);
        if (item is not null)
        {
            db.Faqs.Remove(item);
            await db.SaveChangesAsync();
            TempData["AdminMessage"] = "Вопрос FAQ удалён.";
        }
        return RedirectToAction(nameof(Content));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> SaveReview(ReviewItem input)
    {
        if (input.Id == 0)
        {
            db.Reviews.Add(input);
            TempData["AdminMessage"] = "Отзыв добавлен.";
        }
        else
        {
            var item = await db.Reviews.FindAsync(input.Id);
            if (item is not null)
            {
                item.AuthorName = input.AuthorName;
                item.AuthorInitials = input.AuthorInitials;
                item.AvatarColorClass = input.AvatarColorClass;
                item.DateText = input.DateText;
                item.Rating = Math.Clamp(input.Rating, 1, 5);
                item.Text = input.Text;
                item.SortOrder = input.SortOrder;
                TempData["AdminMessage"] = "Отзыв обновлён.";
            }
        }

        await db.SaveChangesAsync();
        return RedirectToAction(nameof(Content));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteReview(int id)
    {
        var item = await db.Reviews.FindAsync(id);
        if (item is not null)
        {
            db.Reviews.Remove(item);
            await db.SaveChangesAsync();
            TempData["AdminMessage"] = "Отзыв удалён.";
        }
        return RedirectToAction(nameof(Content));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> SaveStat(StatItem input)
    {
        if (input.Id == 0)
        {
            db.StatItems.Add(input);
            TempData["AdminMessage"] = "Показатель статистики добавлен.";
        }
        else
        {
            var item = await db.StatItems.FindAsync(input.Id);
            if (item is not null)
            {
                item.Value = input.Value;
                item.ValueSuffix = input.ValueSuffix;
                item.Label = input.Label;
                item.SortOrder = input.SortOrder;
                TempData["AdminMessage"] = "Показатель статистики обновлён.";
            }
        }

        await db.SaveChangesAsync();
        return RedirectToAction(nameof(Content));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteStat(int id)
    {
        var item = await db.StatItems.FindAsync(id);
        if (item is not null)
        {
            db.StatItems.Remove(item);
            await db.SaveChangesAsync();
            TempData["AdminMessage"] = "Показатель статистики удалён.";
        }
        return RedirectToAction(nameof(Content));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> SaveSocialLink(SocialLink input)
    {
        var key = (input.NetworkKey ?? "telegram").Trim().ToLowerInvariant();
        var url = (input.Url ?? string.Empty).Trim();
        var title = string.IsNullOrWhiteSpace(input.Title) ? GetDefaultSocialTitle(key) : input.Title.Trim();
        var isActive = input.IsActive;

        if (isActive && string.IsNullOrWhiteSpace(url))
        {
            isActive = false;
            TempData["AdminError"] = "Укажите ссылку (URL), чтобы сделать мессенджер или соцсеть активной.";
        }

        if (input.Id == 0)
        {
            db.SocialLinks.Add(new SocialLink
            {
                NetworkKey = key,
                Title = title,
                Url = url,
                IsActive = isActive,
                SortOrder = input.SortOrder
            });
            if (TempData["AdminError"] is null)
                TempData["AdminMessage"] = $"Ссылка «{title}» добавлена.";
        }
        else
        {
            var item = await db.SocialLinks.FindAsync(input.Id);
            if (item is not null)
            {
                item.NetworkKey = key;
                item.Title = title;
                item.Url = url;
                item.IsActive = isActive;
                item.SortOrder = input.SortOrder;
                if (TempData["AdminError"] is null)
                    TempData["AdminMessage"] = $"Ссылка «{title}» обновлена.";
            }
        }

        await db.SaveChangesAsync();
        return RedirectToAction(nameof(Content));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteSocialLink(int id)
    {
        var item = await db.SocialLinks.FindAsync(id);
        if (item is not null)
        {
            db.SocialLinks.Remove(item);
            await db.SaveChangesAsync();
            TempData["AdminMessage"] = "Ссылка на мессенджер/соцсеть удалена.";
        }
        return RedirectToAction(nameof(Content));
    }

    private static string GetDefaultSocialTitle(string key) => key switch
    {
        "telegram" => "Telegram",
        "vk" => "ВКонтакте",
        "max" => "MAX",
        "whatsapp" => "WhatsApp",
        "youtube" => "YouTube",
        "instagram" => "Instagram",
        "ok" => "Одноклассники",
        _ => "Соцсеть"
    };

    private async Task<string?> SaveUploadedImageAsync(IFormFile? file)
    {
        if (file is null || file.Length == 0 || file.Length > 10 * 1024 * 1024)
            return null;

        var ext = Path.GetExtension(file.FileName);
        if (string.IsNullOrWhiteSpace(ext) || !AllowedImageExtensions.Contains(ext))
            return null;

        var uploadsDir = Path.Combine(env.WebRootPath, "uploads");
        Directory.CreateDirectory(uploadsDir);

        var fileName = $"{Guid.NewGuid():N}{ext.ToLowerInvariant()}";
        var fullPath = Path.Combine(uploadsDir, fileName);

        await using var stream = System.IO.File.Create(fullPath);
        await file.CopyToAsync(stream);

        return $"/uploads/{fileName}";
    }
}
