namespace WebLanding.ViewModel;

public class SocialLinkViewModel
{
    public int Id { get; set; }
    public string NetworkKey { get; set; } = "telegram";
    public string Title { get; set; } = string.Empty;
    public string Url { get; set; } = string.Empty;
    public bool IsActive { get; set; }
    public int SortOrder { get; set; }
}
