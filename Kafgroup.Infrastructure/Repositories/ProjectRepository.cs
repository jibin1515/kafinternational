using Kafgroup.Application.Interfaces;
using Kafgroup.Domain.Entities;
using Kafgroup.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Kafgroup.Infrastructure.Repositories
{
    public class ProjectRepository : EfCmsRepository, IProjectRepository
    {
        public ProjectRepository(KafgroupDbContext context) : base(context)
        {
        }

        public Task<List<Project>> GetProjectsWithDetailsAsync(bool activeOnly = false, CancellationToken cancellationToken = default)
        {
            var query = Context.Projects
                .AsNoTracking()
                .Include(p => p.GalleryImages)
                .AsQueryable();

            if (activeOnly)
            {
                query = query.Where(p => p.IsActive);
            }

            return query
                .OrderBy(p => p.DisplayOrder)
                .ThenBy(p => p.Id)
                .ToListAsync(cancellationToken);
        }

        public Task<Project?> GetProjectByIdAsync(int id, bool includeGallery = false, CancellationToken cancellationToken = default)
        {
            var query = Context.Projects.AsNoTracking().AsQueryable();
            if (includeGallery)
            {
                query = query.Include(p => p.GalleryImages.OrderBy(g => g.DisplayOrder).ThenBy(g => g.Id));
            }

            return query.FirstOrDefaultAsync(p => p.Id == id, cancellationToken);
        }

        public Task<Project?> GetProjectBySlugAsync(string pageUrl, bool activeOnly = true, bool includeGallery = true, CancellationToken cancellationToken = default)
        {
            var normalized = (pageUrl ?? string.Empty).Trim().Trim('/').ToLowerInvariant();
            var query = Context.Projects.AsNoTracking().Where(p => p.PageUrl == normalized);

            if (activeOnly)
            {
                query = query.Where(p => p.IsActive);
            }

            if (includeGallery)
            {
                query = query.Include(p => p.GalleryImages.OrderBy(g => g.DisplayOrder).ThenBy(g => g.Id));
            }

            return query.FirstOrDefaultAsync(cancellationToken);
        }

        public Task<bool> IsProjectPageUrlTakenAsync(string pageUrl, int? excludeProjectId = null, CancellationToken cancellationToken = default)
        {
            var normalized = (pageUrl ?? string.Empty).Trim().Trim('/').ToLowerInvariant();
            return Context.Projects.AnyAsync(
                p => p.PageUrl == normalized && (!excludeProjectId.HasValue || p.Id != excludeProjectId.Value),
                cancellationToken);
        }

        public Task<Project?> GetFirstActiveProjectAsync(CancellationToken cancellationToken = default) =>
            Context.Projects
                .AsNoTracking()
                .Where(p => p.IsActive)
                .OrderBy(p => p.DisplayOrder)
                .ThenBy(p => p.Id)
                .FirstOrDefaultAsync(cancellationToken);

        public Task<List<ProjectGalleryImage>> GetGalleryImagesByProjectIdAsync(int projectId, bool activeOnly = false, CancellationToken cancellationToken = default)
        {
            var query = Context.ProjectGalleryImages
                .AsNoTracking()
                .Where(g => g.ProjectId == projectId);

            if (activeOnly)
            {
                query = query.Where(g => g.IsActive);
            }

            return query
                .OrderBy(g => g.DisplayOrder)
                .ThenBy(g => g.Id)
                .ToListAsync(cancellationToken);
        }

        public async Task<ProjectGalleryImage> SaveGalleryImageAsync(ProjectGalleryImage image, CancellationToken cancellationToken = default)
        {
            if (image.Id == 0)
            {
                if (image.DisplayOrder <= 0)
                {
                    var maxOrder = await Context.ProjectGalleryImages
                        .Where(g => g.ProjectId == image.ProjectId)
                        .MaxAsync(g => (int?)g.DisplayOrder, cancellationToken) ?? 0;
                    image.DisplayOrder = maxOrder + 1;
                }

                Context.ProjectGalleryImages.Add(image);
                await Context.SaveChangesAsync(cancellationToken);
                return image;
            }

            var existing = await Context.ProjectGalleryImages.FirstOrDefaultAsync(g => g.Id == image.Id, cancellationToken);
            if (existing is null)
            {
                if (image.DisplayOrder <= 0)
                {
                    var maxOrder = await Context.ProjectGalleryImages
                        .Where(g => g.ProjectId == image.ProjectId)
                        .MaxAsync(g => (int?)g.DisplayOrder, cancellationToken) ?? 0;
                    image.DisplayOrder = maxOrder + 1;
                }

                image.Id = 0;
                Context.ProjectGalleryImages.Add(image);
                await Context.SaveChangesAsync(cancellationToken);
                return image;
            }

            image.ProjectId = existing.ProjectId;
            image.CreatedDate = existing.CreatedDate;
            image.UpdatedDate = DateTime.UtcNow;
            if (image.DisplayOrder <= 0)
            {
                image.DisplayOrder = existing.DisplayOrder;
            }

            Context.Entry(existing).CurrentValues.SetValues(image);
            await Context.SaveChangesAsync(cancellationToken);
            return existing;
        }

        public async Task<ProjectGalleryImage?> DeleteGalleryImageWithOrderShiftAsync(int imageId, CancellationToken cancellationToken = default)
        {
            var entity = await Context.ProjectGalleryImages.FirstOrDefaultAsync(g => g.Id == imageId, cancellationToken);
            if (entity is null)
            {
                return null;
            }

            var deletedOrder = entity.DisplayOrder;
            var projectId = entity.ProjectId;
            Context.ProjectGalleryImages.Remove(entity);

            var subsequent = await Context.ProjectGalleryImages
                .Where(x => x.ProjectId == projectId && x.Id != imageId && x.DisplayOrder > deletedOrder)
                .ToListAsync(cancellationToken);

            foreach (var item in subsequent)
            {
                item.DisplayOrder--;
            }

            await Context.SaveChangesAsync(cancellationToken);
            return entity;
        }

        public async Task UpdateGalleryDisplayOrdersAsync(int projectId, List<int> orderedIds, CancellationToken cancellationToken = default)
        {
            if (orderedIds.Count == 0)
            {
                return;
            }

            var items = await Context.ProjectGalleryImages
                .Where(x => x.ProjectId == projectId && orderedIds.Contains(x.Id))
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
