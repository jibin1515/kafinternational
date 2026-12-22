using Kafgroup.Application.Interfaces;
using Kafgroup.Domain.Entities;
using Kafgroup.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Kafgroup.Infrastructure.Repositories
{
    public class ServiceRepository : EfCmsRepository, IServiceRepository
    {
        public ServiceRepository(KafgroupDbContext context) : base(context)
        {
        }

        public Task<List<Service>> GetServicesWithFeaturesAsync(bool activeOnly = false, CancellationToken cancellationToken = default)
        {
            var query = Context.Services
                .AsNoTracking()
                .Include(s => s.Features)
                .AsQueryable();

            if (activeOnly)
            {
                query = query.Where(s => s.IsActive);
            }

            return query
                .OrderBy(s => s.DisplayOrder)
                .ThenBy(s => s.Id)
                .ToListAsync(cancellationToken);
        }

        public Task<Service?> GetServiceByIdAsync(int id, bool includeFeatures = false, CancellationToken cancellationToken = default)
        {
            var query = Context.Services.AsNoTracking().AsQueryable();
            if (includeFeatures)
            {
                query = query.Include(s => s.Features.OrderBy(f => f.DisplayOrder).ThenBy(f => f.Id));
            }

            return query.FirstOrDefaultAsync(s => s.Id == id, cancellationToken);
        }

        public Task<Service?> GetServiceBySlugAsync(string pageUrl, bool activeOnly = true, bool includeFeatures = true, CancellationToken cancellationToken = default)
        {
            var normalized = (pageUrl ?? string.Empty).Trim().Trim('/').ToLowerInvariant();
            var query = Context.Services.AsNoTracking().Where(s => s.PageUrl == normalized);

            if (activeOnly)
            {
                query = query.Where(s => s.IsActive);
            }

            if (includeFeatures)
            {
                query = query.Include(s => s.Features.OrderBy(f => f.DisplayOrder).ThenBy(f => f.Id));
            }

            return query.FirstOrDefaultAsync(cancellationToken);
        }

        public Task<bool> IsPageUrlTakenAsync(string pageUrl, int? excludeServiceId = null, CancellationToken cancellationToken = default)
        {
            var normalized = (pageUrl ?? string.Empty).Trim().Trim('/').ToLowerInvariant();
            return Context.Services.AnyAsync(
                s => s.PageUrl == normalized && (!excludeServiceId.HasValue || s.Id != excludeServiceId.Value),
                cancellationToken);
        }

        public Task<Service?> GetFirstActiveServiceAsync(CancellationToken cancellationToken = default) =>
            Context.Services
                .AsNoTracking()
                .Where(s => s.IsActive)
                .OrderBy(s => s.DisplayOrder)
                .ThenBy(s => s.Id)
                .FirstOrDefaultAsync(cancellationToken);

        public Task<List<ServiceFeature>> GetFeaturesByServiceIdAsync(int serviceId, bool activeOnly = false, CancellationToken cancellationToken = default)
        {
            var query = Context.ServiceFeatures
                .AsNoTracking()
                .Where(f => f.ServiceId == serviceId);

            if (activeOnly)
            {
                query = query.Where(f => f.IsActive);
            }

            return query
                .OrderBy(f => f.DisplayOrder)
                .ThenBy(f => f.Id)
                .ToListAsync(cancellationToken);
        }

        public async Task<ServiceFeature> SaveFeatureAsync(ServiceFeature feature, CancellationToken cancellationToken = default)
        {
            if (feature.Id == 0)
            {
                if (feature.DisplayOrder <= 0)
                {
                    var maxOrder = await Context.ServiceFeatures
                        .Where(f => f.ServiceId == feature.ServiceId)
                        .MaxAsync(f => (int?)f.DisplayOrder, cancellationToken) ?? 0;
                    feature.DisplayOrder = maxOrder + 1;
                }

                Context.ServiceFeatures.Add(feature);
                await Context.SaveChangesAsync(cancellationToken);
                return feature;
            }

            var existing = await Context.ServiceFeatures.FirstOrDefaultAsync(f => f.Id == feature.Id, cancellationToken);
            if (existing is null)
            {
                if (feature.DisplayOrder <= 0)
                {
                    var maxOrder = await Context.ServiceFeatures
                        .Where(f => f.ServiceId == feature.ServiceId)
                        .MaxAsync(f => (int?)f.DisplayOrder, cancellationToken) ?? 0;
                    feature.DisplayOrder = maxOrder + 1;
                }

                feature.Id = 0;
                Context.ServiceFeatures.Add(feature);
                await Context.SaveChangesAsync(cancellationToken);
                return feature;
            }

            feature.ServiceId = existing.ServiceId;
            feature.CreatedDate = existing.CreatedDate;
            feature.UpdatedDate = DateTime.UtcNow;
            if (feature.DisplayOrder <= 0)
            {
                feature.DisplayOrder = existing.DisplayOrder;
            }

            Context.Entry(existing).CurrentValues.SetValues(feature);
            await Context.SaveChangesAsync(cancellationToken);
            return existing;
        }

        public async Task<ServiceFeature?> DeleteFeatureWithOrderShiftAsync(int featureId, CancellationToken cancellationToken = default)
        {
            var entity = await Context.ServiceFeatures.FirstOrDefaultAsync(f => f.Id == featureId, cancellationToken);
            if (entity is null)
            {
                return null;
            }

            var deletedOrder = entity.DisplayOrder;
            var serviceId = entity.ServiceId;
            Context.ServiceFeatures.Remove(entity);

            var subsequent = await Context.ServiceFeatures
                .Where(x => x.ServiceId == serviceId && x.Id != featureId && x.DisplayOrder > deletedOrder)
                .ToListAsync(cancellationToken);

            foreach (var item in subsequent)
            {
                item.DisplayOrder--;
            }

            await Context.SaveChangesAsync(cancellationToken);
            return entity;
        }

        public async Task UpdateFeatureDisplayOrdersAsync(int serviceId, List<int> orderedIds, CancellationToken cancellationToken = default)
        {
            if (orderedIds.Count == 0)
            {
                return;
            }

            var items = await Context.ServiceFeatures
                .Where(x => x.ServiceId == serviceId && orderedIds.Contains(x.Id))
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
    }
}
