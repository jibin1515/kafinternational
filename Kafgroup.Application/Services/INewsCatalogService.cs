using Kafgroup.Application.DTOs;
using Kafgroup.Domain.Entities;

namespace Kafgroup.Application.Services
{
    public interface INewsCatalogService
    {
        Task<NewsAdminIndexDto> GetAdminIndexAsync(CancellationToken cancellationToken = default);
        Task<NewsPublicIndexDto> GetPublicListAsync(bool isArabic, CancellationToken cancellationToken = default);
        Task<NewsPublicDetailsDto?> GetPublicDetailsBySlugAsync(string pageUrl, bool isArabic, CancellationToken cancellationToken = default);
        Task<NewsArticle?> GetPublicArticleByIdAsync(int id, CancellationToken cancellationToken = default);
        Task<NewsArticle?> GetFirstActiveArticleAsync(CancellationToken cancellationToken = default);

        Task<NewsArticle?> GetArticleByIdAsync(int id, bool includeGallery = false, CancellationToken cancellationToken = default);
        Task<bool> IsPageUrlTakenAsync(string pageUrl, int? excludeArticleId = null, CancellationToken cancellationToken = default);
        Task<NewsArticle> SaveArticleAsync(NewsArticle article, CancellationToken cancellationToken = default);
        Task<NewsArticle?> DeleteArticleAsync(int id, CancellationToken cancellationToken = default);
        Task UpdateArticleOrdersAsync(List<int> orderedIds, CancellationToken cancellationToken = default);

        Task<List<NewsGalleryImage>> GetGalleryImagesAsync(int articleId, CancellationToken cancellationToken = default);
        Task<NewsGalleryImage?> GetGalleryImageByIdAsync(int id, CancellationToken cancellationToken = default);
        Task<NewsGalleryImage> SaveGalleryImageAsync(NewsGalleryImage image, CancellationToken cancellationToken = default);
        Task<NewsGalleryImage?> DeleteGalleryImageAsync(int id, CancellationToken cancellationToken = default);
        Task UpdateGalleryImageOrdersAsync(int articleId, List<int> orderedIds, CancellationToken cancellationToken = default);
    }
}
