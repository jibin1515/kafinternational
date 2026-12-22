using Kafgroup.Application.Common;
using Kafgroup.Application.PageSpeed;
using Kafgroup.Application.Services;
using Kafgroup.Web.PageSpeed;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Kafgroup.Web.Areas.Admin.Controllers
{
    [Authorize]
    [Area("Admin")]
    public class PageSpeedController : Controller
    {
        private readonly PageSpeedService _pageSpeed;
        private readonly IPageSettingService _pageSettingService;
        private readonly ILogger<PageSpeedController> _log;

        public PageSpeedController(
            PageSpeedService pageSpeed,
            IPageSettingService pageSettingService,
            ILogger<PageSpeedController> log)
        {
            _pageSpeed = pageSpeed;
            _pageSettingService = pageSettingService;
            _log = log;
        }

        [HttpGet("/admin/pagespeed")]
        public async Task<IActionResult> Index(CancellationToken ct)
        {
            ViewBag.SiteUrl = _pageSpeed.SiteUrl;
            ViewBag.HasApiKey = _pageSpeed.HasApiKey;

            var pages = new List<(string Path, string Name)>();
            foreach (var def in StandardPages.Definitions)
            {
                var path = def.Slug == StandardPages.HomeSlug ? "/" : "/" + def.Slug;
                pages.Add((path, def.Slug == StandardPages.HomeSlug ? "Home page" : def.Name));
            }

            try
            {
                var dbPages = await _pageSettingService.GetAllAsync(ct);
                foreach (var p in dbPages.Where(p => p.IsActive && !string.IsNullOrWhiteSpace(p.PageSlug)))
                {
                    var clean = p.PageSlug.Trim().TrimStart('/');
                    var path = clean is "index" or "home" or "" ? "/" : "/" + clean;
                    if (!pages.Any(x => string.Equals(x.Path, path, StringComparison.OrdinalIgnoreCase)))
                    {
                        pages.Add((path, p.PageName));
                    }
                }
            }
            catch (Exception ex)
            {
                _log.LogWarning(ex, "Could not load dynamic pages from database for PageSpeed test list.");
            }

            ViewBag.Pages = pages;
            return View();
        }

        [HttpGet("/admin/pagespeed/run")]
        public async Task<IActionResult> Run(string? url, string? strategy, bool refresh = false, CancellationToken ct = default)
        {
            Response.Headers.CacheControl = "no-store";

            var device = PageSpeedUrl.NormalizeStrategy(strategy);
            if (device is null)
                return BadRequest(new { error = "Choose mobile or desktop." });
            if (!_pageSpeed.TryResolveUrl(url, out var address, out var problem))
                return BadRequest(new { error = problem });

            try
            {
                var run = await _pageSpeed.RunAsync(address, device, refresh, ct);
                return Json(new
                {
                    hasApiKey = _pageSpeed.HasApiKey,
                    cached = run.Cached,
                    ranAt = run.RanAtUtc,
                    report = run.Report
                });
            }
            catch (PageSpeedException ex)
            {
                return StatusCode(ex.StatusCode, new { error = ex.Message });
            }
            catch (Exception ex) when (ex is not OperationCanceledException)
            {
                _log.LogError(ex, "PageSpeed test failed for {Url} ({Strategy}).", address, device);
                return StatusCode(500, new { error = "The test could not be completed. Please try again." });
            }
        }
    }
}
