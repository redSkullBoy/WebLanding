using WebLanding.Models;

namespace WebLanding.ViewModel;

public class AdminReviewsViewModel
{
    public string ReviewsEyebrow { get; set; } = string.Empty;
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
    public List<ReviewItem> Reviews { get; set; } = [];
}
