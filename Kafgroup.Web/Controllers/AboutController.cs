using Kafgroup.Application.Common;
using Kafgroup.Application.Services;
using Kafgroup.Web.Filters;
using Microsoft.AspNetCore.Mvc;

namespace Kafgroup.Web.Controllers
{
    [RequireActivePage(NavbarSections.About)]
    public class AboutController : Controller
    {
        private readonly IAboutService _aboutService;

        public AboutController(IAboutService aboutService)
        {
            _aboutService = aboutService;
        }

        [HttpGet("/about")]
        public async Task<IActionResult> Index(CancellationToken cancellationToken)
        {
            return await RenderAboutAsync(isArabic: false, cancellationToken);
        }

        [HttpGet("/ar/about")]
        public async Task<IActionResult> IndexAr(CancellationToken cancellationToken)
        {
            return await RenderAboutAsync(isArabic: true, cancellationToken);
        }

        [HttpGet("/Home/About")]
        [HttpGet("/about.html")]
        public IActionResult LegacyRedirect() => RedirectPermanent("/about");

        private async Task<IActionResult> RenderAboutAsync(bool isArabic, CancellationToken cancellationToken)
        {
            var model = await _aboutService.GetPublicPageAsync(isArabic, cancellationToken);
            var banner = model.PageBanner;

            ViewData["IsArabic"] = isArabic;
            ViewData["PageSlug"] = "about";
            ViewData["IsDetailPage"] = false;
            ViewData["Title"] = isArabic
                ? (banner?.MetaTitleAr ?? banner?.BannerTitleAr ?? banner?.MetaTitle ?? banner?.BannerTitle ?? "About Us - KAF International")
                : (banner?.MetaTitle ?? banner?.BannerTitle ?? "About Us - KAF International");
            ViewData["MetaDescription"] = isArabic
                ? (banner?.MetaDescriptionAr ?? banner?.MetaDescription ?? string.Empty)
                : (banner?.MetaDescription ?? string.Empty);

            return View("Index", model);
        }
    }
}
