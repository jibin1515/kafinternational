using Kafgroup.Application.DTOs;
using Kafgroup.Domain.Entities;
using Kafgroup.Domain.Entities.Common;

namespace Kafgroup.Application.Services
{
    public interface IHomepageService
    {
        Task<HomeAdminDashboardDto> GetAdminDashboardAsync(CancellationToken cancellationToken = default);
        Task<HomePublicPageDto> GetPublicHomepageAsync(bool isArabic, CancellationToken cancellationToken = default);
        Task ToggleSectionAsync(string sectionKey, bool isActive, CancellationToken cancellationToken = default);

        Task SaveIntroAsync(HomeIntro entity, CancellationToken cancellationToken = default);
        Task SaveAboutAsync(HomeAbout entity, CancellationToken cancellationToken = default);
        Task SaveServiceSectionAsync(HomeService entity, CancellationToken cancellationToken = default);
        Task SaveProjectSectionAsync(HomeProject entity, CancellationToken cancellationToken = default);
        Task SaveCallToActionAsync(HomeCallToAction entity, CancellationToken cancellationToken = default);
        Task SaveNewsSectionAsync(HomeNews entity, CancellationToken cancellationToken = default);
        Task SaveClientsSectionAsync(HomeClients entity, CancellationToken cancellationToken = default);

        Task<T?> GetSingleSectionAsync<T>(CancellationToken cancellationToken = default) where T : BaseEntity;

        Task<List<T>> GetOrderedItemsAsync<T>(CancellationToken cancellationToken = default) where T : BaseEntity, IOrderedEntity;
        Task<T?> GetOrderedItemByIdAsync<T>(int id, CancellationToken cancellationToken = default) where T : BaseEntity, IOrderedEntity;
        Task<T> SaveOrderedItemAsync<T>(T entity, string sectionKey, CancellationToken cancellationToken = default) where T : BaseEntity, IOrderedEntity;
        Task<T?> DeleteOrderedItemAsync<T>(int id, CancellationToken cancellationToken = default) where T : BaseEntity, IOrderedEntity;
        Task UpdateDisplayOrdersAsync<T>(List<int> orderedIds, CancellationToken cancellationToken = default) where T : BaseEntity, IOrderedEntity;
        Task ToggleOrderedItemActiveAsync<T>(int id, bool isActive, CancellationToken cancellationToken = default) where T : BaseEntity, IOrderedEntity;
    }
}
