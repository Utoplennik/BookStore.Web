using BookStore.Web.Middleware;
using BookStore.Web.Services;
using Microsoft.AspNetCore.Mvc;

namespace BookStore.Web.Areas.Admin.Controllers;

[Area("Admin")]
public class DashboardController : Controller
{
    private readonly RequestStats _stats;
    private readonly PublisherReportRepository _reports;

    public DashboardController(RequestStats stats, PublisherReportRepository reports)
    {
        _stats = stats;
        _reports = reports;
    }

    public IActionResult Index()
    {
        ViewBag.TotalRequests = _stats.Total;
        return View();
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
