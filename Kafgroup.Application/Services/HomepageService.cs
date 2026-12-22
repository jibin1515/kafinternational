using Kafgroup.Application.Common;
using Kafgroup.Application.DTOs;
using Kafgroup.Application.Interfaces;
using Kafgroup.Domain.Entities;
using Kafgroup.Domain.Entities.Common;

namespace Kafgroup.Application.Services
{
    public class HomepageService : IHomepageService
    {
        private readonly IHomepageRepository _repository;

        public HomepageService(IHomepageRepository repository)
        {
            _repository = repository;
        }

        public async Task<HomeAdminDashboardDto> GetAdminDashboardAsync(CancellationToken cancellationToken = default)
        {
            var settings = await _repository.GetSectionSettingsAsync(cancellationToken);
            var intro = await _repository.GetSingleAsync<HomeIntro>(cancellationToken);
            var about = await _repository.GetSingleAsync<HomeAbout>(cancellationToken);
            var serviceSection = await _repository.GetSingleAsync<HomeService>(cancellationToken);
            var projectSection = await _repository.GetSingleAsync<HomeProject>(cancellationToken);
            var cta = await _repository.GetSingleAsync<HomeCallToAction>(cancellationToken);
            var newsSection = await _repository.GetSingleAsync<HomeNews>(cancellationToken);
            var clientSection = await _repository.GetSingleAsync<HomeClients>(cancellationToken);

            var activeStates = BuildSectionStateMap(settings, new Dictionary<string, bool?>
            {
                [HomepageSections.Intro] = intro?.IsActive,
                [HomepageSections.About] = about?.IsActive,
                [HomepageSections.Services] = serviceSection?.IsActive,
                [HomepageSections.Projects] = projectSection?.IsActive,
                [HomepageSections.CallToAction] = cta?.IsActive,
                [HomepageSections.News] = newsSection?.IsActive,
                [HomepageSections.Clients] = clientSection?.IsActive
            });

            return new HomeAdminDashboardDto
            {
                SectionActiveStates = activeStates,
                Banners = await _repository.GetOrderedListAsync<HomeBanner>(false, cancellationToken),
                Intro = intro,
                IntroFeatures = await _repository.GetOrderedListAsync<HomeIntroFeature>(false, cancellationToken),
                About = about,
                ServiceSection = serviceSection,
                ProjectSection = projectSection,
                Counters = await _repository.GetOrderedListAsync<HomeCounter>(false, cancellationToken),
                CallToAction = cta,
                NewsSection = newsSection,
                ClientSection = clientSection,
                Certifications = await _repository.GetOrderedListAsync<HomeCertifications>(false, cancellationToken),
                ActiveServicesCount = (await _repository.GetHomeServicesListAsync(cancellationToken)).Count,
                ActiveProjectsCount = (await _repository.GetHomeProjectsListAsync(cancellationToken)).Count,
                ActiveNewsCount = (await _repository.GetHomeNewsListAsync(cancellationToken)).Count,
                ActiveClientsCount = (await _repository.GetHomeClientsListAsync(cancellationToken)).Count
            };
        }

        public async Task<HomePublicPageDto> GetPublicHomepageAsync(bool isArabic, CancellationToken cancellationToken = default)
        {
            var settings = await _repository.GetSectionSettingsAsync(cancellationToken);
            var intro = await _repository.GetSingleAsync<HomeIntro>(cancellationToken);
            var about = await _repository.GetSingleAsync<HomeAbout>(cancellationToken);
            var serviceSection = await _repository.GetSingleAsync<HomeService>(cancellationToken);
            var projectSection = await _repository.GetSingleAsync<HomeProject>(cancellationToken);
            var cta = await _repository.GetSingleAsync<HomeCallToAction>(cancellationToken);
            var newsSection = await _repository.GetSingleAsync<HomeNews>(cancellationToken);
            var clientSection = await _repository.GetSingleAsync<HomeClients>(cancellationToken);

            var visibility = BuildSectionStateMap(settings, new Dictionary<string, bool?>
            {
                [HomepageSections.Intro] = intro?.IsActive,
                [HomepageSections.About] = about?.IsActive,
                [HomepageSections.Services] = serviceSection?.IsActive,
                [HomepageSections.Projects] = projectSection?.IsActive,
                [HomepageSections.CallToAction] = cta?.IsActive,
                [HomepageSections.News] = newsSection?.IsActive,
                [HomepageSections.Clients] = clientSection?.IsActive
            });

            var banners = visibility[HomepageSections.Banner]
                ? await _repository.GetOrderedListAsync<HomeBanner>(true, cancellationToken)
                : [];

            var introFeatures = visibility[HomepageSections.IntroFeatures]
                ? await _repository.GetOrderedListAsync<HomeIntroFeature>(true, cancellationToken)
                : [];

            var counters = visibility[HomepageSections.Counters]
                ? await _repository.GetOrderedListAsync<HomeCounter>(true, cancellationToken)
                : [];

            var certifications = visibility[HomepageSections.Certifications]
                ? await _repository.GetOrderedListAsync<HomeCertifications>(true, cancellationToken)
                : [];

            var services = visibility[HomepageSections.Services]
                ? await _repository.GetHomeServicesListAsync(cancellationToken)
                : [];

            var projects = visibility[HomepageSections.Projects]
                ? await _repository.GetHomeProjectsListAsync(cancellationToken)
                : [];

            var newsArticles = visibility[HomepageSections.News]
                ? await _repository.GetHomeNewsListAsync(cancellationToken)
                : [];

            var clients = visibility[HomepageSections.Clients]
                ? await _repository.GetHomeClientsListAsync(cancellationToken)
                : [];

            return new HomePublicPageDto
            {
                IsArabic = isArabic,
                SectionVisibility = visibility,
                Banners = banners,
                Intro = visibility[HomepageSections.Intro] ? intro : null,
                IntroFeatures = introFeatures,
                About = visibility[HomepageSections.About] ? about : null,
                ServiceSection = visibility[HomepageSections.Services] ? serviceSection : null,
                Services = services,
                ProjectSection = visibility[HomepageSections.Projects] ? projectSection : null,
                Projects = projects,
                Counters = counters,
                CallToAction = visibility[HomepageSections.CallToAction] ? cta : null,
                NewsSection = visibility[HomepageSections.News] ? newsSection : null,
                NewsArticles = newsArticles,
                ClientSection = visibility[HomepageSections.Clients] ? clientSection : null,
                Clients = clients,
                Certifications = certifications
            };
        }

        public async Task ToggleSectionAsync(string sectionKey, bool isActive, CancellationToken cancellationToken = default)
        {
            if (!HomepageSections.TryGetMetadata(sectionKey, out var meta))
            {
                throw new ArgumentException($"Unknown homepage section key: {sectionKey}", nameof(sectionKey));
            }

            await _repository.SetSectionActiveAsync(meta.Key, meta.Name, meta.Order, isActive, cancellationToken);

            // Keep single-record section entities' IsActive synced with HomeSectionSettings.
            switch (meta.Key)
            {
                case HomepageSections.Intro:
                    await SyncSingleEntityActiveAsync<HomeIntro>(isActive, cancellationToken);
                    break;
                case HomepageSections.About:
                    await SyncSingleEntityActiveAsync<HomeAbout>(isActive, cancellationToken);
                    break;
                case HomepageSections.Services:
                    await SyncSingleEntityActiveAsync<HomeService>(isActive, cancellationToken);
                    break;
                case HomepageSections.Projects:
                    await SyncSingleEntityActiveAsync<HomeProject>(isActive, cancellationToken);
                    break;
                case HomepageSections.CallToAction:
                    await SyncSingleEntityActiveAsync<HomeCallToAction>(isActive, cancellationToken);
                    break;
                case HomepageSections.News:
                    await SyncSingleEntityActiveAsync<HomeNews>(isActive, cancellationToken);
                    break;
                case HomepageSections.Clients:
                    await SyncSingleEntityActiveAsync<HomeClients>(isActive, cancellationToken);
                    break;
            }
        }

        public Task SaveIntroAsync(HomeIntro entity, CancellationToken cancellationToken = default) =>
            SaveSingleWithSectionAsync(entity, HomepageSections.Intro, cancellationToken);

        public Task SaveAboutAsync(HomeAbout entity, CancellationToken cancellationToken = default) =>
            SaveSingleWithSectionAsync(entity, HomepageSections.About, cancellationToken);

        public Task SaveServiceSectionAsync(HomeService entity, CancellationToken cancellationToken = default) =>
            SaveSingleWithSectionAsync(entity, HomepageSections.Services, cancellationToken);

        public Task SaveProjectSectionAsync(HomeProject entity, CancellationToken cancellationToken = default) =>
            SaveSingleWithSectionAsync(entity, HomepageSections.Projects, cancellationToken);

        public Task SaveCallToActionAsync(HomeCallToAction entity, CancellationToken cancellationToken = default) =>
            SaveSingleWithSectionAsync(entity, HomepageSections.CallToAction, cancellationToken);

        public Task SaveNewsSectionAsync(HomeNews entity, CancellationToken cancellationToken = default) =>
            SaveSingleWithSectionAsync(entity, HomepageSections.News, cancellationToken);

        public Task SaveClientsSectionAsync(HomeClients entity, CancellationToken cancellationToken = default) =>
            SaveSingleWithSectionAsync(entity, HomepageSections.Clients, cancellationToken);

        public Task<T?> GetSingleSectionAsync<T>(CancellationToken cancellationToken = default) where T : BaseEntity =>
            _repository.GetSingleAsync<T>(cancellationToken);

        public Task<List<T>> GetOrderedItemsAsync<T>(CancellationToken cancellationToken = default) where T : BaseEntity, IOrderedEntity =>
            _repository.GetOrderedListAsync<T>(false, cancellationToken);

        public async Task<T?> GetOrderedItemByIdAsync<T>(int id, CancellationToken cancellationToken = default) where T : BaseEntity, IOrderedEntity =>
            await _repository.GetByIdAsync<T>(id, cancellationToken);

        public async Task<T> SaveOrderedItemAsync<T>(T entity, string sectionKey, CancellationToken cancellationToken = default) where T : BaseEntity, IOrderedEntity
        {
            if (HomepageSections.TryGetMetadata(sectionKey, out var meta))
            {
                await _repository.EnsureSectionSettingExistsAsync(meta.Key, meta.Name, meta.Order, cancellationToken);
            }

            return await _repository.SaveOrderedAsync(entity, cancellationToken);
        }

        public Task<T?> DeleteOrderedItemAsync<T>(int id, CancellationToken cancellationToken = default) where T : BaseEntity, IOrderedEntity =>
            _repository.DeleteWithOrderShiftAsync<T>(id, cancellationToken);

        public Task UpdateDisplayOrdersAsync<T>(List<int> orderedIds, CancellationToken cancellationToken = default) where T : BaseEntity, IOrderedEntity =>
            _repository.UpdateDisplayOrdersAsync<T>(orderedIds, cancellationToken);

        public Task ToggleOrderedItemActiveAsync<T>(int id, bool isActive, CancellationToken cancellationToken = default) where T : BaseEntity, IOrderedEntity =>
            _repository.ToggleActiveAsync<T>(id, isActive, cancellationToken);

        private async Task SaveSingleWithSectionAsync<T>(T entity, string sectionKey, CancellationToken cancellationToken) where T : BaseEntity
        {
            await _repository.UpsertSingleAsync(entity, cancellationToken);
            if (HomepageSections.TryGetMetadata(sectionKey, out var meta))
            {
                await _repository.SetSectionActiveAsync(meta.Key, meta.Name, meta.Order, entity.IsActive, cancellationToken);
            }
        }

        private async Task SyncSingleEntityActiveAsync<T>(bool isActive, CancellationToken cancellationToken) where T : BaseEntity
        {
            var existing = await _repository.GetSingleAsync<T>(cancellationToken);
            if (existing is not null)
            {
                await _repository.ToggleActiveAsync<T>(existing.Id, isActive, cancellationToken);
            }
        }

        private static Dictionary<string, bool> BuildSectionStateMap(
            List<HomeSectionSetting> settings,
            Dictionary<string, bool?> singleEntityStates)
        {
            var map = new Dictionary<string, bool>(StringComparer.OrdinalIgnoreCase);
            var settingsLookup = settings.ToDictionary(s => s.SectionKey, s => s.IsActive, StringComparer.OrdinalIgnoreCase);

            foreach (var section in HomepageSections.All)
            {
                if (settingsLookup.TryGetValue(section.Key, out var configuredActive))
                {
                    map[section.Key] = configuredActive;
                }
                else if (singleEntityStates.TryGetValue(section.Key, out var entityActive) && entityActive.HasValue)
                {
                    map[section.Key] = entityActive.Value;
                }
                else
                {
                    map[section.Key] = true;
                }
            }

            return map;
        }
    }
}
