using Kafgroup.Application.Common;
using Kafgroup.Application.Services;
using Kafgroup.Web.Filters;
using Microsoft.AspNetCore.Mvc;

namespace Kafgroup.Web.Controllers
{
    [RequireActivePage(NavbarSections.Services)]
    public class ServicesController : Controller
    {
        private readonly IServiceCatalogService _serviceCatalog;

        public ServicesController(IServiceCatalogService serviceCatalog)
        {
            _serviceCatalog = serviceCatalog;
        }

        [HttpGet("/services")]
        public Task<IActionResult> Index(CancellationToken cancellationToken) =>
            RenderListAsync(isArabic: false, cancellationToken);

        [HttpGet("/ar/services")]
        public Task<IActionResult> IndexAr(CancellationToken cancellationToken) =>
            RenderListAsync(isArabic: true, cancellationToken);

        [HttpGet("/services/{identifier}")]
        public Task<IActionResult> Details(string identifier, CancellationToken cancellationToken) =>
            RenderDetailsAsync(identifier, isArabic: false, cancellationToken);

        [HttpGet("/ar/services/{identifier}")]
        public Task<IActionResult> DetailsAr(string identifier, CancellationToken cancellationToken) =>
            RenderDetailsAsync(identifier, isArabic: true, cancellationToken);

        [HttpGet("/Home/Services")]
        [HttpGet("/services.html")]
        public IActionResult LegacyListRedirect() => RedirectPermanent("/services");

        [HttpGet("/ar/services.html")]
        public IActionResult LegacyListArRedirect() => RedirectPermanent("/ar/services");

        [HttpGet("/Service/Details")]
        [HttpGet("/Service/Details/{identifier}")]
        [HttpGet("/Services/Details")]
        [HttpGet("/Services/Details/{identifier}")]
        [HttpGet("/service-details/{identifier?}")]
        [HttpGet("/services-details.html")]
        public Task<IActionResult> LegacyDetailsRedirect(string? identifier = null, string? slug = null, int? id = null, CancellationToken cancellationToken = default) =>
            RedirectLegacyDetailsAsync(isArabic: false, identifier, slug, id, cancellationToken);

        [HttpGet("/ar/services-details.html")]
        public Task<IActionResult> LegacyDetailsArRedirect(string? identifier = null, string? slug = null, int? id = null, CancellationToken cancellationToken = default) =>
            RedirectLegacyDetailsAsync(isArabic: true, identifier, slug, id, cancellationToken);

        private async Task<IActionResult> RenderListAsync(bool isArabic, CancellationToken cancellationToken)
        {
            var model = await _serviceCatalog.GetPublicListAsync(isArabic, cancellationToken);
            var banner = model.PageBanner;
            var defaultTitle = isArabic ? "خدماتنا - KAF International" : "Services - KAF International";

            ViewData["IsArabic"] = isArabic;
            ViewData["PageSlug"] = "services";
            ViewData["IsDetailPage"] = false;
            ViewData["Title"] = isArabic
                ? (banner?.MetaTitleAr ?? banner?.BannerTitleAr ?? banner?.MetaTitle ?? banner?.BannerTitle ?? defaultTitle)
                : (banner?.MetaTitle ?? banner?.BannerTitle ?? defaultTitle);
            ViewData["MetaDescription"] = isArabic
                ? (banner?.MetaDescriptionAr ?? banner?.MetaDescription ?? string.Empty)
                : (banner?.MetaDescription ?? string.Empty);

            return View("Index", model);
        }

        private async Task<IActionResult> RenderDetailsAsync(string identifier, bool isArabic, CancellationToken cancellationToken)
        {
            var langPrefix = isArabic ? "/ar" : string.Empty;

            if (int.TryParse(identifier, out var id))
            {
                var byId = await _serviceCatalog.GetPublicServiceByIdAsync(id, cancellationToken);
                if (byId is null || string.IsNullOrWhiteSpace(byId.PageUrl))
                {
                    return NotFound();
                }

                return RedirectPermanent($"{langPrefix}/services/{byId.PageUrl}");
            }

            var model = await _serviceCatalog.GetPublicDetailsBySlugAsync(identifier, isArabic, cancellationToken);
            if (model is null)
            {
                return NotFound();
            }

            if (!string.Equals(identifier, model.Service.PageUrl, StringComparison.Ordinal))
            {
                return RedirectPermanent($"{langPrefix}/services/{model.Service.PageUrl}");
            }

            var service = model.Service;
            var categoryBanner = model.ServicesPageBanner;
            var serviceTitle = isArabic && !string.IsNullOrWhiteSpace(service.TitleAr) ? service.TitleAr : service.Title;
            var categoryTitle = isArabic
                ? (categoryBanner?.BannerTitleAr ?? categoryBanner?.BannerTitle ?? "الخدمات")
                : (categoryBanner?.BannerTitle ?? "Services");

            ViewData["IsArabic"] = isArabic;
            ViewData["PageSlug"] = "services";
            ViewData["IsDetailPage"] = true;
            ViewData["Title"] = isArabic
                ? (service.MetaTitleAr ?? service.MetaTitle ?? $"{serviceTitle} - {categoryTitle}")
                : (service.MetaTitle ?? $"{serviceTitle} - {categoryTitle}");
            ViewData["MetaDescription"] = isArabic
                ? (service.MetaDescriptionAr ?? service.ShortDescriptionAr ?? service.MetaDescription ?? service.ShortDescription ?? string.Empty)
                : (service.MetaDescription ?? service.ShortDescription ?? string.Empty);

            return View("Details", model);
        }

        private async Task<IActionResult> RedirectLegacyDetailsAsync(bool isArabic, string? identifier, string? slug, int? id, CancellationToken cancellationToken)
        {
            var langPrefix = isArabic ? "/ar" : string.Empty;

            if (id.HasValue)
            {
                var byId = await _serviceCatalog.GetPublicServiceByIdAsync(id.Value, cancellationToken);
                if (byId is not null && !string.IsNullOrWhiteSpace(byId.PageUrl))
                {
                    return RedirectPermanent($"{langPrefix}/services/{byId.PageUrl}");
                }
            }

            var rawSlug = identifier ?? slug;
            if (!string.IsNullOrWhiteSpace(rawSlug))
            {
                if (int.TryParse(rawSlug, out var parsedId))
                {
                    var byParsedId = await _serviceCatalog.GetPublicServiceByIdAsync(parsedId, cancellationToken);
                    if (byParsedId is not null && !string.IsNullOrWhiteSpace(byParsedId.PageUrl))
                    {
                        return RedirectPermanent($"{langPrefix}/services/{byParsedId.PageUrl}");
                    }
                }

                var normalized = SlugHelper.Normalize(rawSlug);
                if (!string.IsNullOrEmpty(normalized))
                {
                    return RedirectPermanent($"{langPrefix}/services/{normalized}");
                }
            }

            var first = await _serviceCatalog.GetFirstActiveServiceAsync(cancellationToken);
            if (first is not null && !string.IsNullOrWhiteSpace(first.PageUrl))
            {
                return RedirectPermanent($"{langPrefix}/services/{first.PageUrl}");
            }

            return RedirectPermanent($"{langPrefix}/services");
        }
    }
}
