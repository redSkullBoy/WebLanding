using System.ComponentModel.DataAnnotations;

namespace WebLanding.ViewModel;

/// <summary>
/// Модель формы записи / обратной связи с сайта.
/// </summary>
public class BookingFormViewModel
{
    [Required(ErrorMessage = "Введите имя")]
    [StringLength(100, ErrorMessage = "Имя не должно превышать 100 символов")]
    public string Name { get; set; } = string.Empty;

    [Required(ErrorMessage = "Введите номер телефона")]
    [StringLength(30, ErrorMessage = "Некорректная длина номера телефона")]
    [RegularExpression(@"^(?=(?:.*\d){10,15})[+\d\s()\-]{10,30}$", ErrorMessage = "Введите корректный номер телефона")]
    public string Phone { get; set; } = string.Empty;

    [StringLength(150)]
    public string? Service { get; set; }

    [StringLength(150)]
    public string? ExtraInfo { get; set; }

    [StringLength(1000, ErrorMessage = "Комментарий не должен превышать 1000 символов")]
    public string? Comment { get; set; }

    [Range(typeof(bool), "true", "true", ErrorMessage = "Необходимо согласие на обработку персональных данных")]
    public bool Consent { get; set; }

    /// <summary>
    /// Невидимое поле-ловушка (honeypot) для отсечения автоматического спама.
    /// </summary>
    [StringLength(200)]
    public string? Website { get; set; }
}
