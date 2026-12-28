using Kafgroup.Application.Interfaces;
using Kafgroup.Domain.Entities;
using Kafgroup.Domain.Entities.Common;
using Kafgroup.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Kafgroup.Infrastructure.Repositories
{
    public class EfCmsRepository : ICmsRepository
    {
        protected readonly KafgroupDbContext Context;

        public EfCmsRepository(KafgroupDbContext context)
        {
            Context = context;
        }

        public Task<T?> GetSingleAsync<T>(CancellationToken cancellationToken = default) where T : BaseEntity =>
            Context.Set<T>()
                .AsNoTracking()
                .OrderBy(x => x.Id)
                .FirstOrDefaultAsync(cancellationToken);

        public async Task<T> UpsertSingleAsync<T>(T entity, CancellationToken cancellationToken = default) where T : BaseEntity
        {
            var set = Context.Set<T>();
            var existing = await set.OrderBy(x => x.Id).FirstOrDefaultAsync(cancellationToken);

            if (existing is null)
            {
                set.Add(entity);
                await Context.SaveChangesAsync(cancellationToken);
                return entity;
            }

            entity.Id = existing.Id;
            entity.CreatedDate = existing.CreatedDate;
            entity.UpdatedDate = DateTime.UtcNow;
            Context.Entry(existing).CurrentValues.SetValues(entity);
            await Context.SaveChangesAsync(cancellationToken);
            return existing;
        }

        public Task<List<T>> GetListAsync<T>(bool activeOnly = false, CancellationToken cancellationToken = default) where T : BaseEntity
        {
            var query = Context.Set<T>().AsNoTracking();
            if (activeOnly)
            {
                query = query.Where(x => x.IsActive);
            }

            return query.OrderBy(x => x.Id).ToListAsync(cancellationToken);
        }

        public Task<List<T>> GetOrderedListAsync<T>(bool activeOnly = false, CancellationToken cancellationToken = default) where T : BaseEntity, IOrderedEntity
        {
            var query = Context.Set<T>().AsNoTracking();
            if (activeOnly)
            {
                query = query.Where(x => x.IsActive);
            }

            return query
                .OrderBy(x => x.DisplayOrder)
                .ThenBy(x => x.Id)
                .ToListAsync(cancellationToken);
        }

        public Task<T?> GetByIdAsync<T>(int id, CancellationToken cancellationToken = default) where T : BaseEntity =>
            Context.Set<T>()
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);

        public async Task<T> SaveEntityAsync<T>(T entity, CancellationToken cancellationToken = default) where T : BaseEntity
        {
            var set = Context.Set<T>();
            if (entity.Id == 0)
            {
                set.Add(entity);
                await Context.SaveChangesAsync(cancellationToken);
                return entity;
            }

            var existing = await set.FirstOrDefaultAsync(x => x.Id == entity.Id, cancellationToken);
            if (existing is null)
            {
                entity.Id = 0;
                set.Add(entity);
                await Context.SaveChangesAsync(cancellationToken);
                return entity;
            }

            entity.CreatedDate = existing.CreatedDate;
            entity.UpdatedDate = DateTime.UtcNow;
            Context.Entry(existing).CurrentValues.SetValues(entity);
            await Context.SaveChangesAsync(cancellationToken);
            return existing;
        }

        public async Task<T?> DeleteEntityAsync<T>(int id, CancellationToken cancellationToken = default) where T : BaseEntity
        {
            var set = Context.Set<T>();
            var entity = await set.FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
            if (entity is null)
            {
                return null;
            }

            set.Remove(entity);
            await Context.SaveChangesAsync(cancellationToken);
            return entity;
        }

        public async Task<T> SaveOrderedAsync<T>(T entity, CancellationToken cancellationToken = default) where T : BaseEntity, IOrderedEntity
        {
            var set = Context.Set<T>();
            if (entity.Id == 0)
            {
                if (entity.DisplayOrder <= 0)
                {
                    var maxOrder = await set.MaxAsync(x => (int?)x.DisplayOrder, cancellationToken) ?? 0;
                    entity.DisplayOrder = maxOrder + 1;
                }

                set.Add(entity);
                await Context.SaveChangesAsync(cancellationToken);
                return entity;
            }

            var existing = await set.FirstOrDefaultAsync(x => x.Id == entity.Id, cancellationToken);
            if (existing is null)
            {
                if (entity.DisplayOrder <= 0)
                {
                    var maxOrder = await set.MaxAsync(x => (int?)x.DisplayOrder, cancellationToken) ?? 0;
                    entity.DisplayOrder = maxOrder + 1;
                }

                entity.Id = 0;
                set.Add(entity);
                await Context.SaveChangesAsync(cancellationToken);
                return entity;
            }

            entity.CreatedDate = existing.CreatedDate;
            entity.UpdatedDate = DateTime.UtcNow;
            if (entity.DisplayOrder <= 0)
            {
                entity.DisplayOrder = existing.DisplayOrder;
            }

            Context.Entry(existing).CurrentValues.SetValues(entity);
            await Context.SaveChangesAsync(cancellationToken);
            return existing;
        }

        public async Task<T?> DeleteWithOrderShiftAsync<T>(int id, CancellationToken cancellationToken = default) where T : BaseEntity, IOrderedEntity
        {
            var set = Context.Set<T>();
            var entity = await set.FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
            if (entity is null)
            {
                return null;
            }

            var deletedOrder = entity.DisplayOrder;
            set.Remove(entity);

            var subsequent = await set
                .Where(x => x.Id != id && x.DisplayOrder > deletedOrder)
                .ToListAsync(cancellationToken);

            foreach (var item in subsequent)
            {
                item.DisplayOrder--;
            }

            await Context.SaveChangesAsync(cancellationToken);
            return entity;
        }

        public async Task<List<T>> DeleteManyWithOrderShiftAsync<T>(IEnumerable<int> ids, CancellationToken cancellationToken = default) where T : BaseEntity, IOrderedEntity
        {
            var distinctIds = ids.Where(id => id > 0).Distinct().ToList();
            if (distinctIds.Count == 0)
            {
                return [];
            }

            var set = Context.Set<T>();
            var toDelete = await set
                .Where(x => distinctIds.Contains(x.Id))
                .ToListAsync(cancellationToken);

            if (toDelete.Count == 0)
            {
                return [];
            }

            set.RemoveRange(toDelete);

            var remaining = await set
                .Where(x => !distinctIds.Contains(x.Id))
                .OrderBy(x => x.DisplayOrder)
                .ThenBy(x => x.Id)
                .ToListAsync(cancellationToken);

            for (var index = 0; index < remaining.Count; index++)
            {
                remaining[index].DisplayOrder = index + 1;
            }

            await Context.SaveChangesAsync(cancellationToken);
            return toDelete;
        }

        public async Task UpdateDisplayOrdersAsync<T>(List<int> orderedIds, CancellationToken cancellationToken = default) where T : BaseEntity, IOrderedEntity
        {
            if (orderedIds.Count == 0)
            {
                return;
            }

            var set = Context.Set<T>();
            var items = await set
                .Where(x => orderedIds.Contains(x.Id))
                .ToListAsync(cancellationToken);

            var lookup = items.ToDictionary(x => x.Id);
            for (var index = 0; index < orderedIds.Count; index++)
            {
                if (lookup.TryGetValue(orderedIds[index], out var item))
                {
                    item.DisplayOrder = index + 1;
                }
            }

            await Context.SaveChangesAsync(cancellationToken);
        }

        public async Task ToggleActiveAsync<T>(int id, bool isActive, CancellationToken cancellationToken = default) where T : BaseEntity
        {
            var entity = await Context.Set<T>().FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
            if (entity is null)
            {
                return;
            }

            entity.IsActive = isActive;
            await Context.SaveChangesAsync(cancellationToken);
        }

        public Task<PageSetting?> GetPageBySlugAsync(string pageSlug, bool activeOnly = false, CancellationToken cancellationToken = default)
        {
            var normalized = (pageSlug ?? string.Empty).Trim().Trim('/').ToLowerInvariant();
            var query = Context.Pages.AsNoTracking().Where(p => p.PageSlug == normalized);
            if (activeOnly)
            {
                query = query.Where(p => p.IsActive);
            }

            return query.FirstOrDefaultAsync(cancellationToken);
        }
    }
}
