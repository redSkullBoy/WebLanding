using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebLanding.Data;
using WebLanding.Models;
using WebLanding.Services;
using WebLanding.ViewModel;

namespace WebLanding.Controllers;

public class AdminLeadsController(
    AppDbContext db,
    ILandingCacheService landingCache) : AdminBaseController(landingCache)
{
    [HttpGet]
    public async Task<IActionResult> Index(LeadStatus? status = null)
    {
        var allLeads = await db.LeadRequests.AsNoTracking()
            .OrderByDescending(l => l.CreatedAtUtc)
            .ToListAsync();

        var extraLabel = await db.SiteSettings.AsNoTracking()
            .Select(s => s.ExtraFieldLabel)
            .FirstOrDefaultAsync();

        var filtered = status.HasValue
            ? allLeads.Where(l => l.Status == status.Value).ToList()
            : allLeads;

        var model = new AdminLeadsViewModel
        {
            SelectedStatus = status,
            Leads = filtered,
            TotalCount = allLeads.Count,
            NewCount = allLeads.Count(l => l.Status == LeadStatus.New),
            InProgressCount = allLeads.Count(l => l.Status == LeadStatus.InProgress),
            CompletedCount = allLeads.Count(l => l.Status == LeadStatus.Completed),
            CancelledCount = allLeads.Count(l => l.Status == LeadStatus.Cancelled),
            ExtraFieldLabel = string.IsNullOrWhiteSpace(extraLabel) ? "Доп. информация" : extraLabel
        };

        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> UpdateLeadStatus(int id, LeadStatus status, LeadStatus? filterStatus = null)
    {
        var lead = await db.LeadRequests.FindAsync(id);
        if (lead is not null)
        {
            lead.Status = status;
            await db.SaveChangesAsync();
            TempData["AdminMessage"] = $"Статус заявки #{id} обновлён.";
        }

        return RedirectToAction(nameof(Index), new { status = filterStatus });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteLead(int id, LeadStatus? filterStatus = null)
    {
        var lead = await db.LeadRequests.FindAsync(id);
        if (lead is not null)
        {
            db.LeadRequests.Remove(lead);
            await db.SaveChangesAsync();
            TempData["AdminMessage"] = $"Заявка #{id} удалена.";
        }

        return RedirectToAction(nameof(Index), new { status = filterStatus });
    }
}
