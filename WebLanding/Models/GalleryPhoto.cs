using System.ComponentModel.DataAnnotations;

namespace WebLanding.Models;

/// <summary>
/// Фотография в блоке «Фото сервиса».
/// </summary>
public class GalleryPhoto
{
    public int Id { get; set; }

    [Required]
    [MaxLength(300)]
    public string ImagePath { get; set; } = string.Empty;

    [MaxLength(300)]
    public string AltText { get; set; } = string.Empty;

    public bool IsLarge { get; set; }

    public int SortOrder { get; set; }
}
