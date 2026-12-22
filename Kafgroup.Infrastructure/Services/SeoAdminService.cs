using Kafgroup.Application.DTOs.Seo;
using Kafgroup.Application.Helpers;
using Kafgroup.Application.Interfaces;
using Kafgroup.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Kafgroup.Infrastructure.Services
{
    public class SeoAdminService : ISeoAdminService
    {
        private readonly KafgroupDbContext _context;

        public const string Pages = "pages";
        public const string Services = "services";
        public const string Projects = "projects";
        public const string News = "news";

        public static readonly (string Type, string Label, string Hint)[] Types =
        [
            (Pages, "Main pages", "Home, About Us, Services, Projects, Subsidiaries, Clients & Partners, News, and Contact pages."),
            (Services, "Services", "Individual engineering and contracting service detail pages."),
            (Projects, "Projects", "Individual project detail pages."),
            (News, "News & Media", "Individual news articles and corporate updates.")
        ];

        public SeoAdminService(KafgroupDbContext context)
        {
            _context = context;
        }

        public async Task<List<SeoGroup>> LoadAllAsync()
        {
            var groups = new List<SeoGroup>();
            foreach (var (type, label, hint) in Types)
            {
                groups.Add(new SeoGroup(type, label, hint, await LoadAsync(type)));
            }

            MarkDuplicateTitles(groups.SelectMany(g => g.Rows).Where(r => r.Active).ToList());
            return groups;
        }

        public async Task<List<SeoRow>> LoadAsync(string type)
        {
            switch (type?.ToLowerInvariant())
            {
                case Pages:
                    var pages = await _context.Pages
                        .OrderBy(p => p.DisplayOrder)
                        .ThenBy(p => p.Id)
                        .ToListAsync();

                    return pages.Select(p =>
                    {
                        var cleanSlug = (p.PageSlug ?? string.Empty).Trim().TrimStart('/');
                        var path = cleanSlug is "index" or "home" or ""
                            ? "/"
                            : "/" + cleanSlug;

                        return new SeoRow
                        {
                            Type = Pages,
                            Id = p.Id,
                            Name = !string.IsNullOrWhiteSpace(p.PageName) ? p.PageName : cleanSlug,
                            Path = path,
                            Active = p.IsActive,
                            Title = p.MetaTitle ?? string.Empty,
                            Description = p.MetaDescription ?? string.Empty,
                            DefaultTitle = SeoDefaults.TitleForPage(cleanSlug, p.PageName),
                            DefaultDescription = SeoDefaults.DescriptionForPage(cleanSlug)
                        };
                    }).ToList();

                case Services:
                    var services = await _context.Services
                        .OrderBy(s => s.DisplayOrder)
                        .ThenBy(s => s.Id)
                        .ToListAsync();

                    return services.Select(s =>
                    {
                        var slug = !string.IsNullOrWhiteSpace(s.PageUrl) ? s.PageUrl.TrimStart('/') : s.Id.ToString();
                        var titleName = !string.IsNullOrWhiteSpace(s.Title) ? s.Title : "Service";
                        return new SeoRow
                        {
                            Type = Services,
                            Id = s.Id,
                            Name = titleName,
                            Path = $"/services/{slug}",
                            Active = s.IsActive,
                            Title = s.MetaTitle ?? string.Empty,
                            Description = s.MetaDescription ?? string.Empty,
                            DefaultTitle = SeoDefaults.WithBrand($"{titleName} | Services"),
                            DefaultDescription = SeoDefaults.Snippet(s.ShortDescription ?? s.Overview)
                        };
                    }).ToList();

                case Projects:
                    var projects = await _context.Projects
                        .OrderBy(p => p.DisplayOrder)
                        .ThenBy(p => p.Id)
                        .ToListAsync();

                    return projects.Select(p =>
                    {
                        var slug = !string.IsNullOrWhiteSpace(p.PageUrl) ? p.PageUrl.TrimStart('/') : p.Id.ToString();
                        var titleName = !string.IsNullOrWhiteSpace(p.Title) ? p.Title : "Project";
                        return new SeoRow
                        {
                            Type = Projects,
                            Id = p.Id,
                            Name = titleName,
                            Path = $"/projects/{slug}",
                            Active = p.IsActive,
                            Title = p.MetaTitle ?? string.Empty,
                            Description = p.MetaDescription ?? string.Empty,
                            DefaultTitle = SeoDefaults.WithBrand($"{titleName} | Projects"),
                            DefaultDescription = SeoDefaults.Snippet(p.Overview)
                        };
                    }).ToList();

                case News:
                    var news = await _context.NewsArticles
                        .OrderBy(n => n.DisplayOrder)
                        .ThenByDescending(n => n.PublishedDate)
                        .ToListAsync();

                    return news.Select(n =>
                    {
                        var slug = !string.IsNullOrWhiteSpace(n.PageUrl) ? n.PageUrl.TrimStart('/') : n.Id.ToString();
                        var titleName = !string.IsNullOrWhiteSpace(n.Title) ? n.Title : "News Article";
                        return new SeoRow
                        {
                            Type = News,
                            Id = n.Id,
                            Name = titleName,
                            Path = $"/news/{slug}",
                            Active = n.IsActive,
                            Title = n.MetaTitle ?? string.Empty,
                            Description = n.MetaDescription ?? string.Empty,
                            DefaultTitle = SeoDefaults.WithBrand($"{titleName} | News"),
                            DefaultDescription = SeoDefaults.Snippet(n.Summary ?? n.Content)
                        };
                    }).ToList();

                default:
                    return new List<SeoRow>();
            }
        }

        public async Task<SeoRow?> SaveAsync(SeoSaveRequest request)
        {
            if (request == null) return null;

            var title = Clean(request.Title, 200);
            var description = Clean(request.Description, 400);

            switch (request.Type?.ToLowerInvariant())
            {
                case Pages:
                {
                    var e = await _context.Pages.FindAsync((int)request.Id);
                    if (e == null) return null;
                    e.MetaTitle = title;
                    e.MetaDescription = description;
                    await _context.SaveChangesAsync();
                    break;
                }
                case Services:
                {
                    var e = await _context.Services.FindAsync((int)request.Id);
                    if (e == null) return null;
                    e.MetaTitle = title;
                    e.MetaDescription = description;
                    await _context.SaveChangesAsync();
                    break;
                }
                case Projects:
                {
                    var e = await _context.Projects.FindAsync((int)request.Id);
                    if (e == null) return null;
                    e.MetaTitle = title;
                    e.MetaDescription = description;
                    await _context.SaveChangesAsync();
                    break;
                }
                case News:
                {
                    var e = await _context.NewsArticles.FindAsync((int)request.Id);
                    if (e == null) return null;
                    e.MetaTitle = title;
                    e.MetaDescription = description;
                    await _context.SaveChangesAsync();
                    break;
                }
                default:
                    return null;
            }

            var rows = await LoadAsync(request.Type!);
            return rows.FirstOrDefault(r => r.Id == request.Id);
        }

        private static void MarkDuplicateTitles(List<SeoRow> rows)
        {
            var dup = rows
                .Where(r => !string.IsNullOrWhiteSpace(r.EffectiveTitle))
                .GroupBy(r => r.EffectiveTitle.Trim(), StringComparer.OrdinalIgnoreCase)
                .Where(g => g.Count() > 1)
                .SelectMany(g => g)
                .ToHashSet();

            foreach (var r in rows)
            {
                r.DuplicateTitle = dup.Contains(r);
            }
        }

        private static string? Clean(string? s, int max)
        {
            if (string.IsNullOrWhiteSpace(s)) return null;
            var t = s.Trim();
            return t.Length <= max ? t : t[..max];
        }
    }
}
