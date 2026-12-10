using System.ComponentModel.DataAnnotations;

namespace WebLanding.Models;

public enum LeadStatus
{
    New = 0,
    InProgress = 1,
    Completed = 2,
    Cancelled = 3
}

/// <summary>
/// Заявка с сайта.
/// </summary>
public class LeadRequest
{
    public int Id { get; set; }

    [Required]
    [MaxLength(100)]
    public string Name { get; set; } = string.Empty;

    [Required]
    [MaxLength(30)]
    public string Phone { get; set; } = string.Empty;

    [MaxLength(150)]
    public string? Service { get; set; }

    [MaxLength(150)]
    public string? ExtraInfo { get; set; }

    [MaxLength(1000)]
    public string? Comment { get; set; }

    public LeadStatus Status { get; set; } = LeadStatus.New;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
}
