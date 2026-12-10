namespace WebLanding.ViewModel;

/// <summary>
/// Корневая модель представления для публичного лендинга.
/// Объединяет общие настройки сайта и все информационные блоки страницы.
/// </summary>
public class LandingPageViewModel
{
    public SiteSettingsViewModel Settings { get; set; } = new();
    public List<StatItemViewModel> Stats { get; set; } = [];
    public ServiceItemViewModel? FeaturedService { get; set; }
    public List<ServiceItemViewModel> Services { get; set; } = [];
    public List<GalleryPhotoViewModel> Gallery { get; set; } = [];
    public List<AdvantageItemViewModel> Advantages { get; set; } = [];
    public List<FaqItemViewModel> Faqs { get; set; } = [];
    public List<ReviewItemViewModel> Reviews { get; set; } = [];
    public List<SocialLinkViewModel> SocialLinks { get; set; } = [];
    public BookingFormViewModel BookingForm { get; set; } = new();
}
