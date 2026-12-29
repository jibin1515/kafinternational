using Kafgroup.Application.Common;
using Kafgroup.Application.Services;
using Kafgroup.Web.Filters;
using Microsoft.AspNetCore.Mvc;

namespace Kafgroup.Web.Controllers
{
    [RequireActivePage(NavbarSections.Clients)]
    public class ClientsController : Controller
    {
        private readonly IClientCatalogService _clientCatalog;

        public ClientsController(IClientCatalogService clientCatalog)
        {
            _clientCatalog = clientCatalog;
        }

        [HttpGet("/clients-partners")]
        public Task<IActionResult> Index(CancellationToken cancellationToken) =>
            RenderAsync(isArabic: false, cancellationToken);

        [HttpGet("/ar/clients-partners")]
        public Task<IActionResult> IndexAr(CancellationToken cancellationToken) =>
            RenderAsync(isArabic: true, cancellationToken);

        [HttpGet("/clients")]
        [HttpGet("/Home/Clients")]
        [HttpGet("/Home/ClientsPartners")]
        [HttpGet("/clients-partners.html")]
        public IActionResult LegacyRedirect() => RedirectPermanent("/clients-partners");

        [HttpGet("/ar/clients")]
        [HttpGet("/ar/clients-partners.html")]
        public IActionResult LegacyArRedirect() => RedirectPermanent("/ar/clients-partners");

        private async Task<IActionResult> RenderAsync(bool isArabic, CancellationToken cancellationToken)
        {
            var model = await _clientCatalog.GetPublicPageAsync(isArabic, cancellationToken);
            var banner = model.PageBanner;
            var defaultTitle = isArabic ? "العملاء والشركاء - KAF International" : "Clients & Partners - KAF International";

            ViewData["IsArabic"] = isArabic;
            ViewData["PageSlug"] = "clients-partners";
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
