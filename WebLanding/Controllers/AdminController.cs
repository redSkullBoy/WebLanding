using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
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
    IVkNotificationService vkService,
    ILandingCacheService landingCache) : Controller
{
    public override void OnActionExecuted(ActionExecutedContext context)
    {
        if (HttpMethods.IsPost(context.HttpContext.Request.Method))
            landingCache.Invalidate();

        base.OnActionExecuted(context);
    }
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

        var uploadsDir = Path.Combine(env.WebRootPath, "uploads");
        if (Directory.Exists(uploadsDir))
        {
            var files = new DirectoryInfo(uploadsDir).GetFiles();
            ViewBag.UploadsCount = files.Length;
            ViewBag.UploadsSizeMb = Math.Round(files.Sum(f => f.Length) / (1024.0 * 1024.0), 2);
        }
        else
        {
            ViewBag.UploadsCount = 0;
            ViewBag.UploadsSizeMb = 0.0;
        }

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

        var result = await telegramService.SendMessageAsync(
            settings.TelegramBotToken,
            settings.TelegramChatId,
            $"✅ Тестовое уведомление от сайта {settings.BrandName} {settings.BrandAccent} ({DateTime.Now:dd.MM.yyyy HH:mm}).");

        if (result.Success)
            TempData["AdminMessage"] = "Тестовое сообщение отправлено в Telegram.";
        else
            TempData["AdminError"] = $"Не удалось отправить в Telegram: {result.Error}";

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

        var result = await vkService.SendMessageAsync(
            settings.VkBotToken,
            settings.VkChatId,
            $"Тестовое уведомление от сайта {settings.BrandName} {settings.BrandAccent} ({DateTime.Now:dd.MM.yyyy HH:mm}).");

        TempData["AdminMessage"] = result.Success
            ? "Тестовое сообщение отправлено во ВКонтакте."
            : null;
        if (!result.Success)
            TempData["AdminError"] = $"Не удалось отправить во ВКонтакте: {result.Error}";

        return RedirectToAction(nameof(Settings));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ChangePassword(ChangePasswordViewModel input)
    {
        if (!ModelState.IsValid)
        {
            SetFirstModelError("Проверьте корректность введённых паролей.");
            return RedirectToAction(nameof(Settings));
        }

        var username = User.Identity?.Name;
        var user = string.IsNullOrWhiteSpace(username)
            ? null
            : await db.AdminUsers.FirstOrDefaultAsync(u => u.Username == username);

        if (user is null)
        {
            TempData["AdminError"] = "Учётная запись администратора не найдена.";
            return RedirectToAction(nameof(Settings));
        }

        var hasher = new PasswordHasher<AdminUser>();
        if (hasher.VerifyHashedPassword(user, user.PasswordHash, input.CurrentPassword) == PasswordVerificationResult.Failed)
        {
            TempData["AdminError"] = "Текущий пароль указан неверно.";
            return RedirectToAction(nameof(Settings));
        }

        user.PasswordHash = hasher.HashPassword(user, input.NewPassword);
        await db.SaveChangesAsync();
        TempData["AdminMessage"] = "Пароль администратора успешно обновлён.";
        return RedirectToAction(nameof(Settings));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CleanupUnusedUploads()
    {
        var uploadsDir = Path.Combine(env.WebRootPath, "uploads");
        if (!Directory.Exists(uploadsDir))
        {
            TempData["AdminMessage"] = "Папка загрузок пуста.";
            return RedirectToAction(nameof(Settings));
        }

        var usedPaths = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        var settings = await db.SiteSettings.AsNoTracking().FirstOrDefaultAsync();
        if (settings is not null)
        {
            AddIfUploadPath(usedPaths, settings.HeroImagePath);
            AddIfUploadPath(usedPaths, settings.AboutMainImagePath);
            AddIfUploadPath(usedPaths, settings.AboutSmallImagePath);
        }

        foreach (var path in await db.Services.AsNoTracking().Where(s => s.ImagePath != null).Select(s => s.ImagePath!).ToListAsync())
            AddIfUploadPath(usedPaths, path);

        foreach (var path in await db.GalleryPhotos.AsNoTracking().Select(g => g.ImagePath).ToListAsync())
            AddIfUploadPath(usedPaths, path);

        var deletedCount = 0;
        long freedBytes = 0;
        foreach (var file in new DirectoryInfo(uploadsDir).GetFiles())
        {
            if (usedPaths.Contains(file.Name))
                continue;

            var size = file.Length;
            file.Delete();
            deletedCount++;
            freedBytes += size;
        }

        var freedMb = Math.Round(freedBytes / (1024.0 * 1024.0), 2);
        TempData["AdminMessage"] = deletedCount > 0
            ? $"Удалено неиспользуемых файлов: {deletedCount} (освобождено {freedMb} МБ)."
            : "Неиспользуемых файлов не найдено.";

        return RedirectToAction(nameof(Settings));
    }

    private static void AddIfUploadPath(HashSet<string> usedFileNames, string? webPath)
    {
        if (string.IsNullOrWhiteSpace(webPath))
            return;

        const string prefix = "/uploads/";
        if (webPath.StartsWith(prefix, StringComparison.OrdinalIgnoreCase))
            usedFileNames.Add(Path.GetFileName(webPath));
    }

    // =========================================================================
    // Управление контентом сайта (Услуги, Фото, Почему мы, FAQ, Отзывы, Статистика)
    // =========================================================================

    [HttpGet]
    public IActionResult Content() => RedirectToAction(nameof(Brand));

    [HttpGet]
    public async Task<IActionResult> Brand()
    {
        var settings = await db.SiteSettings.AsNoTracking().FirstOrDefaultAsync() ?? new SiteSettings();
        var model = new AdminBrandViewModel
        {
            BrandName = settings.BrandName,
            BrandAccent = settings.BrandAccent,
            BrandShortLetter = settings.BrandShortLetter,
            HeaderBookButtonText = settings.HeaderBookButtonText,
            PageTitle = settings.PageTitle,
            MetaDescription = settings.MetaDescription,
            CopyrightText = settings.CopyrightText
        };
        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> SaveBrand(AdminBrandViewModel input)
    {
        var settings = await db.SiteSettings.FirstOrDefaultAsync();
        if (settings is null)
        {
            settings = new SiteSettings();
            db.SiteSettings.Add(settings);
        }

        settings.BrandName = input.BrandName;
        settings.BrandAccent = input.BrandAccent;
        settings.BrandShortLetter = input.BrandShortLetter;
        settings.HeaderBookButtonText = input.HeaderBookButtonText;
        settings.PageTitle = input.PageTitle;
        settings.MetaDescription = input.MetaDescription;
        settings.CopyrightText = input.CopyrightText;

        await db.SaveChangesAsync();
        TempData["AdminMessage"] = "Бренд и метаданные сохранены.";
        return RedirectToAction(nameof(Brand));
    }

    [HttpGet]
    public async Task<IActionResult> Contacts()
    {
        var settings = await db.SiteSettings.AsNoTracking().FirstOrDefaultAsync() ?? new SiteSettings();
        var model = new AdminContactsViewModel
        {
            Phone = settings.Phone,
            PhoneRaw = settings.PhoneRaw,
            Address = settings.Address,
            AddressShort = settings.AddressShort,
            WorkingHours = settings.WorkingHours,
            MapUrl = settings.MapUrl,
            WebsiteText = settings.WebsiteText,
            WebsiteUrl = settings.WebsiteUrl,
            CtaEyebrow = settings.CtaEyebrow,
            CtaTitle = settings.CtaTitle,
            CtaDescription = settings.CtaDescription,
            CtaButtonText = settings.CtaButtonText,
            CtaOrbitCaption = settings.CtaOrbitCaption,
            ContactBookButtonText = settings.ContactBookButtonText,
            ModalKicker = settings.ModalKicker,
            ModalTitle = settings.ModalTitle,
            ModalTitleMuted = settings.ModalTitleMuted,
            ExtraFieldLabel = settings.ExtraFieldLabel,
            ExtraFieldPlaceholder = settings.ExtraFieldPlaceholder,
            ModalDescription = settings.ModalDescription,
            ModalSuccessTitle = settings.ModalSuccessTitle,
            ModalSuccessMessage = settings.ModalSuccessMessage
        };
        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> SaveContacts(AdminContactsViewModel input)
    {
        var settings = await db.SiteSettings.FirstOrDefaultAsync();
        if (settings is null)
        {
            settings = new SiteSettings();
            db.SiteSettings.Add(settings);
        }

        settings.Phone = input.Phone;
        settings.PhoneRaw = input.PhoneRaw;
        settings.Address = input.Address;
        settings.AddressShort = input.AddressShort;
        settings.WorkingHours = input.WorkingHours;
        settings.MapUrl = input.MapUrl;
        settings.WebsiteText = input.WebsiteText;
        settings.WebsiteUrl = input.WebsiteUrl;
        settings.CtaEyebrow = input.CtaEyebrow;
        settings.CtaTitle = input.CtaTitle;
        settings.CtaDescription = input.CtaDescription;
        settings.CtaButtonText = input.CtaButtonText;
        settings.CtaOrbitCaption = input.CtaOrbitCaption;
        settings.ContactBookButtonText = input.ContactBookButtonText;
        settings.ModalKicker = input.ModalKicker;
        settings.ModalTitle = input.ModalTitle;
        settings.ModalTitleMuted = input.ModalTitleMuted;
        settings.ExtraFieldLabel = input.ExtraFieldLabel;
        settings.ExtraFieldPlaceholder = input.ExtraFieldPlaceholder;
        settings.ModalDescription = input.ModalDescription;
        settings.ModalSuccessTitle = input.ModalSuccessTitle;
        settings.ModalSuccessMessage = input.ModalSuccessMessage;

        await db.SaveChangesAsync();
        TempData["AdminMessage"] = "Контакты, CTA и форма записи сохранены.";
        return RedirectToAction(nameof(Contacts));
    }

    [HttpGet]
    public async Task<IActionResult> Socials()
    {
        var model = new AdminSocialsViewModel
        {
            SocialLinks = await db.SocialLinks.AsNoTracking().OrderBy(x => x.SortOrder).ThenBy(x => x.Id).ToListAsync()
        };
        return View(model);
    }

    [HttpGet]
    public async Task<IActionResult> Hero()
    {
        var settings = await db.SiteSettings.AsNoTracking().FirstOrDefaultAsync() ?? new SiteSettings();
        var model = new AdminHeroViewModel
        {
            HeroEyebrow = settings.HeroEyebrow,
            HeroEyebrowLocation = settings.HeroEyebrowLocation,
            HeroTitle = settings.HeroTitle,
            HeroLead = settings.HeroLead,
            HeroPrimaryButtonText = settings.HeroPrimaryButtonText,
            HeroCallButtonText = settings.HeroCallButtonText,
            HeroNote = settings.HeroNote,
            HeroImagePath = settings.HeroImagePath,
            HeroImageAlt = settings.HeroImageAlt,
            HeroSideCaption = settings.HeroSideCaption,
            RatingBadgeValue = settings.RatingBadgeValue,
            RatingBadgeLabel = settings.RatingBadgeLabel,
            Stats = await db.StatItems.AsNoTracking().OrderBy(x => x.SortOrder).ToListAsync()
        };
        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> SaveHero(AdminHeroViewModel input)
    {
        var settings = await db.SiteSettings.FirstOrDefaultAsync();
        if (settings is null)
        {
            settings = new SiteSettings();
            db.SiteSettings.Add(settings);
        }

        settings.HeroEyebrow = input.HeroEyebrow;
        settings.HeroEyebrowLocation = input.HeroEyebrowLocation;
        settings.HeroTitle = input.HeroTitle;
        settings.HeroLead = input.HeroLead;
        settings.HeroPrimaryButtonText = input.HeroPrimaryButtonText;
        settings.HeroCallButtonText = input.HeroCallButtonText;
        settings.HeroNote = input.HeroNote;
        settings.HeroImageAlt = input.HeroImageAlt;
        settings.HeroSideCaption = input.HeroSideCaption;
        settings.RatingBadgeValue = input.RatingBadgeValue;
        settings.RatingBadgeLabel = input.RatingBadgeLabel;

        await db.SaveChangesAsync();
        TempData["AdminMessage"] = "Главный экран (Hero) сохранён.";
        return RedirectToAction(nameof(Hero));
    }

    [HttpGet]
    public async Task<IActionResult> Services()
    {
        var settings = await db.SiteSettings.AsNoTracking().FirstOrDefaultAsync() ?? new SiteSettings();
        var model = new AdminServicesViewModel
        {
            ServicesEyebrow = settings.ServicesEyebrow,
            ServicesToplineNote = settings.ServicesToplineNote,
            ServicesTitle = settings.ServicesTitle,
            ServicesSubtitle = settings.ServicesSubtitle,
            Services = await db.Services.AsNoTracking().OrderBy(x => x.SortOrder).ToListAsync()
        };
        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> SaveServicesHeader(AdminServicesViewModel input)
    {
        var settings = await db.SiteSettings.FirstOrDefaultAsync();
        if (settings is null)
        {
            settings = new SiteSettings();
            db.SiteSettings.Add(settings);
        }

        settings.ServicesEyebrow = input.ServicesEyebrow;
        settings.ServicesToplineNote = input.ServicesToplineNote;
        settings.ServicesTitle = input.ServicesTitle;
        settings.ServicesSubtitle = input.ServicesSubtitle;

        await db.SaveChangesAsync();
        TempData["AdminMessage"] = "Заголовок и описание раздела услуг сохранены.";
        return RedirectToAction(nameof(Services));
    }

    [HttpGet]
    public async Task<IActionResult> About()
    {
        var settings = await db.SiteSettings.AsNoTracking().FirstOrDefaultAsync() ?? new SiteSettings();
        var model = new AdminAboutViewModel
        {
            AboutEyebrow = settings.AboutEyebrow,
            AboutToplineNote = settings.AboutToplineNote,
            AboutTitle = settings.AboutTitle,
            AboutDescription = settings.AboutDescription,
            AboutStampNumber = settings.AboutStampNumber,
            AboutStampLabel = settings.AboutStampLabel,
            AboutTagsRaw = settings.AboutTagsRaw,
            AboutLinkText = settings.AboutLinkText,
            AboutMainImagePath = settings.AboutMainImagePath,
            AboutMainImageAlt = settings.AboutMainImageAlt,
            AboutSmallImagePath = settings.AboutSmallImagePath,
            AboutSmallImageAlt = settings.AboutSmallImageAlt
        };
        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> SaveAbout(AdminAboutViewModel input)
    {
        var settings = await db.SiteSettings.FirstOrDefaultAsync();
        if (settings is null)
        {
            settings = new SiteSettings();
            db.SiteSettings.Add(settings);
        }

        settings.AboutEyebrow = input.AboutEyebrow;
        settings.AboutToplineNote = input.AboutToplineNote;
        settings.AboutTitle = input.AboutTitle;
        settings.AboutDescription = input.AboutDescription;
        settings.AboutStampNumber = input.AboutStampNumber;
        settings.AboutStampLabel = input.AboutStampLabel;
        settings.AboutTagsRaw = input.AboutTagsRaw;
        settings.AboutLinkText = input.AboutLinkText;
        settings.AboutMainImageAlt = input.AboutMainImageAlt;
        settings.AboutSmallImageAlt = input.AboutSmallImageAlt;

        await db.SaveChangesAsync();
        TempData["AdminMessage"] = "Блок «О нас» сохранён.";
        return RedirectToAction(nameof(About));
    }

    [HttpGet]
    public async Task<IActionResult> Gallery()
    {
        var settings = await db.SiteSettings.AsNoTracking().FirstOrDefaultAsync() ?? new SiteSettings();
        var model = new AdminGalleryViewModel
        {
            GalleryEyebrow = settings.GalleryEyebrow,
            GalleryToplineNote = settings.GalleryToplineNote,
            GalleryTitle = settings.GalleryTitle,
            GallerySubtitle = settings.GallerySubtitle,
            Gallery = await db.GalleryPhotos.AsNoTracking().OrderBy(x => x.SortOrder).ToListAsync()
        };
        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> SaveGalleryHeader(AdminGalleryViewModel input)
    {
        var settings = await db.SiteSettings.FirstOrDefaultAsync();
        if (settings is null)
        {
            settings = new SiteSettings();
            db.SiteSettings.Add(settings);
        }

        settings.GalleryEyebrow = input.GalleryEyebrow;
        settings.GalleryToplineNote = input.GalleryToplineNote;
        settings.GalleryTitle = input.GalleryTitle;
        settings.GallerySubtitle = input.GallerySubtitle;

        await db.SaveChangesAsync();
        TempData["AdminMessage"] = "Заголовок и описание раздела «Фото сервиса» сохранены.";
        return RedirectToAction(nameof(Gallery));
    }

    [HttpGet]
    public async Task<IActionResult> Why()
    {
        var settings = await db.SiteSettings.AsNoTracking().FirstOrDefaultAsync() ?? new SiteSettings();
        var model = new AdminWhyViewModel
        {
            WhyEyebrow = settings.WhyEyebrow,
            WhyToplineNote = settings.WhyToplineNote,
            WhyTitle = settings.WhyTitle,
            WhyTitleAccent = settings.WhyTitleAccent,
            WhySubtitle = settings.WhySubtitle,
            Advantages = await db.Advantages.AsNoTracking().OrderBy(x => x.SortOrder).ToListAsync()
        };
        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> SaveWhyHeader(AdminWhyViewModel input)
    {
        var settings = await db.SiteSettings.FirstOrDefaultAsync();
        if (settings is null)
        {
            settings = new SiteSettings();
            db.SiteSettings.Add(settings);
        }

        settings.WhyEyebrow = input.WhyEyebrow;
        settings.WhyToplineNote = input.WhyToplineNote;
        settings.WhyTitle = input.WhyTitle;
        settings.WhyTitleAccent = input.WhyTitleAccent;
        settings.WhySubtitle = input.WhySubtitle;

        await db.SaveChangesAsync();
        TempData["AdminMessage"] = "Заголовок и описание раздела «Почему мы» сохранены.";
        return RedirectToAction(nameof(Why));
    }

    [HttpGet]
    public async Task<IActionResult> Faq()
    {
        var settings = await db.SiteSettings.AsNoTracking().FirstOrDefaultAsync() ?? new SiteSettings();
        var model = new AdminFaqViewModel
        {
            FaqEyebrow = settings.FaqEyebrow,
            FaqTitle = settings.FaqTitle,
            FaqTitleMuted = settings.FaqTitleMuted,
            FaqSubtitle = settings.FaqSubtitle,
            FaqButtonText = settings.FaqButtonText,
            Faqs = await db.Faqs.AsNoTracking().OrderBy(x => x.SortOrder).ToListAsync()
        };
        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> SaveFaqHeader(AdminFaqViewModel input)
    {
        var settings = await db.SiteSettings.FirstOrDefaultAsync();
        if (settings is null)
        {
            settings = new SiteSettings();
            db.SiteSettings.Add(settings);
        }

        settings.FaqEyebrow = input.FaqEyebrow;
        settings.FaqTitle = input.FaqTitle;
        settings.FaqTitleMuted = input.FaqTitleMuted;
        settings.FaqSubtitle = input.FaqSubtitle;
        settings.FaqButtonText = input.FaqButtonText;

        await db.SaveChangesAsync();
        TempData["AdminMessage"] = "Заголовок и описание раздела «Частые вопросы» сохранены.";
        return RedirectToAction(nameof(Faq));
    }

    [HttpGet]
    public async Task<IActionResult> Reviews()
    {
        var settings = await db.SiteSettings.AsNoTracking().FirstOrDefaultAsync() ?? new SiteSettings();
        var model = new AdminReviewsViewModel
        {
            ReviewsEyebrow = settings.ReviewsEyebrow,
            ReviewsToplineNote = settings.ReviewsToplineNote,
            ReviewsTitle = settings.ReviewsTitle,
            ReviewsTitleMuted = settings.ReviewsTitleMuted,
            ReviewsSubtitle = settings.ReviewsSubtitle,
            RatingScore = settings.RatingScore,
            RatingSummaryText = settings.RatingSummaryText,
            RatingSourceText = settings.RatingSourceText,
            ExternalReviewsUrl = settings.ExternalReviewsUrl,
            ReviewsBottomNote = settings.ReviewsBottomNote,
            ReviewsBottomLinkText = settings.ReviewsBottomLinkText,
            Reviews = await db.Reviews.AsNoTracking().OrderBy(x => x.SortOrder).ToListAsync()
        };
        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> SaveReviewsHeader(AdminReviewsViewModel input)
    {
        var settings = await db.SiteSettings.FirstOrDefaultAsync();
        if (settings is null)
        {
            settings = new SiteSettings();
            db.SiteSettings.Add(settings);
        }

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

        await db.SaveChangesAsync();
        TempData["AdminMessage"] = "Заголовок и настройки рейтинга раздела «Отзывы» сохранены.";
        return RedirectToAction(nameof(Reviews));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> SaveService(ServiceItem input)
    {
        if (!ModelState.IsValid)
        {
            SetFirstModelError("Проверьте поля услуги.");
            return RedirectToAction(nameof(Services));
        }

        if (input.IsFeatured)
        {
            var others = await db.Services
                .Where(s => s.IsFeatured && s.Id != input.Id)
                .ToListAsync();
            foreach (var other in others)
                other.IsFeatured = false;
        }

        if (input.Id == 0)
        {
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
        return RedirectToAction(nameof(Services));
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
        return RedirectToAction(nameof(Services));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> SaveGalleryPhoto(int id, string altText, bool isLarge, int sortOrder)
    {
        var item = await db.GalleryPhotos.FindAsync(id);
        if (item is not null)
        {
            item.AltText = altText ?? string.Empty;
            item.IsLarge = isLarge;
            item.SortOrder = sortOrder;
            TempData["AdminMessage"] = "Фотография обновлена.";
            await db.SaveChangesAsync();
        }
        return RedirectToAction(nameof(Gallery));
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
        return RedirectToAction(nameof(Gallery));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> SaveAdvantage(AdvantageItem input)
    {
        if (!ModelState.IsValid)
        {
            SetFirstModelError("Проверьте поля преимущества.");
            return RedirectToAction(nameof(Why));
        }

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
        return RedirectToAction(nameof(Why));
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
        return RedirectToAction(nameof(Why));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> SaveFaq(FaqItem input)
    {
        if (!ModelState.IsValid)
        {
            SetFirstModelError("Проверьте поля вопроса FAQ.");
            return RedirectToAction(nameof(Faq));
        }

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
        return RedirectToAction(nameof(Faq));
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
        return RedirectToAction(nameof(Faq));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> SaveReview(ReviewItem input)
    {
        if (!ModelState.IsValid)
        {
            SetFirstModelError("Проверьте поля отзыва.");
            return RedirectToAction(nameof(Reviews));
        }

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
        return RedirectToAction(nameof(Reviews));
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
        return RedirectToAction(nameof(Reviews));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> SaveStat(StatItem input)
    {
        if (!ModelState.IsValid)
        {
            SetFirstModelError("Проверьте поля показателя статистики.");
            return RedirectToAction(nameof(Hero));
        }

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
        return RedirectToAction(nameof(Hero));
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
        return RedirectToAction(nameof(Hero));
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
        return RedirectToAction(nameof(Socials));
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
        return RedirectToAction(nameof(Socials));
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

    /// <summary>
    /// Загрузка фото по кнопке «Загрузить»: сохраняет файл в wwwroot/uploads и сразу пишет путь в базу.
    /// target: hero | aboutMain | aboutSmall | service | gallery (gallery с id=0 создаёт новую запись).
    /// </summary>
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> UploadImage(string target, int id, IFormFile? file, string? altText, int sortOrder)
    {
        var error = await ValidateImageAsync(file);
        if (error is not null)
            return BadRequest(new { ok = false, message = error });

        var reload = false;

        switch (target)
        {
            case "hero":
            case "aboutMain":
            case "aboutSmall":
            {
                var newPath = await SaveUploadedImageAsync(file);
                if (newPath is null)
                    return BadRequest(new { ok = false, message = "Не удалось сохранить файл." });

                var settings = await db.SiteSettings.FirstOrDefaultAsync();
                if (settings is null)
                {
                    settings = new SiteSettings();
                    db.SiteSettings.Add(settings);
                }

                if (target == "hero")
                    settings.HeroImagePath = newPath;
                else if (target == "aboutMain")
                    settings.AboutMainImagePath = newPath;
                else
                    settings.AboutSmallImagePath = newPath;

                await db.SaveChangesAsync();
                return Json(new { ok = true, path = newPath, reload, message = "Фото загружено." });
            }
            case "service":
            {
                var service = await db.Services.FindAsync(id);
                if (service is null)
                    return NotFound(new { ok = false, message = "Услуга не найдена." });

                var newPath = await SaveUploadedImageAsync(file);
                if (newPath is null)
                    return BadRequest(new { ok = false, message = "Не удалось сохранить файл." });

                service.ImagePath = newPath;
                await db.SaveChangesAsync();
                return Json(new { ok = true, path = newPath, reload, message = "Фото загружено." });
            }
            case "gallery":
            {
                if (id == 0)
                {
                    var newPath = await SaveUploadedImageAsync(file);
                    if (newPath is null)
                        return BadRequest(new { ok = false, message = "Не удалось сохранить файл." });

                    db.GalleryPhotos.Add(new GalleryPhoto
                    {
                        ImagePath = newPath,
                        AltText = altText?.Trim() ?? string.Empty,
                        SortOrder = sortOrder
                    });
                    reload = true;
                    TempData["AdminMessage"] = "Фотография добавлена в галерею.";
                    await db.SaveChangesAsync();
                    return Json(new { ok = true, path = newPath, reload, message = "Фото загружено." });
                }

                var photo = await db.GalleryPhotos.FindAsync(id);
                if (photo is null)
                    return NotFound(new { ok = false, message = "Фото не найдено." });

                var updatedPath = await SaveUploadedImageAsync(file);
                if (updatedPath is null)
                    return BadRequest(new { ok = false, message = "Не удалось сохранить файл." });

                photo.ImagePath = updatedPath;
                await db.SaveChangesAsync();
                return Json(new { ok = true, path = updatedPath, reload, message = "Фото загружено." });
            }
            default:
                return BadRequest(new { ok = false, message = "Неизвестное место загрузки." });
        }
    }

    private void SetFirstModelError(string fallback)
    {
        var firstError = ModelState.Values
            .SelectMany(v => v.Errors)
            .Select(e => e.ErrorMessage)
            .FirstOrDefault(m => !string.IsNullOrWhiteSpace(m));
        TempData["AdminError"] = firstError ?? fallback;
    }

    private static async Task<string?> ValidateImageAsync(IFormFile? file)
    {
        if (file is null || file.Length == 0)
            return "Сначала выберите файл.";
        if (file.Length > 10 * 1024 * 1024)
            return "Файл слишком большой (максимум 10 МБ).";
        var ext = Path.GetExtension(file.FileName);
        if (string.IsNullOrWhiteSpace(ext) || !AllowedImageExtensions.Contains(ext))
            return "Допустимы только JPG, PNG, WEBP и GIF.";
        if (!await HasValidImageSignatureAsync(file))
            return "Файл не является корректным изображением (поддерживаются JPG, PNG, WEBP, GIF).";
        return null;
    }

    private static async Task<bool> HasValidImageSignatureAsync(IFormFile file)
    {
        var header = new byte[12];
        await using var stream = file.OpenReadStream();
        var read = await stream.ReadAsync(header.AsMemory(0, header.Length));
        if (read < 4)
            return false;

        // JPEG: FF D8 FF
        if (header[0] == 0xFF && header[1] == 0xD8 && header[2] == 0xFF)
            return true;

        // PNG: 89 50 4E 47 0D 0A 1A 0A
        if (read >= 8 &&
            header[0] == 0x89 && header[1] == 0x50 && header[2] == 0x4E && header[3] == 0x47 &&
            header[4] == 0x0D && header[5] == 0x0A && header[6] == 0x1A && header[7] == 0x0A)
            return true;

        // GIF: GIF8
        if (header[0] == 0x47 && header[1] == 0x49 && header[2] == 0x46 && header[3] == 0x38)
            return true;

        // WEBP: RIFF....WEBP
        if (read >= 12 &&
            header[0] == 0x52 && header[1] == 0x49 && header[2] == 0x46 && header[3] == 0x46 &&
            header[8] == 0x57 && header[9] == 0x45 && header[10] == 0x42 && header[11] == 0x50)
            return true;

        return false;
    }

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
