namespace WebLanding.ViewModel;

/// <summary>
/// Показатель в полосе статистики под главным экраном.
/// </summary>
public class StatItemViewModel
{
    public int Id { get; set; }
    public string Value { get; set; } = string.Empty;
    public string ValueSuffix { get; set; } = string.Empty;
    public string Label { get; set; } = string.Empty;
    public int SortOrder { get; set; }
}
