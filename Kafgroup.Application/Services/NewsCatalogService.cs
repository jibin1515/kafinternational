using Kafgroup.Application.Common;
using Kafgroup.Application.DTOs;
using Kafgroup.Application.Interfaces;
using Kafgroup.Domain.Entities;

namespace Kafgroup.Application.Services
{
    public class NewsCatalogService : INewsCatalogService
    {
        private readonly INewsRepository _repository;

        public NewsCatalogService(INewsRepository repository)
        {
            _repository = repository;
        }

        public async Task<NewsAdminIndexDto> GetAdminIndexAsync(CancellationToken cancellationToken = default)
        {
            return new NewsAdminIndexDto
            {
                Articles = await _repository.GetArticlesWithGalleryAsync(activeOnly: false, cancellationToken),
                NewsPageSetting = await _repository.GetPageBySlugAsync("news", activeOnly: false, cancellationToken)
            };
        }

        public async Task<NewsPublicIndexDto> GetPublicListAsync(bool isArabic, CancellationToken cancellationToken = default)
        {
            return new NewsPublicIndexDto
            {
                IsArabic = isArabic,
                PageBanner = await _repository.GetPageBySlugAsync("news", activeOnly: true, cancellationToken),
                Articles = await _repository.GetArticlesWithGalleryAsync(activeOnly: true, cancellationToken)
            };
        }

        public async Task<NewsPublicDetailsDto?> GetPublicDetailsBySlugAsync(string pageUrl, bool isArabic, CancellationToken cancellationToken = default)
        {
            var normalized = SlugHelper.Normalize(pageUrl);
            if (string.IsNullOrEmpty(normalized))
            {
                return null;
            }

            var article = await _repository.GetArticleBySlugAsync(normalized, activeOnly: true, includeGallery: true, cancellationToken);
            if (article is null)
            {
                return null;
            }

            return new NewsPublicDetailsDto
            {
                IsArabic = isArabic,
                NewsPageBanner = await _repository.GetPageBySlugAsync("news", activeOnly: true, cancellationToken),
                Article = article,
                GalleryImages = article.GalleryImages
                    .Where(g => g.IsActive)
                    .OrderBy(g => g.DisplayOrder)
                    .ThenBy(g => g.Id)
                    .ToList()
            };
        }

        public async Task<NewsArticle?> GetPublicArticleByIdAsync(int id, CancellationToken cancellationToken = default)
        {
            var article = await _repository.GetArticleByIdAsync(id, includeGallery: false, cancellationToken);
            return article is not null && article.IsActive ? article : null;
        }

        public Task<NewsArticle?> GetFirstActiveArticleAsync(CancellationToken cancellationToken = default) =>
            _repository.GetFirstActiveArticleAsync(cancellationToken);

        public Task<NewsArticle?> GetArticleByIdAsync(int id, bool includeGallery = false, CancellationToken cancellationToken = default) =>
            _repository.GetArticleByIdAsync(id, includeGallery, cancellationToken);

        public Task<bool> IsPageUrlTakenAsync(string pageUrl, int? excludeArticleId = null, CancellationToken cancellationToken = default) =>
            _repository.IsPageUrlTakenAsync(SlugHelper.Normalize(pageUrl), excludeArticleId, cancellationToken);

        public Task<NewsArticle> SaveArticleAsync(NewsArticle article, CancellationToken cancellationToken = default)
        {
            article.PageUrl = SlugHelper.Normalize(article.PageUrl);
            return _repository.SaveOrderedAsync(article, cancellationToken);
        }

        public Task<NewsArticle?> DeleteArticleAsync(int id, CancellationToken cancellationToken = default) =>
            _repository.DeleteWithOrderShiftAsync<NewsArticle>(id, cancellationToken);

        public Task UpdateArticleOrdersAsync(List<int> orderedIds, CancellationToken cancellationToken = default) =>
            _repository.UpdateDisplayOrdersAsync<NewsArticle>(orderedIds, cancellationToken);

        public Task<List<NewsGalleryImage>> GetGalleryImagesAsync(int articleId, CancellationToken cancellationToken = default) =>
            _repository.GetGalleryImagesByArticleIdAsync(articleId, activeOnly: false, cancellationToken);

        public Task<NewsGalleryImage?> GetGalleryImageByIdAsync(int id, CancellationToken cancellationToken = default) =>
            _repository.GetByIdAsync<NewsGalleryImage>(id, cancellationToken);

        public Task<NewsGalleryImage> SaveGalleryImageAsync(NewsGalleryImage image, CancellationToken cancellationToken = default) =>
            _repository.SaveGalleryImageAsync(image, cancellationToken);

        public Task<NewsGalleryImage?> DeleteGalleryImageAsync(int id, CancellationToken cancellationToken = default) =>
            _repository.DeleteGalleryImageWithOrderShiftAsync(id, cancellationToken);

        public Task UpdateGalleryImageOrdersAsync(int articleId, List<int> orderedIds, CancellationToken cancellationToken = default) =>
            _repository.UpdateGalleryDisplayOrdersAsync(articleId, orderedIds, cancellationToken);
    }
}
