using WebLanding.Models;

namespace WebLanding.ViewModel;

public class AdminGalleryViewModel
{
    public string GalleryEyebrow { get; set; } = string.Empty;
    public string GalleryToplineNote { get; set; } = string.Empty;
    public string GalleryTitle { get; set; } = string.Empty;
    public string GallerySubtitle { get; set; } = string.Empty;
    public List<GalleryPhoto> Gallery { get; set; } = [];
}
