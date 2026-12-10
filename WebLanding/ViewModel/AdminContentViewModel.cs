using WebLanding.Models;

namespace WebLanding.ViewModel;

public class AdminContentViewModel
{
    public SiteSettings Settings { get; set; } = new();
    public List<ServiceItem> Services { get; set; } = [];
    public List<GalleryPhoto> Gallery { get; set; } = [];
    public List<AdvantageItem> Advantages { get; set; } = [];
    public List<FaqItem> Faqs { get; set; } = [];
    public List<ReviewItem> Reviews { get; set; } = [];
    public List<StatItem> Stats { get; set; } = [];
    public List<SocialLink> SocialLinks { get; set; } = [];
}
