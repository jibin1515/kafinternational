using Kafgroup.Application.Common;
using Kafgroup.Application.Services;
using Kafgroup.Web.Filters;
using Microsoft.AspNetCore.Mvc;

namespace Kafgroup.Web.Controllers
{
    [RequireActivePage(NavbarSections.Subsidiaries)]
    public class SubsidiariesController : Controller
    {
        private readonly ISubsidiaryCatalogService _subsidiaryCatalog;

        public SubsidiariesController(ISubsidiaryCatalogService subsidiaryCatalog)
        {
            _subsidiaryCatalog = subsidiaryCatalog;
        }

        [HttpGet("/subsidiaries")]
        public Task<IActionResult> Index(CancellationToken cancellationToken) =>
            RenderAsync(isArabic: false, cancellationToken);

        [HttpGet("/ar/subsidiaries")]
        public Task<IActionResult> IndexAr(CancellationToken cancellationToken) =>
            RenderAsync(isArabic: true, cancellationToken);

        [HttpGet("/Home/Subsidiaries")]
        [HttpGet("/subsidiaries.html")]
        public IActionResult LegacyRedirect() => RedirectPermanent("/subsidiaries");

        [HttpGet("/ar/subsidiaries.html")]
        public IActionResult LegacyArRedirect() => RedirectPermanent("/ar/subsidiaries");

        private async Task<IActionResult> RenderAsync(bool isArabic, CancellationToken cancellationToken)
        {
            var model = await _subsidiaryCatalog.GetPublicPageAsync(isArabic, cancellationToken);
            var banner = model.PageBanner;
            var defaultTitle = isArabic ? "الشركات التابعة - KAF International" : "Subsidiaries - KAF International";

            ViewData["IsArabic"] = isArabic;
            ViewData["PageSlug"] = "subsidiaries";
            ViewData["IsDetailPage"] = false;
            ViewData["Title"] = isArabic
                ? (banner?.MetaTitleAr ?? banner?.BannerTitleAr ?? banner?.MetaTitle ?? banner?.BannerTitle ?? defaultTitle)
                : (banner?.MetaTitle ?? banner?.BannerTitle ?? defaultTitle);
            ViewData["MetaDescription"] = isArabic
                ? (banner?.MetaDescriptionAr ?? banner?.MetaDescription ?? string.Empty)
                : (banner?.MetaDescription ?? string.Empty);

            return View("Index", model);
        }
    }
}
