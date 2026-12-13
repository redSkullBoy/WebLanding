using WebLanding.Models;

namespace WebLanding.ViewModel;

public class AdminServicesViewModel
{
    public string ServicesEyebrow { get; set; } = string.Empty;
    public string ServicesToplineNote { get; set; } = string.Empty;
    public string ServicesTitle { get; set; } = string.Empty;
    public string ServicesSubtitle { get; set; } = string.Empty;
    public List<ServiceItem> Services { get; set; } = [];
}
