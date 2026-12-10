namespace WebLanding.ViewModel;

/// <summary>
/// Услуга компании (используется как для приоритетной карточки, так и для плиток и выпадающего списка).
/// </summary>
public class ServiceItemViewModel
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public bool IsFeatured { get; set; }
    public string? Kicker { get; set; }
    public string? ImagePath { get; set; }
    public string? ImageAlt { get; set; }
    public string? ImageCaption { get; set; }
    public string? Fact1Value { get; set; }
    public string? Fact1Label { get; set; }
    public string? Fact2Value { get; set; }
    public string? Fact2Label { get; set; }
    public string? Fact3Value { get; set; }
    public string? Fact3Label { get; set; }
    public string? ActionText { get; set; }
    public int SortOrder { get; set; }
}
