using Kafgroup.Application.DTOs;
using Kafgroup.Domain.Entities;
using Kafgroup.Domain.Entities.Common;

namespace Kafgroup.Application.Services
{
    public interface IAboutService
    {
        Task<AboutAdminDashboardDto> GetAdminDashboardAsync(CancellationToken cancellationToken = default);
        Task<AboutPublicPageDto> GetPublicPageAsync(bool isArabic, CancellationToken cancellationToken = default);
        Task ToggleSectionAsync(string sectionKey, bool isActive, CancellationToken cancellationToken = default);

        Task<T?> GetSingleSectionAsync<T>(CancellationToken cancellationToken = default) where T : BaseEntity;
        Task SaveIntroAsync(AboutIntro entity, CancellationToken cancellationToken = default);
        Task SaveWhyChooseAsync(AboutWhyChoose entity, CancellationToken cancellationToken = default);
        Task SaveFoundationAsync(AboutFoundation entity, CancellationToken cancellationToken = default);

        Task<T?> GetOrderedItemByIdAsync<T>(int id, CancellationToken cancellationToken = default) where T : BaseEntity, IOrderedEntity;
        Task<T> SaveOrderedItemAsync<T>(T entity, CancellationToken cancellationToken = default) where T : BaseEntity, IOrderedEntity;
        Task<T?> DeleteOrderedItemAsync<T>(int id, CancellationToken cancellationToken = default) where T : BaseEntity, IOrderedEntity;
        Task UpdateDisplayOrdersAsync<T>(List<int> orderedIds, CancellationToken cancellationToken = default) where T : BaseEntity, IOrderedEntity;
    }
}
