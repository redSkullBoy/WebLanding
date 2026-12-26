using System.ComponentModel.DataAnnotations;

namespace WebLanding.ViewModel;

public class AdminPrivacyPolicyViewModel
{
    [MaxLength(200)]
    public string PrivacyPolicyTitle { get; set; } = string.Empty;

    [MaxLength(20000)]
    public string PrivacyPolicyHtml { get; set; } = string.Empty;
}
