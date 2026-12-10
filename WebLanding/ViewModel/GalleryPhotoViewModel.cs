namespace WebLanding.ViewModel;

/// <summary>
/// Фотография для галереи «Фото сервиса».
/// </summary>
public class GalleryPhotoViewModel
{
    public int Id { get; set; }
    public string ImagePath { get; set; } = string.Empty;
    public string AltText { get; set; } = string.Empty;
    public bool IsLarge { get; set; }
    public int SortOrder { get; set; }
}
