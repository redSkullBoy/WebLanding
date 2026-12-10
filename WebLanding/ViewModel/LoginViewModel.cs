using System.ComponentModel.DataAnnotations;

namespace WebLanding.ViewModel;

public class LoginViewModel
{
    [Required(ErrorMessage = "Введите логин")]
    public string Username { get; set; } = string.Empty;

    [Required(ErrorMessage = "Введите пароль")]
    [DataType(DataType.Password)]
    public string Password { get; set; } = string.Empty;

    public bool RememberMe { get; set; } = true;
    public string? ReturnUrl { get; set; }
}
