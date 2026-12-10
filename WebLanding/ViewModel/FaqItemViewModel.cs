namespace WebLanding.ViewModel;

/// <summary>
/// Вопрос и ответ для блока FAQ.
/// </summary>
public class FaqItemViewModel
{
    public int Id { get; set; }
    public string Question { get; set; } = string.Empty;
    public string Answer { get; set; } = string.Empty;
    public bool IsOpenByDefault { get; set; }
    public int SortOrder { get; set; }
}
