using WebLanding.Models;

namespace WebLanding.ViewModel;

public class AdminWhyViewModel
{
    public string WhyEyebrow { get; set; } = string.Empty;
    public string WhyToplineNote { get; set; } = string.Empty;
    public string WhyTitle { get; set; } = string.Empty;
    public string WhyTitleAccent { get; set; } = string.Empty;
    public string WhySubtitle { get; set; } = string.Empty;
    public List<AdvantageItem> Advantages { get; set; } = [];
}
