using BookStore.Web.Services;
using Microsoft.AspNetCore.Mvc;

namespace BookStore.Web.Areas.Gravity.Controllers;

[Area("Gravity")]
public class ReportsController : Controller
{
    private readonly PublisherReportRepository _reports;

    public ReportsController(PublisherReportRepository reports)
    {
        _reports = reports;
    }

    public async Task<IActionResult> Index(string? search = null, int top = 20)
    {
        ViewBag.Search = search;
        ViewBag.Top = Math.Clamp(top, 1, 500);
        var stats = await _reports.GetStatsAsync(search, top);
        return View(stats);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> MergePublishers(int fromId, int toId)
    {
        try
        {
            var moved = await _reports.MergePublishersAsync(fromId, toId);
            TempData["Success"] = $"Scalono wydawcę #{fromId} do #{toId} (przeniesiono książek: {moved}).";
        }
        catch (InvalidOperationException ex)
        {
            TempData["Error"] = ex.Message;
        }

        return RedirectToAction(nameof(Index));
    }
}
