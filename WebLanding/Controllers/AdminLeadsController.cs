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
    private const int PageSize = 25;

    protected override bool InvalidateLandingCacheOnPost => false;

    [HttpGet]
    public async Task<IActionResult> Index(LeadStatus? status = null, int page = 1)
    {
        if (page < 1) page = 1;

        var countsByStatus = await db.LeadRequests.AsNoTracking()
            .GroupBy(l => l.Status)
            .Select(g => new { Status = g.Key, Count = g.Count() })
            .ToDictionaryAsync(x => x.Status, x => x.Count);

        var totalCount = countsByStatus.Values.Sum();
        var newCount = countsByStatus.GetValueOrDefault(LeadStatus.New);
        var inProgressCount = countsByStatus.GetValueOrDefault(LeadStatus.InProgress);
        var completedCount = countsByStatus.GetValueOrDefault(LeadStatus.Completed);
        var cancelledCount = countsByStatus.GetValueOrDefault(LeadStatus.Cancelled);

        var filteredCount = status.HasValue
            ? countsByStatus.GetValueOrDefault(status.Value)
            : totalCount;

        var totalPages = Math.Max(1, (int)Math.Ceiling(filteredCount / (double)PageSize));
        if (page > totalPages) page = totalPages;

        var query = db.LeadRequests.AsNoTracking();
        if (status.HasValue)
            query = query.Where(l => l.Status == status.Value);

        var leads = await query
            .OrderByDescending(l => l.CreatedAtUtc)
            .Skip((page - 1) * PageSize)
            .Take(PageSize)
            .ToListAsync();

        var extraLabel = await db.SiteSettings.AsNoTracking()
            .Select(s => s.ExtraFieldLabel)
            .FirstOrDefaultAsync();

        var model = new AdminLeadsViewModel
        {
            SelectedStatus = status,
            Leads = leads,
            TotalCount = totalCount,
            NewCount = newCount,
            InProgressCount = inProgressCount,
            CompletedCount = completedCount,
            CancelledCount = cancelledCount,
            CurrentPage = page,
            TotalPages = totalPages,
            FilteredCount = filteredCount,
            ExtraFieldLabel = string.IsNullOrWhiteSpace(extraLabel) ? "Доп. информация" : extraLabel
        };

        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> UpdateLeadStatus(int id, LeadStatus status, LeadStatus? filterStatus = null, int page = 1)
    {
        var lead = await db.LeadRequests.FindAsync(id);
        if (lead is not null)
        {
            lead.Status = status;
            await db.SaveChangesAsync();
            TempData["AdminMessage"] = $"Статус заявки #{id} обновлён.";
        }

        return RedirectToAction(nameof(Index), new { status = filterStatus, page });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteLead(int id, LeadStatus? filterStatus = null, int page = 1)
    {
        var lead = await db.LeadRequests.FindAsync(id);
        if (lead is not null)
        {
            db.LeadRequests.Remove(lead);
            await db.SaveChangesAsync();
            TempData["AdminMessage"] = $"Заявка #{id} удалена.";
        }

        return RedirectToAction(nameof(Index), new { status = filterStatus, page });
    }
}
