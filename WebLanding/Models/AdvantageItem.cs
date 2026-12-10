using System.ComponentModel.DataAnnotations;

namespace WebLanding.Models;

/// <summary>
/// Преимущество или шаг работы в блоке «Почему мы».
/// </summary>
public class AdvantageItem
{
    public int Id { get; set; }

    [Required]
    [MaxLength(150)]
    public string Title { get; set; } = string.Empty;

    [Required]
    [MaxLength(800)]
    public string Description { get; set; } = string.Empty;

    public int SortOrder { get; set; }
}
