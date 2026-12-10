namespace WebLanding.ViewModel;

/// <summary>
/// Отзыв клиента на лендинге.
/// </summary>
public class ReviewItemViewModel
{
    public int Id { get; set; }
    public string AuthorName { get; set; } = string.Empty;
    public string AuthorInitials { get; set; } = string.Empty;
    public string AvatarColorClass { get; set; } = string.Empty;
    public string DateText { get; set; } = string.Empty;
    public int Rating { get; set; } = 5;
    public string Text { get; set; } = string.Empty;
    public int SortOrder { get; set; }
}
