using Kafgroup.Application.Common;
using Kafgroup.Application.Services;
using Kafgroup.Web.Filters;
using Microsoft.AspNetCore.Mvc;

namespace Kafgroup.Web.Controllers
{
    [RequireActivePage(NavbarSections.Projects)]
    public class ProjectsController : Controller
    {
        private readonly IProjectCatalogService _projectCatalog;

        public ProjectsController(IProjectCatalogService projectCatalog)
        {
            _projectCatalog = projectCatalog;
        }

        [HttpGet("/projects")]
        public Task<IActionResult> Index(CancellationToken cancellationToken) =>
            RenderListAsync(isArabic: false, cancellationToken);

        [HttpGet("/ar/projects")]
        public Task<IActionResult> IndexAr(CancellationToken cancellationToken) =>
            RenderListAsync(isArabic: true, cancellationToken);

        [HttpGet("/projects/{identifier}")]
        public Task<IActionResult> Details(string identifier, CancellationToken cancellationToken) =>
            RenderDetailsAsync(identifier, isArabic: false, cancellationToken);

        [HttpGet("/ar/projects/{identifier}")]
        public Task<IActionResult> DetailsAr(string identifier, CancellationToken cancellationToken) =>
            RenderDetailsAsync(identifier, isArabic: true, cancellationToken);

        [HttpGet("/Home/Projects")]
        [HttpGet("/projects.html")]
        public IActionResult LegacyListRedirect() => RedirectPermanent("/projects");

        [HttpGet("/ar/projects.html")]
        public IActionResult LegacyListArRedirect() => RedirectPermanent("/ar/projects");

        [HttpGet("/Project/Details")]
        [HttpGet("/Project/Details/{identifier}")]
        [HttpGet("/Projects/Details")]
        [HttpGet("/Projects/Details/{identifier}")]
        [HttpGet("/project-details/{identifier?}")]
        [HttpGet("/project-details.html")]
        public Task<IActionResult> LegacyDetailsRedirect(string? identifier = null, string? slug = null, int? id = null, CancellationToken cancellationToken = default) =>
            RedirectLegacyDetailsAsync(isArabic: false, identifier, slug, id, cancellationToken);

        [HttpGet("/ar/project-details/{identifier?}")]
        [HttpGet("/ar/project-details.html")]
        public Task<IActionResult> LegacyDetailsArRedirect(string? identifier = null, string? slug = null, int? id = null, CancellationToken cancellationToken = default) =>
            RedirectLegacyDetailsAsync(isArabic: true, identifier, slug, id, cancellationToken);

        private async Task<IActionResult> RenderListAsync(bool isArabic, CancellationToken cancellationToken)
        {
            var model = await _projectCatalog.GetPublicListAsync(isArabic, cancellationToken);
            var banner = model.PageBanner;
            var defaultTitle = isArabic ? "مشاريعنا - KAF International" : "Projects - KAF International";

            ViewData["IsArabic"] = isArabic;
            ViewData["PageSlug"] = "projects";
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
                var byId = await _projectCatalog.GetPublicProjectByIdAsync(id, cancellationToken);
                if (byId is null || string.IsNullOrWhiteSpace(byId.PageUrl))
                {
                    return NotFound();
                }

                return RedirectPermanent($"{langPrefix}/projects/{byId.PageUrl}");
            }

            var model = await _projectCatalog.GetPublicDetailsBySlugAsync(identifier, isArabic, cancellationToken);
            if (model is null)
            {
                return NotFound();
            }

            if (!string.Equals(identifier, model.Project.PageUrl, StringComparison.Ordinal))
            {
                return RedirectPermanent($"{langPrefix}/projects/{model.Project.PageUrl}");
            }

            var project = model.Project;
            var projectsBanner = model.ProjectsPageBanner;
            var projectsTitle = isArabic
                ? (projectsBanner?.BannerTitleAr ?? projectsBanner?.BannerTitle ?? "المشاريع")
                : (projectsBanner?.BannerTitle ?? "Projects");
            var projectTitle = isArabic && !string.IsNullOrWhiteSpace(project.TitleAr) ? project.TitleAr : project.Title;

            ViewData["IsArabic"] = isArabic;
            ViewData["PageSlug"] = "projects";
            ViewData["IsDetailPage"] = true;
            ViewData["Title"] = isArabic
                ? (project.MetaTitleAr ?? project.MetaTitle ?? $"{projectTitle} - {projectsTitle}")
                : (project.MetaTitle ?? $"{projectTitle} - {projectsTitle}");
            ViewData["MetaDescription"] = isArabic
                ? (project.MetaDescriptionAr ?? project.MetaDescription ?? string.Empty)
                : (project.MetaDescription ?? string.Empty);

            return View("Details", model);
        }

        private async Task<IActionResult> RedirectLegacyDetailsAsync(bool isArabic, string? identifier, string? slug, int? id, CancellationToken cancellationToken)
        {
            var langPrefix = isArabic ? "/ar" : string.Empty;

            if (id.HasValue)
            {
                var byId = await _projectCatalog.GetPublicProjectByIdAsync(id.Value, cancellationToken);
                if (byId is not null && !string.IsNullOrWhiteSpace(byId.PageUrl))
                {
                    return RedirectPermanent($"{langPrefix}/projects/{byId.PageUrl}");
                }
            }

            var rawSlug = identifier ?? slug;
            if (!string.IsNullOrWhiteSpace(rawSlug))
            {
                if (int.TryParse(rawSlug, out var parsedId))
                {
                    var byParsedId = await _projectCatalog.GetPublicProjectByIdAsync(parsedId, cancellationToken);
                    if (byParsedId is not null && !string.IsNullOrWhiteSpace(byParsedId.PageUrl))
                    {
                        return RedirectPermanent($"{langPrefix}/projects/{byParsedId.PageUrl}");
                    }
                }

                var normalized = SlugHelper.Normalize(rawSlug);
                if (!string.IsNullOrEmpty(normalized))
                {
                    return RedirectPermanent($"{langPrefix}/projects/{normalized}");
                }
            }

            var first = await _projectCatalog.GetFirstActiveProjectAsync(cancellationToken);
            if (first is not null && !string.IsNullOrWhiteSpace(first.PageUrl))
            {
                return RedirectPermanent($"{langPrefix}/projects/{first.PageUrl}");
            }

            return RedirectPermanent($"{langPrefix}/projects");
        }
    }
}
