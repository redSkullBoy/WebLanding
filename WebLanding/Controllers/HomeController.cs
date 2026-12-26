using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.EntityFrameworkCore;
using WebLanding.Data;
using WebLanding.Models;
using WebLanding.Services;
using WebLanding.ViewModel;

namespace WebLanding.Controllers;

public class HomeController(
    AppDbContext db,
    ILandingCacheService landingCache) : Controller
{
    public async Task<IActionResult> Index()
    {
        var model = await landingCache.GetOrCreateAsync(BuildLandingModelAsync);
        return View(model);
    }

    private async Task<LandingPageViewModel> BuildLandingModelAsync()
    {
        var settings = await db.SiteSettings.AsNoTracking().FirstOrDefaultAsync()
            ?? new SiteSettings();

        var stats = await db.StatItems.AsNoTracking()
            .OrderBy(s => s.SortOrder)
            .Select(s => new StatItemViewModel
            {
                Id = s.Id,
                Value = s.Value,
                ValueSuffix = s.ValueSuffix,
                Label = s.Label,
                SortOrder = s.SortOrder
            })
            .ToListAsync();

        var allServices = await db.Services.AsNoTracking()
            .OrderBy(s => s.SortOrder)
            .Select(s => new ServiceItemViewModel
            {
                Id = s.Id,
                Title = s.Title,
                Description = s.Description,
                IsFeatured = s.IsFeatured,
                Kicker = s.Kicker,
                ImagePath = s.ImagePath,
                ImageAlt = s.ImageAlt,
                ImageCaption = s.ImageCaption,
                Fact1Value = s.Fact1Value,
                Fact1Label = s.Fact1Label,
                Fact2Value = s.Fact2Value,
                Fact2Label = s.Fact2Label,
                Fact3Value = s.Fact3Value,
                Fact3Label = s.Fact3Label,
                ActionText = s.ActionText,
                SortOrder = s.SortOrder
            })
            .ToListAsync();

        var featuredService = allServices.FirstOrDefault(s => s.IsFeatured);
        var tileServices = allServices.Where(s => !s.IsFeatured).ToList();

        var gallery = await db.GalleryPhotos.AsNoTracking()
            .OrderBy(g => g.SortOrder)
            .Select(g => new GalleryPhotoViewModel
            {
                Id = g.Id,
                ImagePath = g.ImagePath,
                AltText = g.AltText,
                IsLarge = g.IsLarge,
                SortOrder = g.SortOrder
            })
            .ToListAsync();

        var advantages = await db.Advantages.AsNoTracking()
            .OrderBy(a => a.SortOrder)
            .Select(a => new AdvantageItemViewModel
            {
                Id = a.Id,
                Title = a.Title,
                Description = a.Description,
                SortOrder = a.SortOrder
            })
            .ToListAsync();

        var faqs = await db.Faqs.AsNoTracking()
            .OrderBy(f => f.SortOrder)
            .Select(f => new FaqItemViewModel
            {
                Id = f.Id,
                Question = f.Question,
                Answer = f.Answer,
                IsOpenByDefault = f.IsOpenByDefault,
                SortOrder = f.SortOrder
            })
            .ToListAsync();

        var reviews = await db.Reviews.AsNoTracking()
            .OrderBy(r => r.SortOrder)
            .Select(r => new ReviewItemViewModel
            {
                Id = r.Id,
                AuthorName = r.AuthorName,
                AuthorInitials = r.AuthorInitials,
                AvatarColorClass = r.AvatarColorClass,
                DateText = r.DateText,
                Rating = r.Rating,
                Text = r.Text,
                SortOrder = r.SortOrder
            })
            .ToListAsync();

        var socialLinks = await db.SocialLinks.AsNoTracking()
            .Where(s => s.IsActive && !string.IsNullOrWhiteSpace(s.Url))
            .OrderBy(s => s.SortOrder)
            .ThenBy(s => s.Id)
            .Select(s => new SocialLinkViewModel
            {
                Id = s.Id,
                NetworkKey = s.NetworkKey,
                Title = s.Title,
                Url = s.Url,
                IsActive = s.IsActive,
                SortOrder = s.SortOrder
            })
            .ToListAsync();

        return new LandingPageViewModel
        {
            Settings = MapSettings(settings),
            Stats = stats,
            FeaturedService = featuredService,
            Services = tileServices,
            Gallery = gallery,
            Advantages = advantages,
            Faqs = faqs,
            Reviews = reviews,
            SocialLinks = socialLinks
        };
    }

    [HttpPost("/api/booking")]
    [ValidateAntiForgeryToken]
    [EnableRateLimiting("booking")]
    public async Task<IActionResult> SubmitBooking([FromForm] BookingFormViewModel form)
    {
        if (!string.IsNullOrWhiteSpace(form.Website))
            return Ok(new { success = true, id = 0 });

        if (!ModelState.IsValid)
        {
            var firstError = ModelState.Values
                .SelectMany(v => v.Errors)
                .Select(e => e.ErrorMessage)
                .FirstOrDefault(m => !string.IsNullOrWhiteSpace(m))
                ?? "Проверьте правильность заполнения формы.";

            return BadRequest(new { success = false, message = firstError });
        }

        var lead = new LeadRequest
        {
            Name = form.Name.Trim(),
            Phone = form.Phone.Trim(),
            Service = string.IsNullOrWhiteSpace(form.Service) ? null : form.Service.Trim(),
            ExtraInfo = string.IsNullOrWhiteSpace(form.ExtraInfo) ? null : form.ExtraInfo.Trim(),
            Comment = string.IsNullOrWhiteSpace(form.Comment) ? null : form.Comment.Trim(),
            Status = LeadStatus.New,
            CreatedAtUtc = DateTime.UtcNow
        };

        db.LeadRequests.Add(lead);
        await db.SaveChangesAsync();

        // Уведомление уйдёт фоновой службе из outbox-полей сохранённой заявки в БД.
        return Ok(new { success = true, id = lead.Id });
    }

    public async Task<IActionResult> Privacy()
    {
        var model = await landingCache.GetOrCreateAsync(BuildLandingModelAsync);
        return View(model.Settings);
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error(int? statusCode = null)
    {
        var code = statusCode is >= 400
            ? statusCode.Value
            : (HttpContext.Response.StatusCode >= 400 ? HttpContext.Response.StatusCode : 500);
        return View(new ErrorViewModel
        {
            RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier,
            StatusCode = code
        });
    }

    private static SiteSettingsViewModel MapSettings(SiteSettings s)
    {
        var tags = string.IsNullOrWhiteSpace(s.AboutTagsRaw)
            ? []
            : s.AboutTagsRaw
                .Split('|', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
                .ToList();

        var model = new SiteSettingsViewModel
        {
            PageTitle = s.PageTitle,
            MetaDescription = s.MetaDescription,
            BrandName = s.BrandName,
            BrandAccent = s.BrandAccent,
            BrandShortLetter = s.BrandShortLetter,
            HeaderBookButtonText = s.HeaderBookButtonText,
            CopyrightText = s.CopyrightText,

            HeroEyebrow = s.HeroEyebrow,
            HeroEyebrowLocation = s.HeroEyebrowLocation,
            HeroTitle = s.HeroTitle,
            HeroLead = s.HeroLead,
            HeroPrimaryButtonText = s.HeroPrimaryButtonText,
            HeroCallButtonText = s.HeroCallButtonText,
            HeroNote = s.HeroNote,
            HeroImagePath = s.HeroImagePath,
            HeroImageAlt = s.HeroImageAlt,
            HeroSideCaption = s.HeroSideCaption,
            RatingBadgeValue = s.RatingBadgeValue,
            RatingBadgeLabel = s.RatingBadgeLabel,

            ServicesEyebrow = s.ServicesEyebrow,
            ServicesToplineNote = s.ServicesToplineNote,
            ServicesTitle = s.ServicesTitle,
            ServicesSubtitle = s.ServicesSubtitle,

            AboutEyebrow = s.AboutEyebrow,
            AboutToplineNote = s.AboutToplineNote,
            AboutTitle = s.AboutTitle,
            AboutDescription = s.AboutDescription,
            AboutMainImagePath = s.AboutMainImagePath,
            AboutMainImageAlt = s.AboutMainImageAlt,
            AboutSmallImagePath = s.AboutSmallImagePath,
            AboutSmallImageAlt = s.AboutSmallImageAlt,
            AboutStampNumber = s.AboutStampNumber,
            AboutStampLabel = s.AboutStampLabel,
            AboutTags = tags,
            AboutLinkText = s.AboutLinkText,

            GalleryEyebrow = s.GalleryEyebrow,
            GalleryToplineNote = s.GalleryToplineNote,
            GalleryTitle = s.GalleryTitle,
            GallerySubtitle = s.GallerySubtitle,

            WhyEyebrow = s.WhyEyebrow,
            WhyToplineNote = s.WhyToplineNote,
            WhyTitle = s.WhyTitle,
            WhyTitleAccent = s.WhyTitleAccent,
            WhySubtitle = s.WhySubtitle,

            FaqEyebrow = s.FaqEyebrow,
            FaqTitle = s.FaqTitle,
            FaqTitleMuted = s.FaqTitleMuted,
            FaqSubtitle = s.FaqSubtitle,
            FaqButtonText = s.FaqButtonText,

            ReviewsEyebrow = s.ReviewsEyebrow,
            ReviewsToplineNote = s.ReviewsToplineNote,
            ReviewsTitle = s.ReviewsTitle,
            ReviewsTitleMuted = s.ReviewsTitleMuted,
            ReviewsSubtitle = s.ReviewsSubtitle,
            RatingScore = s.RatingScore,
            RatingSummaryText = s.RatingSummaryText,
            RatingSourceText = s.RatingSourceText,
            ExternalReviewsUrl = s.ExternalReviewsUrl,
            ReviewsBottomNote = s.ReviewsBottomNote,
            ReviewsBottomLinkText = s.ReviewsBottomLinkText,

            CtaEyebrow = s.CtaEyebrow,
            CtaTitle = s.CtaTitle,
            CtaDescription = s.CtaDescription,
            CtaButtonText = s.CtaButtonText,
            CtaOrbitCaption = s.CtaOrbitCaption,
            Address = s.Address,
            AddressShort = s.AddressShort,
            MapUrl = s.MapUrl,
            WorkingHours = s.WorkingHours,
            Phone = s.Phone,
            PhoneRaw = s.PhoneRaw,
            WebsiteText = s.WebsiteText,
            WebsiteUrl = s.WebsiteUrl,
            ContactBookButtonText = s.ContactBookButtonText,

            ModalKicker = s.ModalKicker,
            ModalTitle = s.ModalTitle,
            ModalTitleMuted = s.ModalTitleMuted,
            ModalDescription = s.ModalDescription,
            ExtraFieldLabel = s.ExtraFieldLabel,
            ExtraFieldPlaceholder = s.ExtraFieldPlaceholder,
            ModalSuccessTitle = s.ModalSuccessTitle,
            ModalSuccessMessage = s.ModalSuccessMessage,

            PrivacyPolicyTitle = string.IsNullOrWhiteSpace(s.PrivacyPolicyTitle)
                ? PrivacyPolicyContent.DefaultTitle
                : s.PrivacyPolicyTitle,
            PrivacyPolicyHtml = string.Empty,

            ContactAddressLabel = s.ContactAddressLabel,
            ContactWorkingHoursLabel = s.ContactWorkingHoursLabel,
            ContactCommunicationLabel = s.ContactCommunicationLabel,
            PrivacyLinkText = s.PrivacyLinkText,
            DeveloperCreditText = s.DeveloperCreditText,
            DeveloperCreditUrl = s.DeveloperCreditUrl
        };

        model.PrivacyPolicyHtml = PrivacyPolicyContent.Render(s.PrivacyPolicyHtml, model);
        return model;
    }
}
