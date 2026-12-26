using System.ComponentModel.DataAnnotations;

namespace WebLanding.Models;

/// <summary>
/// Общие настройки сайта, тексты разделов, контакты и параметры уведомлений.
/// </summary>
public class SiteSettings
{
    /// <summary>
    /// Единственная строка настроек: фиксированный Id = 1 (в БД ограничение CK_SiteSettings_Singleton).
    /// </summary>
    public int Id { get; set; } = 1;

    /// <summary>
    /// Версия контента для инвалидации кэша лендинга между экземплярами приложения:
    /// увеличивается после каждого POST в админке; экземпляры сверяют её перед отдачей IMemoryCache.
    /// </summary>
    public long CacheVersion { get; set; }

    // Метаданные и бренд
    [MaxLength(200)]
    public string PageTitle { get; set; } = string.Empty;

    [MaxLength(500)]
    public string MetaDescription { get; set; } = string.Empty;

    [MaxLength(100)]
    public string BrandName { get; set; } = string.Empty;

    [MaxLength(100)]
    public string BrandAccent { get; set; } = string.Empty;

    [MaxLength(10)]
    public string BrandShortLetter { get; set; } = string.Empty;

    [MaxLength(60)]
    public string HeaderBookButtonText { get; set; } = "Записаться";

    [MaxLength(150)]
    public string CopyrightText { get; set; } = string.Empty;

    // Главный экран (Hero)
    [MaxLength(100)]
    public string HeroEyebrow { get; set; } = string.Empty;

    [MaxLength(100)]
    public string HeroEyebrowLocation { get; set; } = string.Empty;

    [MaxLength(300)]
    public string HeroTitle { get; set; } = string.Empty;

    [MaxLength(1000)]
    public string HeroLead { get; set; } = string.Empty;

    [MaxLength(100)]
    public string HeroPrimaryButtonText { get; set; } = string.Empty;

    [MaxLength(60)]
    public string HeroCallButtonText { get; set; } = "Позвонить";

    [MaxLength(300)]
    public string HeroNote { get; set; } = string.Empty;

    [MaxLength(300)]
    public string HeroImagePath { get; set; } = string.Empty;

    [MaxLength(300)]
    public string HeroImageAlt { get; set; } = string.Empty;

    [MaxLength(200)]
    public string HeroSideCaption { get; set; } = string.Empty;

    [MaxLength(50)]
    public string RatingBadgeValue { get; set; } = string.Empty;

    [MaxLength(100)]
    public string RatingBadgeLabel { get; set; } = string.Empty;

    // Блок 01: Услуги (заголовок)
    [MaxLength(100)]
    public string ServicesEyebrow { get; set; } = "01 / УСЛУГИ";

    [MaxLength(200)]
    public string ServicesToplineNote { get; set; } = string.Empty;

    [MaxLength(300)]
    public string ServicesTitle { get; set; } = string.Empty;

    [MaxLength(1000)]
    public string ServicesSubtitle { get; set; } = string.Empty;

    // Блок 02: О нас
    [MaxLength(100)]
    public string AboutEyebrow { get; set; } = "02 / О НАС";

    [MaxLength(200)]
    public string AboutToplineNote { get; set; } = string.Empty;

    [MaxLength(300)]
    public string AboutTitle { get; set; } = string.Empty;

    [MaxLength(3000)]
    public string AboutDescription { get; set; } = string.Empty;

    [MaxLength(300)]
    public string AboutMainImagePath { get; set; } = string.Empty;

    [MaxLength(300)]
    public string AboutMainImageAlt { get; set; } = string.Empty;

    [MaxLength(300)]
    public string AboutSmallImagePath { get; set; } = string.Empty;

    [MaxLength(300)]
    public string AboutSmallImageAlt { get; set; } = string.Empty;

    [MaxLength(50)]
    public string AboutStampNumber { get; set; } = string.Empty;

    [MaxLength(100)]
    public string AboutStampLabel { get; set; } = string.Empty;

    /// <summary>
    /// Теги блока «О нас», разделённые символом '|'.
    /// </summary>
    [MaxLength(1000)]
    public string AboutTagsRaw { get; set; } = string.Empty;

    [MaxLength(100)]
    public string AboutLinkText { get; set; } = "Задать вопрос";

    // Блок 03: Фото сервиса (заголовок)
    [MaxLength(100)]
    public string GalleryEyebrow { get; set; } = "03 / ФОТО СЕРВИСА";

    [MaxLength(200)]
    public string GalleryToplineNote { get; set; } = string.Empty;

    [MaxLength(300)]
    public string GalleryTitle { get; set; } = string.Empty;

    [MaxLength(500)]
    public string GallerySubtitle { get; set; } = string.Empty;

    // Блок 04: Почему мы (заголовок)
    [MaxLength(100)]
    public string WhyEyebrow { get; set; } = "04 / ПОЧЕМУ МЫ";

    [MaxLength(200)]
    public string WhyToplineNote { get; set; } = string.Empty;

    [MaxLength(200)]
    public string WhyTitle { get; set; } = string.Empty;

    [MaxLength(200)]
    public string WhyTitleAccent { get; set; } = string.Empty;

    [MaxLength(500)]
    public string WhySubtitle { get; set; } = string.Empty;

    // Блок 05: Частые вопросы (заголовок)
    [MaxLength(100)]
    public string FaqEyebrow { get; set; } = "05 / FAQ";

    [MaxLength(200)]
    public string FaqTitle { get; set; } = string.Empty;

    [MaxLength(200)]
    public string FaqTitleMuted { get; set; } = string.Empty;

    [MaxLength(500)]
    public string FaqSubtitle { get; set; } = string.Empty;

    [MaxLength(100)]
    public string FaqButtonText { get; set; } = string.Empty;

    // Блок 06: Отзывы (заголовок и сводный рейтинг)
    [MaxLength(100)]
    public string ReviewsEyebrow { get; set; } = "06 / ОТЗЫВЫ";

    [MaxLength(200)]
    public string ReviewsToplineNote { get; set; } = string.Empty;

    [MaxLength(200)]
    public string ReviewsTitle { get; set; } = string.Empty;

    [MaxLength(200)]
    public string ReviewsTitleMuted { get; set; } = string.Empty;

    [MaxLength(500)]
    public string ReviewsSubtitle { get; set; } = string.Empty;

    [MaxLength(20)]
    public string RatingScore { get; set; } = string.Empty;

    [MaxLength(200)]
    public string RatingSummaryText { get; set; } = string.Empty;

    [MaxLength(150)]
    public string RatingSourceText { get; set; } = string.Empty;

    [MaxLength(500)]
    public string ExternalReviewsUrl { get; set; } = string.Empty;

    [MaxLength(200)]
    public string ReviewsBottomNote { get; set; } = string.Empty;

    [MaxLength(150)]
    public string ReviewsBottomLinkText { get; set; } = string.Empty;

    // Блок 07: Контакты и призыв к действию (CTA)
    [MaxLength(150)]
    public string CtaEyebrow { get; set; } = string.Empty;

    [MaxLength(200)]
    public string CtaTitle { get; set; } = string.Empty;

    [MaxLength(1000)]
    public string CtaDescription { get; set; } = string.Empty;

    [MaxLength(100)]
    public string CtaButtonText { get; set; } = "Оставить заявку";

    [MaxLength(100)]
    public string CtaOrbitCaption { get; set; } = string.Empty;

    [MaxLength(300)]
    public string Address { get; set; } = string.Empty;

    [MaxLength(150)]
    public string AddressShort { get; set; } = string.Empty;

    [MaxLength(500)]
    public string MapUrl { get; set; } = string.Empty;

    [MaxLength(300)]
    public string WorkingHours { get; set; } = string.Empty;

    [MaxLength(50)]
    public string Phone { get; set; } = string.Empty;

    [MaxLength(30)]
    public string PhoneRaw { get; set; } = string.Empty;

    [MaxLength(200)]
    public string WebsiteText { get; set; } = string.Empty;

    [MaxLength(500)]
    public string WebsiteUrl { get; set; } = string.Empty;

    [MaxLength(60)]
    public string ContactBookButtonText { get; set; } = "Записаться";

    // Модальное окно записи
    [MaxLength(150)]
    public string ModalKicker { get; set; } = string.Empty;

    [MaxLength(200)]
    public string ModalTitle { get; set; } = string.Empty;

    [MaxLength(200)]
    public string ModalTitleMuted { get; set; } = string.Empty;

    [MaxLength(500)]
    public string ModalDescription { get; set; } = string.Empty;

    [MaxLength(100)]
    public string ExtraFieldLabel { get; set; } = "Марка и модель";

    [MaxLength(150)]
    public string ExtraFieldPlaceholder { get; set; } = "Например, Audi Q5";

    [MaxLength(150)]
    public string ModalSuccessTitle { get; set; } = "Спасибо!";

    [MaxLength(500)]
    public string ModalSuccessMessage { get; set; } = "Заявка принята! Мы свяжемся с вами в ближайшее время.";

    // Политика конфиденциальности (редактируется в /AdminContent/Contacts)
    [MaxLength(200)]
    public string PrivacyPolicyTitle { get; set; } = "Политика конфиденциальности";

    [MaxLength(20000)]
    public string PrivacyPolicyHtml { get; set; } = string.Empty;

    // Подписи публичной страницы (контактный блок и подвал)
    [MaxLength(100)]
    public string ContactAddressLabel { get; set; } = "АДРЕС";

    [MaxLength(100)]
    public string ContactWorkingHoursLabel { get; set; } = "ГРАФИК РАБОТЫ";

    [MaxLength(100)]
    public string ContactCommunicationLabel { get; set; } = "СВЯЗЬ";

    [MaxLength(150)]
    public string PrivacyLinkText { get; set; } = "Политика конфиденциальности";

    [MaxLength(200)]
    public string DeveloperCreditText { get; set; } = "Сайт сделал Дмитрий Техник";

    [MaxLength(500)]
    public string DeveloperCreditUrl { get; set; } = "https://vk.ru/domitoritexnik";

    // Настройки уведомлений (Telegram и ВКонтакте)
    public bool TelegramEnabled { get; set; }

    // Токены хранятся зашифрованными через ITokenProtector (префикс dp:v1:),
    // поэтому колонки увеличены под ciphertext.
    [MaxLength(2000)]
    public string? TelegramBotToken { get; set; }

    [MaxLength(100)]
    public string? TelegramChatId { get; set; }

    public bool VkEnabled { get; set; }

    [MaxLength(2000)]
    public string? VkBotToken { get; set; }

    [MaxLength(100)]
    public string? VkChatId { get; set; }
}
