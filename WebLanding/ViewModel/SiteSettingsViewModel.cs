namespace WebLanding.ViewModel;

/// <summary>
/// Общие настройки, тексты, контакты и изображения лендинга.
/// Позволяет адаптировать сайт под любой бизнес в сфере услуг.
/// </summary>
public class SiteSettingsViewModel
{
    // Метаданные и бренд
    public string PageTitle { get; set; } = string.Empty;
    public string MetaDescription { get; set; } = string.Empty;
    public string BrandName { get; set; } = string.Empty;
    public string BrandAccent { get; set; } = string.Empty;
    public string BrandShortLetter { get; set; } = string.Empty;
    public string HeaderBookButtonText { get; set; } = "Записаться";
    public string CopyrightText { get; set; } = string.Empty;

    // Главный экран (Hero)
    public string HeroEyebrow { get; set; } = string.Empty;
    public string HeroEyebrowLocation { get; set; } = string.Empty;
    public string HeroTitle { get; set; } = string.Empty;
    public string HeroLead { get; set; } = string.Empty;
    public string HeroPrimaryButtonText { get; set; } = string.Empty;
    public string HeroCallButtonText { get; set; } = "Позвонить";
    public string HeroNote { get; set; } = string.Empty;
    public string HeroImagePath { get; set; } = string.Empty;
    public string HeroImageAlt { get; set; } = string.Empty;
    public string HeroSideCaption { get; set; } = string.Empty;
    public string RatingBadgeValue { get; set; } = string.Empty;
    public string RatingBadgeLabel { get; set; } = string.Empty;

    // Блок 01: Услуги (заголовок)
    public string ServicesEyebrow { get; set; } = "01 / УСЛУГИ";
    public string ServicesToplineNote { get; set; } = string.Empty;
    public string ServicesTitle { get; set; } = string.Empty;
    public string ServicesSubtitle { get; set; } = string.Empty;

    // Блок 02: О нас
    public string AboutEyebrow { get; set; } = "02 / О НАС";
    public string AboutToplineNote { get; set; } = string.Empty;
    public string AboutTitle { get; set; } = string.Empty;
    public string AboutDescription { get; set; } = string.Empty;
    public string AboutMainImagePath { get; set; } = string.Empty;
    public string AboutMainImageAlt { get; set; } = string.Empty;
    public string AboutSmallImagePath { get; set; } = string.Empty;
    public string AboutSmallImageAlt { get; set; } = string.Empty;
    public string AboutStampNumber { get; set; } = string.Empty;
    public string AboutStampLabel { get; set; } = string.Empty;
    public List<string> AboutTags { get; set; } = [];
    public string AboutLinkText { get; set; } = "Задать вопрос";

    // Блок 03: Фото сервиса (заголовок)
    public string GalleryEyebrow { get; set; } = "03 / ФОТО СЕРВИСА";
    public string GalleryToplineNote { get; set; } = string.Empty;
    public string GalleryTitle { get; set; } = string.Empty;
    public string GallerySubtitle { get; set; } = string.Empty;

    // Блок 04: Почему мы (заголовок)
    public string WhyEyebrow { get; set; } = "04 / ПОЧЕМУ МЫ";
    public string WhyToplineNote { get; set; } = string.Empty;
    public string WhyTitle { get; set; } = string.Empty;
    public string WhyTitleAccent { get; set; } = string.Empty;
    public string WhySubtitle { get; set; } = string.Empty;

    // Блок 05: Частые вопросы (заголовок)
    public string FaqEyebrow { get; set; } = "05 / FAQ";
    public string FaqTitle { get; set; } = string.Empty;
    public string FaqTitleMuted { get; set; } = string.Empty;
    public string FaqSubtitle { get; set; } = string.Empty;
    public string FaqButtonText { get; set; } = string.Empty;

    // Блок 06: Отзывы (заголовок и сводный рейтинг)
    public string ReviewsEyebrow { get; set; } = "06 / ОТЗЫВЫ";
    public string ReviewsToplineNote { get; set; } = string.Empty;
    public string ReviewsTitle { get; set; } = string.Empty;
    public string ReviewsTitleMuted { get; set; } = string.Empty;
    public string ReviewsSubtitle { get; set; } = string.Empty;
    public string RatingScore { get; set; } = string.Empty;
    public string RatingSummaryText { get; set; } = string.Empty;
    public string RatingSourceText { get; set; } = string.Empty;
    public string ExternalReviewsUrl { get; set; } = string.Empty;
    public string ReviewsBottomNote { get; set; } = string.Empty;
    public string ReviewsBottomLinkText { get; set; } = string.Empty;

    // Блок 07: Контакты и призыв к действию (CTA)
    public string CtaEyebrow { get; set; } = string.Empty;
    public string CtaTitle { get; set; } = string.Empty;
    public string CtaDescription { get; set; } = string.Empty;
    public string CtaButtonText { get; set; } = "Оставить заявку";
    public string CtaOrbitCaption { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    public string AddressShort { get; set; } = string.Empty;
    public string MapUrl { get; set; } = string.Empty;
    public string WorkingHours { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public string PhoneRaw { get; set; } = string.Empty;
    public string WebsiteText { get; set; } = string.Empty;
    public string WebsiteUrl { get; set; } = string.Empty;
    public string ContactBookButtonText { get; set; } = "Записаться";

    // Модальное окно записи
    public string ModalKicker { get; set; } = string.Empty;
    public string ModalTitle { get; set; } = string.Empty;
    public string ModalTitleMuted { get; set; } = string.Empty;
    public string ModalDescription { get; set; } = string.Empty;
    public string ExtraFieldLabel { get; set; } = "Марка и модель";
    public string ExtraFieldPlaceholder { get; set; } = "Например, Audi Q5";
    public string ModalSuccessTitle { get; set; } = "Спасибо!";
    public string ModalSuccessMessage { get; set; } = "Заявка принята! Мы свяжемся с вами в ближайшее время.";

    // Политика конфиденциальности
    public string PrivacyPolicyTitle { get; set; } = "Политика конфиденциальности";
    public string PrivacyPolicyHtml { get; set; } = string.Empty;

    // Подписи публичной страницы
    public string ContactAddressLabel { get; set; } = "АДРЕС";
    public string ContactWorkingHoursLabel { get; set; } = "ГРАФИК РАБОТЫ";
    public string ContactCommunicationLabel { get; set; } = "СВЯЗЬ";
    public string PrivacyLinkText { get; set; } = "Политика конфиденциальности";
    public string DeveloperCreditText { get; set; } = "Сайт сделал Дмитрий Техник";
    public string DeveloperCreditUrl { get; set; } = "https://vk.ru/domitoritexnik";
}
