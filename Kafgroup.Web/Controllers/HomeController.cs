using Kafgroup.Application.Common;
using Kafgroup.Application.Services;
using Kafgroup.Web.Models;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

namespace Kafgroup.Web.Controllers
{
    public class HomeController : Controller
    {
        private readonly IHomepageService _homepageService;
        private readonly IPageSettingService _pageSettingService;

        public HomeController(IHomepageService homepageService, IPageSettingService pageSettingService)
        {
            _homepageService = homepageService;
            _pageSettingService = pageSettingService;
        }

        [HttpGet("/")]
        [HttpGet("/en")]
        public Task<IActionResult> Index(CancellationToken cancellationToken) =>
            RenderHomepageAsync(isArabic: false, cancellationToken);

        [HttpGet("/ar")]
        public Task<IActionResult> IndexAr(CancellationToken cancellationToken) =>
            RenderHomepageAsync(isArabic: true, cancellationToken);

        private async Task<IActionResult> RenderHomepageAsync(bool isArabic, CancellationToken cancellationToken)
        {
            var model = await _homepageService.GetPublicHomepageAsync(isArabic, cancellationToken);
            var pageSeo = await _pageSettingService.GetBySlugAsync(StandardPages.HomeSlug, activeOnly: true, cancellationToken);

            ViewData["IsArabic"] = isArabic;
            ViewData["PageSlug"] = StandardPages.HomeSlug;
            ViewData["IsDetailPage"] = false;
            ViewData["Title"] = isArabic
                ? (!string.IsNullOrWhiteSpace(pageSeo?.MetaTitleAr) ? pageSeo!.MetaTitleAr
                    : (!string.IsNullOrWhiteSpace(pageSeo?.MetaTitle) ? pageSeo!.MetaTitle : "KAF | INTERNATIONAL"))
                : (!string.IsNullOrWhiteSpace(pageSeo?.MetaTitle) ? pageSeo!.MetaTitle : "KAF | INTERNATIONAL");
            ViewData["MetaDescription"] = isArabic
                ? (pageSeo?.MetaDescriptionAr ?? pageSeo?.MetaDescription ?? string.Empty)
                : (pageSeo?.MetaDescription ?? string.Empty);

            return View("Index", model);
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
