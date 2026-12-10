using System.ComponentModel.DataAnnotations;

namespace WebLanding.Models;

/// <summary>
/// Услуга компании.
/// </summary>
public class ServiceItem
{
    public int Id { get; set; }

    [Required]
    [MaxLength(200)]
    public string Title { get; set; } = string.Empty;

    [Required]
    [MaxLength(1500)]
    public string Description { get; set; } = string.Empty;

    public bool IsFeatured { get; set; }

    [MaxLength(150)]
    public string? Kicker { get; set; }

    [MaxLength(300)]
    public string? ImagePath { get; set; }

    [MaxLength(300)]
    public string? ImageAlt { get; set; }

    [MaxLength(150)]
    public string? ImageCaption { get; set; }

    [MaxLength(100)]
    public string? Fact1Value { get; set; }

    [MaxLength(100)]
    public string? Fact1Label { get; set; }

    [MaxLength(100)]
    public string? Fact2Value { get; set; }

    [MaxLength(100)]
    public string? Fact2Label { get; set; }

    [MaxLength(100)]
    public string? Fact3Value { get; set; }

    [MaxLength(100)]
    public string? Fact3Label { get; set; }

    [MaxLength(150)]
    public string? ActionText { get; set; }

    public int SortOrder { get; set; }
}
