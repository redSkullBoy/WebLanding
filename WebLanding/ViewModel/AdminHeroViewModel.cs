using WebLanding.Models;

namespace WebLanding.ViewModel;

public class AdminHeroViewModel
{
    public string HeroEyebrow { get; set; } = string.Empty;
    public string HeroEyebrowLocation { get; set; } = string.Empty;
    public string HeroTitle { get; set; } = string.Empty;
    public string HeroLead { get; set; } = string.Empty;
    public string HeroPrimaryButtonText { get; set; } = string.Empty;
    public string HeroCallButtonText { get; set; } = string.Empty;
    public string HeroNote { get; set; } = string.Empty;
    public string HeroImagePath { get; set; } = string.Empty;
    public string HeroImageAlt { get; set; } = string.Empty;
    public string HeroSideCaption { get; set; } = string.Empty;
    public string RatingBadgeValue { get; set; } = string.Empty;
    public string RatingBadgeLabel { get; set; } = string.Empty;
    public List<StatItem> Stats { get; set; } = [];
}
