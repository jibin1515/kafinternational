using Kafgroup.Application.DTOs.Seo;
using Kafgroup.Application.Interfaces;
using Kafgroup.Infrastructure.Services;
using Kafgroup.Web.Areas.Admin.Services;
using Kafgroup.Web.Helpers;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Kafgroup.Web.Areas.Admin.Controllers
{
    [Authorize]
    [Area("Admin")]
    public class SeoController : Controller
    {
        private readonly ISeoAdminService _seoService;
        private readonly SeoToolsService _toolsService;
        private readonly PublicPageCatalog _catalog;
        private readonly LlmsBuilder _llms;
        private readonly SeoChecklistService _checklist;

        public SeoController(
            ISeoAdminService seoService,
            SeoToolsService toolsService,
            PublicPageCatalog catalog,
            LlmsBuilder llms,
            SeoChecklistService checklist)
        {
            _seoService = seoService;
            _toolsService = toolsService;
            _catalog = catalog;
            _llms = llms;
            _checklist = checklist;
        }

        private async Task<IActionResult> Done(string action, Func<Task<string?>> save, string saved = "Saved.")
        {
            string? error;
            try
            {
                error = await save();
            }
            catch (Exception ex)
            {
                error = ex.Message;
            }

            if (error == null)
            {
                TempData["SeoMsg"] = saved;
            }
            else
            {
                TempData["SeoErr"] = error;
            }

            return RedirectToAction(action);
        }

        [HttpGet("/admin/seo")]
        public async Task<IActionResult> Index()
        {
            var settings = await _toolsService.SettingsAsync();
            string S(string key) => settings.TryGetValue(key, out var v) ? v : string.Empty;

            var redirects = await _toolsService.RedirectsAsync();
            ViewBag.Checklist = new (string Label, bool Done, string Action)[]
            {
                ("Titles and descriptions", false, nameof(Titles)),
                ("Google Search Console verified", TrackingScript.IsToken(S(SeoKeys.GoogleVerification)), nameof(Tracking)),
                ("Google Analytics or Tag Manager connected", TrackingScript.IsGa4(S(SeoKeys.Ga4)) || TrackingScript.IsGtm(S(SeoKeys.Gtm)), nameof(Tracking)),
                ("Google Ads or Meta Pixel connected", TrackingScript.IsAds(S(SeoKeys.GoogleAds)) || TrackingScript.IsPixel(S(SeoKeys.MetaPixel)), nameof(Tracking)),
                ("Bing Webmaster verified", TrackingScript.IsToken(S(SeoKeys.BingVerification)), nameof(Tracking)),
                ("Redirects configured", redirects.Count > 0, nameof(Redirects)),
                ("AI context files reviewed", S(SeoKeys.LlmsText).Length > 0 || S(SeoKeys.LlmsFullText).Length > 0, nameof(Files)),
            };

            ViewBag.TablesMissing = _toolsService.TablesMissing;
            return View(await _seoService.LoadAllAsync());
        }

        [HttpGet("/admin/seo/checklist")]
        public IActionResult Checklist() => View((ChecklistResult?)null);

        [HttpPost("/admin/seo/checklist")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Checklist(string? run)
        {
            var host = $"{Request.Scheme}://{Request.Host}";
            return View(await _checklist.RunAsync(host, Request.IsHttps));
        }

        [HttpGet("/admin/seo/titles")]
        public async Task<IActionResult> Titles(string? type)
        {
            var groups = await _seoService.LoadAllAsync();
            ViewBag.Type = groups.Any(g => g.Type.Equals(type, StringComparison.OrdinalIgnoreCase))
                ? type!.ToLowerInvariant()
                : (groups.FirstOrDefault()?.Type ?? SeoAdminService.Pages);
            return View(groups);
        }

        [HttpPost("/admin/seo/save")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Save([FromBody] SeoSaveRequest request)
        {
            if (request == null)
            {
                return BadRequest(new { error = "Invalid request payload." });
            }

            var row = await _seoService.SaveAsync(request);
            if (row == null)
            {
                return NotFound(new { error = "This item could not be found or no longer exists." });
            }

            return Json(new
            {
                status = row.Status(),
                issues = row.Issues(),
                uses_defaults = row.UsesOnlyDefaults
            });
        }

        [HttpGet("/admin/seo/indexing")]
        public async Task<IActionResult> Indexing()
        {
            ViewBag.Rules = await _toolsService.RulesAsync();
            ViewBag.Extra = (await _toolsService.SettingsAsync()).GetValueOrDefault(SeoKeys.SitemapExtra, string.Empty);
            ViewBag.TablesMissing = _toolsService.TablesMissing;
            return View(await _catalog.GetAsync());
        }

        public sealed class RuleRequest
        {
            public string? Path { get; set; }
            public bool NoIndex { get; set; }
            public bool ExcludeFromSitemap { get; set; }
            public string? Canonical { get; set; }
        }

        [HttpPost("/admin/seo/rule")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Rule([FromBody] RuleRequest request)
        {
            if (request == null || string.IsNullOrWhiteSpace(request.Path))
            {
                return BadRequest(new { error = "Invalid page path." });
            }

            var error = await _toolsService.SaveRuleAsync(request.Path, request.NoIndex, request.ExcludeFromSitemap || request.NoIndex, request.Canonical);
            return error == null ? Json(new { ok = true }) : BadRequest(new { error });
        }

        [HttpPost("/admin/seo/sitemap-extra")]
        [ValidateAntiForgeryToken]
        public Task<IActionResult> SitemapExtra(string? extra)
            => Done(nameof(Indexing), () => _toolsService.SaveSitemapExtraAsync(extra));

        [HttpGet("/admin/seo/files")]
        public async Task<IActionResult> Files()
        {
            var settings = await _toolsService.SettingsAsync();
            var robots = settings.GetValueOrDefault(SeoKeys.RobotsTxt, string.Empty);
            ViewBag.Robots = string.IsNullOrWhiteSpace(robots) ? SeoSettingsService.DefaultRobots : robots;
            ViewBag.RobotsIsDefault = string.IsNullOrWhiteSpace(robots);

            var llmsShort = settings.GetValueOrDefault(SeoKeys.LlmsText, string.Empty);
            var llmsFull = settings.GetValueOrDefault(SeoKeys.LlmsFullText, string.Empty);
            ViewBag.LlmsShortIsAuto = string.IsNullOrWhiteSpace(llmsShort);
            ViewBag.LlmsFullIsAuto = string.IsNullOrWhiteSpace(llmsFull);
            ViewBag.LlmsShort = ViewBag.LlmsShortIsAuto ? await _llms.GenerateAsync(false) : llmsShort;
            ViewBag.LlmsFull = ViewBag.LlmsFullIsAuto ? await _llms.GenerateAsync(true) : llmsFull;
            ViewBag.TablesMissing = _toolsService.TablesMissing;
            return View();
        }

        [HttpPost("/admin/seo/robots")]
        [ValidateAntiForgeryToken]
        public Task<IActionResult> Robots(string? robots, bool reset = false)
            => Done(nameof(Files), () => _toolsService.SaveRobotsAsync(reset ? string.Empty : robots), reset ? "Back to the default robots.txt." : "Saved.");

        [HttpPost("/admin/seo/llms")]
        [ValidateAntiForgeryToken]
        public Task<IActionResult> Llms(string? which, string? text, bool reset = false)
            => Done(nameof(Files), async () =>
            {
                var full = which == "full";
                text = (text ?? string.Empty).Replace("\r\n", "\n").Trim();
                if (text.Length > 100000) return "Not saved: the text is too long.";
                if (reset || text == (await _llms.GenerateAsync(full)).Replace("\r\n", "\n").Trim()) text = string.Empty;
                await _toolsService.SetManyAsync(new Dictionary<string, string?>
                {
                    [full ? SeoKeys.LlmsFullText : SeoKeys.LlmsText] = text
                });
                return null;
            }, reset ? "Back to automatic text." : "Saved.");

        [HttpGet("/admin/seo/redirects")]
        public async Task<IActionResult> Redirects()
        {
            var list = await _toolsService.RedirectsAsync();
            ViewBag.TablesMissing = _toolsService.TablesMissing;
            return View(list);
        }

        [HttpPost("/admin/seo/redirects/add")]
        [ValidateAntiForgeryToken]
        public Task<IActionResult> RedirectAdd(string? from, string? to, bool permanent = true)
            => Done(nameof(Redirects), () => _toolsService.AddRedirectAsync(from, to, permanent), "Redirect added.");

        [HttpPost("/admin/seo/redirects/delete")]
        [ValidateAntiForgeryToken]
        public Task<IActionResult> RedirectDelete(int id)
            => Done(nameof(Redirects), async () => { await _toolsService.DeleteRedirectAsync(id); return null; }, "Redirect deleted.");

        [HttpPost("/admin/seo/redirects/toggle")]
        [ValidateAntiForgeryToken]
        public Task<IActionResult> RedirectToggle(int id)
            => Done(nameof(Redirects), async () => { await _toolsService.ToggleRedirectAsync(id); return null; }, "Saved.");

        [HttpGet("/admin/seo/tracking")]
        public async Task<IActionResult> Tracking()
        {
            var settings = await _toolsService.SettingsAsync();
            ViewBag.TablesMissing = _toolsService.TablesMissing;
            return View(settings);
        }

        [HttpPost("/admin/seo/tracking")]
        [ValidateAntiForgeryToken]
        public Task<IActionResult> Tracking(string? ga4, string? gtm, string? ads, string? pixel, string? google, string? bing)
            => Done(nameof(Tracking), () => _toolsService.SaveTrackingAsync(ga4, gtm, ads, pixel, google, bing));
    }
}
