using System.ComponentModel.DataAnnotations;

namespace WebLanding.Models;

/// <summary>
/// Показатель статистики под главным экраном.
/// </summary>
public class StatItem
{
    public int Id { get; set; }

    [Required]
    [MaxLength(50)]
    public string Value { get; set; } = string.Empty;

    [MaxLength(30)]
    public string ValueSuffix { get; set; } = string.Empty;

    [Required]
    [MaxLength(150)]
    public string Label { get; set; } = string.Empty;

    public int SortOrder { get; set; }
}
