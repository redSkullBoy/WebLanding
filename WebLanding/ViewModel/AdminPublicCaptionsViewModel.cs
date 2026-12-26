using System.ComponentModel.DataAnnotations;

namespace WebLanding.ViewModel;

public class AdminPublicCaptionsViewModel
{
    [MaxLength(100)]
    public string ContactAddressLabel { get; set; } = string.Empty;

    [MaxLength(100)]
    public string ContactWorkingHoursLabel { get; set; } = string.Empty;

    [MaxLength(100)]
    public string ContactCommunicationLabel { get; set; } = string.Empty;

    [MaxLength(150)]
    public string PrivacyLinkText { get; set; } = string.Empty;

    [MaxLength(200)]
    public string DeveloperCreditText { get; set; } = string.Empty;

    [MaxLength(500)]
    public string DeveloperCreditUrl { get; set; } = string.Empty;
}
