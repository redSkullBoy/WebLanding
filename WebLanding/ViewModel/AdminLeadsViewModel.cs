using WebLanding.Models;

namespace WebLanding.ViewModel;

public class AdminLeadsViewModel
{
    public LeadStatus? SelectedStatus { get; set; }
    public List<LeadRequest> Leads { get; set; } = [];
    public int TotalCount { get; set; }
    public int NewCount { get; set; }
    public int InProgressCount { get; set; }
    public int CompletedCount { get; set; }
    public int CancelledCount { get; set; }
    public int CurrentPage { get; set; } = 1;
    public int TotalPages { get; set; } = 1;
    public int FilteredCount { get; set; }
    public string ExtraFieldLabel { get; set; } = "Доп. информация";
}
