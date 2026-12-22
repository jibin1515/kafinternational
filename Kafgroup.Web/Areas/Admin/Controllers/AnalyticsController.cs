using Kafgroup.Application.Analytics;
using Kafgroup.Web.Analytics;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Kafgroup.Web.Areas.Admin.Controllers
{
    [Authorize]
    [Area("Admin")]
    public class AnalyticsController : Controller
    {
        private const int MaxRows = 5000;
        private readonly AnalyticsReportService _reports;
        private readonly ILogger<AnalyticsController> _log;

        public AnalyticsController(AnalyticsReportService reports, ILogger<AnalyticsController> log)
        {
            _reports = reports;
            _log = log;
        }

        [HttpGet("/admin/visits")]
        public IActionResult Visits()
        {
            return View();
        }

        [HttpGet("/admin")]
        [HttpGet("/admin/analytics")]
        public IActionResult AnalyticsRedirect() => Redirect("/admin/visits");

        private void NoStore()
        {
            Response.Headers.CacheControl = "no-store, no-cache, max-age=0";
            Response.Headers.Pragma = "no-cache";
        }

        [HttpGet("/admin/analytics/data")]
        public async Task<IActionResult> Data(string? range, int hf = 0, int ht = 24, int rows = 0, int skip = 0, bool bots = false, bool fresh = false, CancellationToken ct = default)
        {
            NoStore();
            try
            {
                var loaded = await _reports.LoadAsync(range, hf, ht, fresh, ct);
                return Json(new
                {
                    configured = _reports.IsConfigured,
                    timeZone = _reports.TimeZoneId,
                    generatedAt = loaded.GeneratedAt,
                    stale = loaded.Stale,
                    report = AnalyticsReportBuilder.Build(loaded.Data, loaded.Query),
                    visits = rows > 0 ? AnalyticsReportBuilder.Rows(loaded.Data, loaded.Query, bots, Math.Max(0, skip), Math.Clamp(rows, 1, MaxRows)) : null
                });
            }
            catch (Exception ex) when (ex is not OperationCanceledException)
            {
                _log.LogError(ex, "Could not load analytics data.");
                return StatusCode(500, new { error = "Could not read the analytics data." });
            }
        }

        [HttpGet("/admin/analytics/visits")]
        public async Task<IActionResult> VisitsData(string? range, int hf = 0, int ht = 24, bool bots = false, int skip = 0, int take = 25, CancellationToken ct = default)
        {
            NoStore();
            try
            {
                var loaded = await _reports.LoadAsync(range, hf, ht, false, ct);
                return Json(AnalyticsReportBuilder.Rows(loaded.Data, loaded.Query, bots, Math.Max(0, skip), Math.Clamp(take, 1, MaxRows)));
            }
            catch (Exception ex) when (ex is not OperationCanceledException)
            {
                _log.LogError(ex, "Could not load visits.");
                return StatusCode(500, new { error = "Could not read the visits." });
            }
        }
    }
}
