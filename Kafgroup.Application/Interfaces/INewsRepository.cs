using Kafgroup.Domain.Entities;

namespace Kafgroup.Application.Interfaces
{
    public interface INewsRepository : ICmsRepository
    {
        Task<List<NewsArticle>> GetArticlesWithGalleryAsync(bool activeOnly = false, CancellationToken cancellationToken = default);
        Task<NewsArticle?> GetArticleByIdAsync(int id, bool includeGallery = false, CancellationToken cancellationToken = default);
        Task<NewsArticle?> GetArticleBySlugAsync(string pageUrl, bool activeOnly = true, bool includeGallery = true, CancellationToken cancellationToken = default);
        Task<bool> IsPageUrlTakenAsync(string pageUrl, int? excludeArticleId = null, CancellationToken cancellationToken = default);
        Task<NewsArticle?> GetFirstActiveArticleAsync(CancellationToken cancellationToken = default);

        Task<List<NewsGalleryImage>> GetGalleryImagesByArticleIdAsync(int articleId, bool activeOnly = false, CancellationToken cancellationToken = default);
        Task<NewsGalleryImage> SaveGalleryImageAsync(NewsGalleryImage image, CancellationToken cancellationToken = default);
        Task<NewsGalleryImage?> DeleteGalleryImageWithOrderShiftAsync(int imageId, CancellationToken cancellationToken = default);
        Task UpdateGalleryDisplayOrdersAsync(int articleId, List<int> orderedIds, CancellationToken cancellationToken = default);
    }
}
