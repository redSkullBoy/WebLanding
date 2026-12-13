using WebLanding.Models;

namespace WebLanding.ViewModel;

public class AdminFaqViewModel
{
    public string FaqEyebrow { get; set; } = string.Empty;
    public string FaqTitle { get; set; } = string.Empty;
    public string FaqTitleMuted { get; set; } = string.Empty;
    public string FaqSubtitle { get; set; } = string.Empty;
    public string FaqButtonText { get; set; } = string.Empty;
    public List<FaqItem> Faqs { get; set; } = [];
}
