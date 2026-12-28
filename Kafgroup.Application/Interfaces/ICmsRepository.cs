using Kafgroup.Domain.Entities;
using Kafgroup.Domain.Entities.Common;

namespace Kafgroup.Application.Interfaces
{
    public interface ICmsRepository
    {
        Task<T?> GetSingleAsync<T>(CancellationToken cancellationToken = default) where T : BaseEntity;
        Task<T> UpsertSingleAsync<T>(T entity, CancellationToken cancellationToken = default) where T : BaseEntity;

        Task<List<T>> GetListAsync<T>(bool activeOnly = false, CancellationToken cancellationToken = default) where T : BaseEntity;
        Task<List<T>> GetOrderedListAsync<T>(bool activeOnly = false, CancellationToken cancellationToken = default) where T : BaseEntity, IOrderedEntity;
        Task<T?> GetByIdAsync<T>(int id, CancellationToken cancellationToken = default) where T : BaseEntity;

        Task<T> SaveEntityAsync<T>(T entity, CancellationToken cancellationToken = default) where T : BaseEntity;
        Task<T?> DeleteEntityAsync<T>(int id, CancellationToken cancellationToken = default) where T : BaseEntity;

        Task<T> SaveOrderedAsync<T>(T entity, CancellationToken cancellationToken = default) where T : BaseEntity, IOrderedEntity;
        Task<T?> DeleteWithOrderShiftAsync<T>(int id, CancellationToken cancellationToken = default) where T : BaseEntity, IOrderedEntity;
        Task<List<T>> DeleteManyWithOrderShiftAsync<T>(IEnumerable<int> ids, CancellationToken cancellationToken = default) where T : BaseEntity, IOrderedEntity;
        Task UpdateDisplayOrdersAsync<T>(List<int> orderedIds, CancellationToken cancellationToken = default) where T : BaseEntity, IOrderedEntity;
        Task ToggleActiveAsync<T>(int id, bool isActive, CancellationToken cancellationToken = default) where T : BaseEntity;

        Task<PageSetting?> GetPageBySlugAsync(string pageSlug, bool activeOnly = false, CancellationToken cancellationToken = default);
    }
}
