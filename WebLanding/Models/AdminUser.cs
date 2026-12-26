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
    public string Password { get; set; } = string.Empty;

    [Required]
    [MaxLength(64)]
    public string SecurityStamp { get; set; } = Guid.NewGuid().ToString("N");

    /// <summary>
    /// Признак временного пароля, сгенерированного при первом запуске.
    /// Пока установлен, другие разделы админки недоступны до смены пароля.
    /// </summary>
    public bool MustChangePassword { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
}
