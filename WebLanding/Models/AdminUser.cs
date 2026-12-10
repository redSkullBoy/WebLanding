using System.ComponentModel.DataAnnotations;

namespace WebLanding.Models;

/// <summary>
/// Учётная запись администратора (владельца сайта).
/// </summary>
public class AdminUser
{
    public int Id { get; set; }

    [Required]
    [MaxLength(100)]
    public string Username { get; set; } = string.Empty;

    [Required]
    [MaxLength(500)]
    public string PasswordHash { get; set; } = string.Empty;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
}
