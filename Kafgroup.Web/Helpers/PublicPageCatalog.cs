using System.Text.RegularExpressions;
using Kafgroup.Application.Common;
using Kafgroup.Application.Helpers;
using Kafgroup.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Kafgroup.Web.Helpers
{
    public sealed record PublicPage(string Section, string Path, string Title, string? Description, DateTime? Modified);

    public sealed class PublicPageCatalog
    {
        private readonly KafgroupDbContext _db;
        private readonly SeoSettingsService _seo;

        public PublicPageCatalog(KafgroupDbContext db, SeoSettingsService seo)
        {
            _db = db;
            _seo = seo;
        }

        public async Task<List<PublicPage>> GetListedAsync()
        {
            var snapshot = await _seo.GetAsync();
            var all = await GetAsync();
            return all.Where(p =>
            {
                var rule = snapshot.Rule(p.Path);
                return rule == null || (!rule.NoIndex && !rule.ExcludeFromSitemap);
            }).ToList();
        }

        public async Task<List<PublicPage>> GetAsync()
        {
            var result = new List<PublicPage>();

            // 1. Central Pages from DB
            var allPages = await _db.Pages.AsNoTracking()
                .OrderBy(p => p.DisplayOrder)
                .ThenBy(p => p.Id)
                .ToListAsync();

            var inactiveSlugs = allPages
                .Where(p => !p.IsActive)
                .Select(p => StandardPages.NormalizeSlug(p.PageSlug))
                .Where(s => !string.IsNullOrEmpty(s))
                .ToHashSet(StringComparer.OrdinalIgnoreCase);

            foreach (var page in allPages.Where(p => p.IsActive))
            {
                var cleanSlug = (page.PageSlug ?? string.Empty).Trim().TrimStart('/');
                var path = cleanSlug is "index" or "home" or "" ? "/" : "/" + cleanSlug;
                var title = !string.IsNullOrWhiteSpace(page.MetaTitle)
                    ? page.MetaTitle!
                    : SeoDefaults.TitleForPage(cleanSlug, page.PageName);
                var desc = !string.IsNullOrWhiteSpace(page.MetaDescription)
                    ? page.MetaDescription!
                    : SeoDefaults.DescriptionForPage(cleanSlug);
                result.Add(new PublicPage("Main Pages", path, title, desc, page.UpdatedDate ?? page.CreatedDate));
            }

            // Ensure standard core routes appear unless explicitly marked Inactive in Pages & Banners
            foreach (var def in StandardPages.Definitions)
            {
                if (inactiveSlugs.Contains(def.Slug))
                {
                    continue;
                }

                var path = def.Slug == StandardPages.HomeSlug ? "/" : "/" + def.Slug;
                if (result.All(p => !string.Equals(p.Path, path, StringComparison.OrdinalIgnoreCase)))
                {
                    result.Add(new PublicPage("Main Pages", path, def.DefaultSeoTitle, def.DefaultSeoDescription, null));
                }
            }

            // 2. Services Details
            if (!inactiveSlugs.Contains(NavbarSections.Services))
            {
                var services = await _db.Services.AsNoTracking()
                    .Where(s => s.IsActive)
                    .OrderBy(s => s.DisplayOrder)
                    .ThenBy(s => s.Id)
                    .ToListAsync();
                foreach (var s in services)
                {
                    var slug = !string.IsNullOrWhiteSpace(s.PageUrl) ? s.PageUrl.TrimStart('/') : s.Id.ToString();
                    var path = $"/services/{slug}";
                    var title = !string.IsNullOrWhiteSpace(s.MetaTitle) ? s.MetaTitle! : SeoDefaults.WithBrand($"{s.Title} | Services");
                    var desc = !string.IsNullOrWhiteSpace(s.MetaDescription) ? s.MetaDescription! : SeoDefaults.Snippet(s.ShortDescription ?? s.Overview);
                    result.Add(new PublicPage("Services", path, title, desc, s.UpdatedDate ?? s.CreatedDate));
                }
            }

            // 3. Project Details
            if (!inactiveSlugs.Contains(NavbarSections.Projects))
            {
                var projects = await _db.Projects.AsNoTracking()
                    .Where(p => p.IsActive)
                    .OrderBy(p => p.DisplayOrder)
                    .ThenBy(p => p.Id)
                    .ToListAsync();
                foreach (var p in projects)
                {
                    var slug = !string.IsNullOrWhiteSpace(p.PageUrl) ? p.PageUrl.TrimStart('/') : p.Id.ToString();
                    var path = $"/projects/{slug}";
                    var title = !string.IsNullOrWhiteSpace(p.MetaTitle) ? p.MetaTitle! : SeoDefaults.WithBrand($"{p.Title} | Projects");
                    var desc = !string.IsNullOrWhiteSpace(p.MetaDescription) ? p.MetaDescription! : SeoDefaults.Snippet(p.Overview);
                    result.Add(new PublicPage("Projects", path, title, desc, p.UpdatedDate ?? p.CreatedDate));
                }
            }

            // 4. News Articles
            if (!inactiveSlugs.Contains(NavbarSections.News))
            {
                var news = await _db.NewsArticles.AsNoTracking()
                    .Where(n => n.IsActive)
                    .OrderBy(n => n.DisplayOrder)
                    .ThenByDescending(n => n.PublishedDate)
                    .ToListAsync();
                foreach (var n in news)
                {
                    var slug = !string.IsNullOrWhiteSpace(n.PageUrl) ? n.PageUrl.TrimStart('/') : n.Id.ToString();
                    var path = $"/news/{slug}";
                    var title = !string.IsNullOrWhiteSpace(n.MetaTitle) ? n.MetaTitle! : SeoDefaults.WithBrand($"{n.Title} | News");
                    var desc = !string.IsNullOrWhiteSpace(n.MetaDescription) ? n.MetaDescription! : SeoDefaults.Snippet(n.Summary ?? n.Content);
                    result.Add(new PublicPage("News & Media", path, title, desc, n.PublishedDate));
                }
            }

            return result;
        }

        public static string Clean(string? text) => Regex.Replace(text ?? string.Empty, @"\s+", " ").Trim();
    }
}
