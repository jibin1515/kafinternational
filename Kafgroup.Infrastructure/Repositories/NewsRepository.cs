using Kafgroup.Application.Interfaces;
using Kafgroup.Domain.Entities;
using Kafgroup.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Kafgroup.Infrastructure.Repositories
{
    public class NewsRepository : EfCmsRepository, INewsRepository
    {
        public NewsRepository(KafgroupDbContext context) : base(context)
        {
        }

        public Task<List<NewsArticle>> GetArticlesWithGalleryAsync(bool activeOnly = false, CancellationToken cancellationToken = default)
        {
            var query = Context.NewsArticles
                .AsNoTracking()
                .Include(n => n.GalleryImages)
                .AsQueryable();

            if (activeOnly)
            {
                query = query.Where(n => n.IsActive);
            }

            return query
                .OrderBy(n => n.DisplayOrder)
                .ThenByDescending(n => n.PublishedDate)
                .ThenBy(n => n.Id)
                .ToListAsync(cancellationToken);
        }

        public Task<NewsArticle?> GetArticleByIdAsync(int id, bool includeGallery = false, CancellationToken cancellationToken = default)
        {
            var query = Context.NewsArticles.AsNoTracking().AsQueryable();
            if (includeGallery)
            {
                query = query.Include(n => n.GalleryImages.OrderBy(g => g.DisplayOrder).ThenBy(g => g.Id));
            }

            return query.FirstOrDefaultAsync(n => n.Id == id, cancellationToken);
        }

        public Task<NewsArticle?> GetArticleBySlugAsync(string pageUrl, bool activeOnly = true, bool includeGallery = true, CancellationToken cancellationToken = default)
        {
            var normalized = (pageUrl ?? string.Empty).Trim().Trim('/').ToLowerInvariant();
            var query = Context.NewsArticles.AsNoTracking().Where(n => n.PageUrl == normalized);

            if (activeOnly)
            {
                query = query.Where(n => n.IsActive);
            }

            if (includeGallery)
            {
                query = query.Include(n => n.GalleryImages.OrderBy(g => g.DisplayOrder).ThenBy(g => g.Id));
            }

            return query.FirstOrDefaultAsync(cancellationToken);
        }

        public Task<bool> IsPageUrlTakenAsync(string pageUrl, int? excludeArticleId = null, CancellationToken cancellationToken = default)
        {
            var normalized = (pageUrl ?? string.Empty).Trim().Trim('/').ToLowerInvariant();
            return Context.NewsArticles.AnyAsync(
                n => n.PageUrl == normalized && (!excludeArticleId.HasValue || n.Id != excludeArticleId.Value),
                cancellationToken);
        }

        public Task<NewsArticle?> GetFirstActiveArticleAsync(CancellationToken cancellationToken = default) =>
            Context.NewsArticles
                .AsNoTracking()
                .Where(n => n.IsActive)
                .OrderBy(n => n.DisplayOrder)
                .ThenByDescending(n => n.PublishedDate)
                .ThenBy(n => n.Id)
                .FirstOrDefaultAsync(cancellationToken);

        public Task<List<NewsGalleryImage>> GetGalleryImagesByArticleIdAsync(int articleId, bool activeOnly = false, CancellationToken cancellationToken = default)
        {
            var query = Context.NewsGalleryImages
                .AsNoTracking()
                .Where(g => g.NewsArticleId == articleId);

            if (activeOnly)
            {
                query = query.Where(g => g.IsActive);
            }

            return query
                .OrderBy(g => g.DisplayOrder)
                .ThenBy(g => g.Id)
                .ToListAsync(cancellationToken);
        }

        public async Task<NewsGalleryImage> SaveGalleryImageAsync(NewsGalleryImage image, CancellationToken cancellationToken = default)
        {
            if (image.Id == 0)
            {
                if (image.DisplayOrder <= 0)
                {
                    var maxOrder = await Context.NewsGalleryImages
                        .Where(g => g.NewsArticleId == image.NewsArticleId)
                        .MaxAsync(g => (int?)g.DisplayOrder, cancellationToken) ?? 0;
                    image.DisplayOrder = maxOrder + 1;
                }

                Context.NewsGalleryImages.Add(image);
                await Context.SaveChangesAsync(cancellationToken);
                return image;
            }

            var existing = await Context.NewsGalleryImages.FirstOrDefaultAsync(g => g.Id == image.Id, cancellationToken);
            if (existing is null)
            {
                if (image.DisplayOrder <= 0)
                {
                    var maxOrder = await Context.NewsGalleryImages
                        .Where(g => g.NewsArticleId == image.NewsArticleId)
                        .MaxAsync(g => (int?)g.DisplayOrder, cancellationToken) ?? 0;
                    image.DisplayOrder = maxOrder + 1;
                }

                image.Id = 0;
                Context.NewsGalleryImages.Add(image);
                await Context.SaveChangesAsync(cancellationToken);
                return image;
            }

            image.NewsArticleId = existing.NewsArticleId;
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

        public async Task<NewsGalleryImage?> DeleteGalleryImageWithOrderShiftAsync(int imageId, CancellationToken cancellationToken = default)
        {
            var entity = await Context.NewsGalleryImages.FirstOrDefaultAsync(g => g.Id == imageId, cancellationToken);
            if (entity is null)
            {
                return null;
            }

            var deletedOrder = entity.DisplayOrder;
            var articleId = entity.NewsArticleId;
            Context.NewsGalleryImages.Remove(entity);

            var subsequent = await Context.NewsGalleryImages
                .Where(x => x.NewsArticleId == articleId && x.Id != imageId && x.DisplayOrder > deletedOrder)
                .ToListAsync(cancellationToken);

            foreach (var item in subsequent)
            {
                item.DisplayOrder--;
            }

            await Context.SaveChangesAsync(cancellationToken);
            return entity;
        }

        public async Task UpdateGalleryDisplayOrdersAsync(int articleId, List<int> orderedIds, CancellationToken cancellationToken = default)
        {
            if (orderedIds.Count == 0)
            {
                return;
            }

            var items = await Context.NewsGalleryImages
                .Where(g => g.NewsArticleId == articleId && orderedIds.Contains(g.Id))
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
