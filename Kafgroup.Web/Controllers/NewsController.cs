using Kafgroup.Application.Common;
using Kafgroup.Application.Services;
using Kafgroup.Web.Filters;
using Microsoft.AspNetCore.Mvc;

namespace Kafgroup.Web.Controllers
{
    [RequireActivePage(NavbarSections.News)]
    public class NewsController : Controller
    {
        private readonly INewsCatalogService _newsCatalog;

        public NewsController(INewsCatalogService newsCatalog)
        {
            _newsCatalog = newsCatalog;
        }

        [HttpGet("/news")]
        public Task<IActionResult> Index(CancellationToken cancellationToken) =>
            RenderListAsync(isArabic: false, cancellationToken);

        [HttpGet("/ar/news")]
        public Task<IActionResult> IndexAr(CancellationToken cancellationToken) =>
            RenderListAsync(isArabic: true, cancellationToken);

        [HttpGet("/news/{identifier}")]
        public Task<IActionResult> Details(string identifier, CancellationToken cancellationToken) =>
            RenderDetailsAsync(identifier, isArabic: false, cancellationToken);

        [HttpGet("/ar/news/{identifier}")]
        public Task<IActionResult> DetailsAr(string identifier, CancellationToken cancellationToken) =>
            RenderDetailsAsync(identifier, isArabic: true, cancellationToken);

        [HttpGet("/Home/News")]
        [HttpGet("/news.html")]
        public IActionResult LegacyListRedirect() => RedirectPermanent("/news");

        [HttpGet("/ar/news.html")]
        public IActionResult LegacyListArRedirect() => RedirectPermanent("/ar/news");

        [HttpGet("/News/Details")]
        [HttpGet("/News/Details/{identifier}")]
        [HttpGet("/news-details/{identifier?}")]
        [HttpGet("/news-details.html")]
        public Task<IActionResult> LegacyDetailsRedirect(string? identifier = null, string? slug = null, int? id = null, CancellationToken cancellationToken = default) =>
            RedirectLegacyDetailsAsync(isArabic: false, identifier, slug, id, cancellationToken);

        [HttpGet("/ar/news-details/{identifier?}")]
        [HttpGet("/ar/news-details.html")]
        public Task<IActionResult> LegacyDetailsArRedirect(string? identifier = null, string? slug = null, int? id = null, CancellationToken cancellationToken = default) =>
            RedirectLegacyDetailsAsync(isArabic: true, identifier, slug, id, cancellationToken);

        private async Task<IActionResult> RenderListAsync(bool isArabic, CancellationToken cancellationToken)
        {
            var model = await _newsCatalog.GetPublicListAsync(isArabic, cancellationToken);
            var banner = model.PageBanner;
            var defaultTitle = isArabic ? "الأخبار - KAF International" : "News - KAF International";

            ViewData["IsArabic"] = isArabic;
            ViewData["PageSlug"] = "news";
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
                var byId = await _newsCatalog.GetPublicArticleByIdAsync(id, cancellationToken);
                if (byId is null || string.IsNullOrWhiteSpace(byId.PageUrl))
                {
                    return NotFound();
                }

                return RedirectPermanent($"{langPrefix}/news/{byId.PageUrl}");
            }

            var model = await _newsCatalog.GetPublicDetailsBySlugAsync(identifier, isArabic, cancellationToken);
            if (model is null)
            {
                return NotFound();
            }

            if (!string.Equals(identifier, model.Article.PageUrl, StringComparison.Ordinal))
            {
                return RedirectPermanent($"{langPrefix}/news/{model.Article.PageUrl}");
            }

            var article = model.Article;
            var newsBanner = model.NewsPageBanner;
            var newsTitle = isArabic
                ? (newsBanner?.BannerTitleAr ?? newsBanner?.BannerTitle ?? "الأخبار")
                : (newsBanner?.BannerTitle ?? "News");
            var articleTitle = isArabic && !string.IsNullOrWhiteSpace(article.TitleAr) ? article.TitleAr : article.Title;

            ViewData["IsArabic"] = isArabic;
            ViewData["PageSlug"] = "news";
            ViewData["IsDetailPage"] = true;
            ViewData["Title"] = isArabic
                ? (article.MetaTitleAr ?? article.MetaTitle ?? $"{articleTitle} - {newsTitle}")
                : (article.MetaTitle ?? $"{articleTitle} - {newsTitle}");
            ViewData["MetaDescription"] = isArabic
                ? (article.MetaDescriptionAr ?? article.MetaDescription ?? string.Empty)
                : (article.MetaDescription ?? string.Empty);

            return View("Details", model);
        }

        private async Task<IActionResult> RedirectLegacyDetailsAsync(bool isArabic, string? identifier, string? slug, int? id, CancellationToken cancellationToken)
        {
            var langPrefix = isArabic ? "/ar" : string.Empty;

            if (id.HasValue)
            {
                var byId = await _newsCatalog.GetPublicArticleByIdAsync(id.Value, cancellationToken);
                if (byId is not null && !string.IsNullOrWhiteSpace(byId.PageUrl))
                {
                    return RedirectPermanent($"{langPrefix}/news/{byId.PageUrl}");
                }
            }

            var rawSlug = identifier ?? slug;
            if (!string.IsNullOrWhiteSpace(rawSlug))
            {
                if (int.TryParse(rawSlug, out var parsedId))
                {
                    var byParsedId = await _newsCatalog.GetPublicArticleByIdAsync(parsedId, cancellationToken);
                    if (byParsedId is not null && !string.IsNullOrWhiteSpace(byParsedId.PageUrl))
                    {
                        return RedirectPermanent($"{langPrefix}/news/{byParsedId.PageUrl}");
                    }
                }

                var normalized = SlugHelper.Normalize(rawSlug);
                if (!string.IsNullOrEmpty(normalized))
                {
                    return RedirectPermanent($"{langPrefix}/news/{normalized}");
                }
            }

            var first = await _newsCatalog.GetFirstActiveArticleAsync(cancellationToken);
            if (first is not null && !string.IsNullOrWhiteSpace(first.PageUrl))
            {
                return RedirectPermanent($"{langPrefix}/news/{first.PageUrl}");
            }

            return RedirectPermanent($"{langPrefix}/news");
        }
    }
}
