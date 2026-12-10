using System.ComponentModel.DataAnnotations;

namespace WebLanding.Models;

/// <summary>
/// Отзыв клиента.
/// </summary>
public class ReviewItem
{
    public int Id { get; set; }

    [Required]
    [MaxLength(150)]
    public string AuthorName { get; set; } = string.Empty;

    [MaxLength(10)]
    public string AuthorInitials { get; set; } = string.Empty;

    [MaxLength(50)]
    public string AvatarColorClass { get; set; } = string.Empty;

    [MaxLength(100)]
    public string DateText { get; set; } = string.Empty;

    [Range(1, 5)]
    public int Rating { get; set; } = 5;

    [Required]
    [MaxLength(2000)]
    public string Text { get; set; } = string.Empty;

    public int SortOrder { get; set; }
}
