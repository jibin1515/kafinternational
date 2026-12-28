using Kafgroup.Application.Common;
using Kafgroup.Application.DTOs;
using Kafgroup.Application.Interfaces;
using Kafgroup.Domain.Entities;

namespace Kafgroup.Application.Services
{
    public class NavbarService : INavbarService
    {
        private readonly INavbarRepository _navbarRepository;
        private readonly ICmsRepository _cmsRepository;
        private readonly IHomepageService _homepageService;

        public NavbarService(
            INavbarRepository navbarRepository,
            ICmsRepository cmsRepository,
            IHomepageService homepageService)
        {
            _navbarRepository = navbarRepository;
            _cmsRepository = cmsRepository;
            _homepageService = homepageService;
        }

        public async Task<NavbarAdminDashboardDto> GetAdminDashboardAsync(CancellationToken cancellationToken = default)
        {
            var navRows = await _navbarRepository.GetAllAsync(cancellationToken);
            var pages = await _cmsRepository.GetOrderedListAsync<PageSetting>(activeOnly: false, cancellationToken);
            var homepageDashboard = await _homepageService.GetAdminDashboardAsync(cancellationToken);

            var navLookup = navRows.ToDictionary(x => x.MenuKey, x => x.IsActive, StringComparer.OrdinalIgnoreCase);
            var pagesBySlug = new Dictionary<string, PageSetting>(StringComparer.OrdinalIgnoreCase);
            foreach (var p in pages)
            {
                var slug = StandardPages.NormalizeSlug(p.PageSlug);
                if (!string.IsNullOrEmpty(slug))
                {
                    pagesBySlug.TryAdd(slug, p);
                }
            }

            var items = new List<NavbarMenuAdminItemDto>(NavbarSections.All.Count);
            foreach (var def in NavbarSections.All)
            {
                pagesBySlug.TryGetValue(def.Key, out var pg);

                var menuName = !string.IsNullOrWhiteSpace(pg?.PageName) ? pg!.PageName : def.DefaultName;
                var menuNameAr = !string.IsNullOrWhiteSpace(pg?.PageNameAr)
                    ? pg!.PageNameAr!
                    : (!string.IsNullOrWhiteSpace(pg?.BannerTitleAr) ? pg!.BannerTitleAr! : def.DefaultNameAr);

                var isVisible = !navLookup.TryGetValue(def.Key, out var active) || active;
                bool? homepageActive = null;
                if (!string.IsNullOrWhiteSpace(def.HomepageSectionKey)
                    && homepageDashboard.SectionActiveStates.TryGetValue(def.HomepageSectionKey, out var sectionState))
                {
                    homepageActive = sectionState;
                }

                items.Add(new NavbarMenuAdminItemDto
                {
                    MenuKey = def.Key,
                    MenuName = menuName,
                    MenuNameAr = menuNameAr,
                    RoutePath = def.RoutePath,
                    DisplayOrder = pg is not null && pg.DisplayOrder > 0 ? pg.DisplayOrder : def.Order,
                    IsVisible = isVisible,
                    HomepageSectionKey = def.HomepageSectionKey,
                    HomepageSectionName = def.HomepageSectionName,
                    IsHomepageSectionActive = homepageActive
                });
            }

            var ordered = items
                .OrderBy(x => x.DisplayOrder)
                .ThenBy(x => x.MenuKey)
                .ToList();

            return new NavbarAdminDashboardDto
            {
                Menus = ordered,
                VisibleCount = ordered.Count(x => x.IsVisible),
                HiddenCount = ordered.Count(x => !x.IsVisible)
            };
        }

        public async Task<Dictionary<string, bool>> GetVisibilityMapAsync(CancellationToken cancellationToken = default)
        {
            var navRows = await _navbarRepository.GetAllAsync(cancellationToken);
            var lookup = navRows.ToDictionary(x => x.MenuKey, x => x.IsActive, StringComparer.OrdinalIgnoreCase);

            var result = new Dictionary<string, bool>(StringComparer.OrdinalIgnoreCase);
            foreach (var def in NavbarSections.All)
            {
                result[def.Key] = !lookup.TryGetValue(def.Key, out var active) || active;
            }

            return result;
        }

        public async Task<NavbarToggleResultDto> SetMenuVisibilityAsync(string menuKey, bool isVisible, CancellationToken cancellationToken = default)
        {
            if (!NavbarSections.TryGetMetadata(menuKey, out var meta))
            {
                return new NavbarToggleResultDto { Found = false, MenuKey = menuKey };
            }

            await _navbarRepository.SetMenuActiveAsync(meta.Key, meta.DefaultName, meta.Order, isVisible, cancellationToken);

            bool? syncedHomepageActive = null;
            if (!string.IsNullOrWhiteSpace(meta.HomepageSectionKey))
            {
                await _homepageService.ToggleSectionAsync(meta.HomepageSectionKey, isVisible, cancellationToken);
                syncedHomepageActive = isVisible;
            }

            return new NavbarToggleResultDto
            {
                Found = true,
                MenuKey = meta.Key,
                IsVisible = isVisible,
                HomepageSectionKey = meta.HomepageSectionKey,
                HomepageSectionActive = syncedHomepageActive
            };
        }
    }
}
