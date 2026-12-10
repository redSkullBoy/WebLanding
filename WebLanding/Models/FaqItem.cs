using System.ComponentModel.DataAnnotations;

namespace WebLanding.Models;

/// <summary>
/// Вопрос и ответ для блока FAQ.
/// </summary>
public class FaqItem
{
    public int Id { get; set; }

    [Required]
    [MaxLength(300)]
    public string Question { get; set; } = string.Empty;

    [Required]
    [MaxLength(2000)]
    public string Answer { get; set; } = string.Empty;

    public bool IsOpenByDefault { get; set; }

    public int SortOrder { get; set; }
}
