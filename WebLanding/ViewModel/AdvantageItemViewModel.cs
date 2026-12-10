namespace WebLanding.ViewModel;

/// <summary>
/// Пункт блока «Почему мы».
/// </summary>
public class AdvantageItemViewModel
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public int SortOrder { get; set; }
}
