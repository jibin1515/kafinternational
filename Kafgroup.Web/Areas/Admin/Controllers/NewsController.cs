using Kafgroup.Application.Common;
using Kafgroup.Application.Interfaces;
using Kafgroup.Application.Services;
using Kafgroup.Domain.Entities;
using Kafgroup.Web.Areas.Admin.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Kafgroup.Web.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize]
    public class NewsController : AdminControllerBase
    {
        private readonly INewsCatalogService _newsCatalog;

        public NewsController(INewsCatalogService newsCatalog, IFileStorageService fileStorage)
            : base(fileStorage)
        {
            _newsCatalog = newsCatalog;
        }

        #region News Articles CRUD

        [HttpGet]
        public async Task<IActionResult> Index(CancellationToken cancellationToken)
        {
            var model = await _newsCatalog.GetAdminIndexAsync(cancellationToken);
            return View(model);
        }

        [HttpGet]
        public IActionResult Create() => View(new NewsFormModel
        {
            PublishedDate = DateTime.Today
        });

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(NewsFormModel model, CancellationToken cancellationToken)
        {
            await ValidateArticleSlugAsync(model, excludeArticleId: null, cancellationToken);
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var bannerImagePath = await ResolveImageFileAsync(model.BannerImageFile, null, model.RemoveBannerImage, "news/banners", cancellationToken);
            var cardImagePath = await ResolveImageFileAsync(model.CardImageFile, null, model.RemoveCardImage, "news/cards", cancellationToken);
            var detailImagePath = await ResolveImageFileAsync(model.DetailImageFile, null, model.RemoveDetailImage, "news/details", cancellationToken);

            var saved = await _newsCatalog.SaveArticleAsync(new NewsArticle
            {
                Title = model.Title.Trim(),
                TitleAr = model.TitleAr?.Trim(),
                PageUrl = model.PageUrl,
                Category = model.Category?.Trim(),
                CategoryAr = model.CategoryAr?.Trim(),
                Tags = null,
                TagsAr = null,
                PublishedDate = model.PublishedDate,
                Summary = null,
                SummaryAr = null,
                Content = model.Content,
                ContentAr = model.ContentAr,
                BannerImagePath = bannerImagePath,
                BannerImageAltText = model.BannerImageAltText?.Trim(),
                CardImagePath = cardImagePath,
                CardImageAltText = model.CardImageAltText?.Trim(),
                DetailImagePath = detailImagePath,
                DetailImageAltText = model.DetailImageAltText?.Trim(),
                ShowOnHome = model.ShowOnHome,
                IsActive = model.IsActive,
                MetaTitle = model.MetaTitle?.Trim(),
                MetaTitleAr = model.MetaTitleAr?.Trim(),
                MetaDescription = model.MetaDescription,
                MetaDescriptionAr = model.MetaDescriptionAr
            }, cancellationToken);

            TempData["SuccessMessage"] = $"News article \"{saved.Title}\" created successfully.";
            return RedirectToAction(nameof(Index), "News", new { area = "Admin" });
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id, CancellationToken cancellationToken)
        {
            var entity = await _newsCatalog.GetArticleByIdAsync(id, includeGallery: true, cancellationToken);
            if (entity is null)
            {
                return NotFound();
            }

            ViewBag.GalleryCount = entity.GalleryImages.Count;
            return View(new NewsFormModel
            {
                Id = entity.Id,
                Title = entity.Title,
                TitleAr = entity.TitleAr,
                PageUrl = entity.PageUrl,
                Category = entity.Category,
                CategoryAr = entity.CategoryAr,
                PublishedDate = entity.PublishedDate,
                Content = entity.Content,
                ContentAr = entity.ContentAr,
                BannerImagePath = entity.BannerImagePath,
                BannerImageAltText = entity.BannerImageAltText,
                CardImagePath = entity.CardImagePath,
                CardImageAltText = entity.CardImageAltText,
                DetailImagePath = entity.DetailImagePath,
                DetailImageAltText = entity.DetailImageAltText,
                ShowOnHome = entity.ShowOnHome,
                IsActive = entity.IsActive,
                DisplayOrder = entity.DisplayOrder,
                MetaTitle = entity.MetaTitle,
                MetaTitleAr = entity.MetaTitleAr,
                MetaDescription = entity.MetaDescription,
                MetaDescriptionAr = entity.MetaDescriptionAr
            });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(NewsFormModel model, CancellationToken cancellationToken)
        {
            var existing = await _newsCatalog.GetArticleByIdAsync(model.Id, includeGallery: true, cancellationToken);
            if (existing is null)
            {
                return NotFound();
            }

            await ValidateArticleSlugAsync(model, excludeArticleId: existing.Id, cancellationToken);
            if (!ModelState.IsValid)
            {
                model.BannerImagePath = existing.BannerImagePath;
                model.CardImagePath = existing.CardImagePath;
                model.DetailImagePath = existing.DetailImagePath;
                ViewBag.GalleryCount = existing.GalleryImages.Count;
                return View(model);
            }

            var bannerImagePath = await ResolveImageFileAsync(model.BannerImageFile, existing.BannerImagePath, model.RemoveBannerImage, "news/banners", cancellationToken);
            var cardImagePath = await ResolveImageFileAsync(model.CardImageFile, existing.CardImagePath, model.RemoveCardImage, "news/cards", cancellationToken);
            var detailImagePath = await ResolveImageFileAsync(model.DetailImageFile, existing.DetailImagePath, model.RemoveDetailImage, "news/details", cancellationToken);

            await _newsCatalog.SaveArticleAsync(new NewsArticle
            {
                Id = existing.Id,
                Title = model.Title.Trim(),
                TitleAr = model.TitleAr?.Trim(),
                PageUrl = model.PageUrl,
                Category = model.Category?.Trim(),
                CategoryAr = model.CategoryAr?.Trim(),
                Tags = existing.Tags,
                TagsAr = existing.TagsAr,
                PublishedDate = model.PublishedDate,
                Summary = existing.Summary,
                SummaryAr = existing.SummaryAr,
                Content = model.Content,
                ContentAr = model.ContentAr,
                BannerImagePath = bannerImagePath,
                BannerImageAltText = model.BannerImageAltText?.Trim(),
                CardImagePath = cardImagePath,
                CardImageAltText = model.CardImageAltText?.Trim(),
                DetailImagePath = detailImagePath,
                DetailImageAltText = model.DetailImageAltText?.Trim(),
                ShowOnHome = model.ShowOnHome,
                IsActive = model.IsActive,
                DisplayOrder = existing.DisplayOrder,
                MetaTitle = model.MetaTitle?.Trim(),
                MetaTitleAr = model.MetaTitleAr?.Trim(),
                MetaDescription = model.MetaDescription,
                MetaDescriptionAr = model.MetaDescriptionAr
            }, cancellationToken);

            TempData["SuccessMessage"] = "News article updated successfully.";
            return RedirectToAction(nameof(Index), "News", new { area = "Admin" });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
        {
            var existing = await _newsCatalog.GetArticleByIdAsync(id, includeGallery: true, cancellationToken);
            if (existing is null)
            {
                return RedirectToAction(nameof(Index), "News", new { area = "Admin" });
            }

            foreach (var gallery in existing.GalleryImages)
            {
                FileStorage.DeleteFile(gallery.ImagePath);
            }

            var deleted = await _newsCatalog.DeleteArticleAsync(id, cancellationToken);
            if (deleted is not null)
            {
                FileStorage.DeleteFile(deleted.BannerImagePath);
                FileStorage.DeleteFile(deleted.CardImagePath);
                FileStorage.DeleteFile(deleted.DetailImagePath);
            }

            TempData["SuccessMessage"] = "News article deleted successfully.";
            return RedirectToAction(nameof(Index), "News", new { area = "Admin" });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateNewsOrders([FromBody] List<int> orderedIds, CancellationToken cancellationToken)
        {
            if (orderedIds is null || orderedIds.Count == 0)
            {
                return BadRequest();
            }

            await _newsCatalog.UpdateArticleOrdersAsync(orderedIds, cancellationToken);
            return Ok(new { success = true });
        }

        #endregion

        #region News Gallery Images CRUD

        [HttpGet]
        public async Task<IActionResult> Gallery(int id, CancellationToken cancellationToken)
        {
            var article = await _newsCatalog.GetArticleByIdAsync(id, includeGallery: false, cancellationToken);
            if (article is null)
            {
                return NotFound();
            }

            var images = await _newsCatalog.GetGalleryImagesAsync(id, cancellationToken);
            return View(new NewsGalleryPageViewModel
            {
                Article = article,
                GalleryImages = images
            });
        }

        [HttpGet]
        public async Task<IActionResult> CreateGalleryImage(int articleId, CancellationToken cancellationToken)
        {
            var article = await _newsCatalog.GetArticleByIdAsync(articleId, includeGallery: false, cancellationToken);
            if (article is null)
            {
                return NotFound();
            }

            return View(new NewsGalleryImageFormModel
            {
                NewsArticleId = article.Id,
                ArticleTitle = article.Title
            });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateGalleryImage(NewsGalleryImageFormModel model, CancellationToken cancellationToken)
        {
            var article = await _newsCatalog.GetArticleByIdAsync(model.NewsArticleId, includeGallery: false, cancellationToken);
            if (article is null)
            {
                return NotFound();
            }

            var imagePath = await ResolveImageFileAsync(model.ImageFile, null, model.RemoveImage, "news/gallery", cancellationToken);
            if (string.IsNullOrWhiteSpace(imagePath))
            {
                ModelState.AddModelError(nameof(model.ImageFile), "Please select a valid gallery image file.");
            }

            if (!ModelState.IsValid)
            {
                model.ArticleTitle = article.Title;
                return View(model);
            }

            await _newsCatalog.SaveGalleryImageAsync(new NewsGalleryImage
            {
                NewsArticleId = article.Id,
                ImagePath = imagePath!,
                AltText = model.AltText?.Trim(),
                IsActive = model.IsActive
            }, cancellationToken);

            TempData["SuccessMessage"] = "Gallery image added successfully.";
            return RedirectToAction(nameof(Gallery), "News", new { area = "Admin", id = article.Id });
        }

        [HttpGet]
        public async Task<IActionResult> EditGalleryImage(int id, CancellationToken cancellationToken)
        {
            var image = await _newsCatalog.GetGalleryImageByIdAsync(id, cancellationToken);
            if (image is null)
            {
                return NotFound();
            }

            var article = await _newsCatalog.GetArticleByIdAsync(image.NewsArticleId, includeGallery: false, cancellationToken);
            return View(new NewsGalleryImageFormModel
            {
                Id = image.Id,
                NewsArticleId = image.NewsArticleId,
                ArticleTitle = article?.Title ?? "News Article",
                ImagePath = image.ImagePath,
                AltText = image.AltText,
                DisplayOrder = image.DisplayOrder,
                IsActive = image.IsActive
            });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditGalleryImage(NewsGalleryImageFormModel model, CancellationToken cancellationToken)
        {
            var existing = await _newsCatalog.GetGalleryImageByIdAsync(model.Id, cancellationToken);
            if (existing is null)
            {
                return NotFound();
            }

            var article = await _newsCatalog.GetArticleByIdAsync(existing.NewsArticleId, includeGallery: false, cancellationToken);
            if (model.RemoveImage && (model.ImageFile is null || model.ImageFile.Length == 0))
            {
                ModelState.AddModelError(nameof(model.ImageFile), "Gallery image is required. Upload a replacement image or delete this item.");
                model.NewsArticleId = existing.NewsArticleId;
                model.ArticleTitle = article?.Title ?? "News Article";
                model.ImagePath = existing.ImagePath;
                return View(model);
            }

            if (!ModelState.IsValid)
            {
                model.NewsArticleId = existing.NewsArticleId;
                model.ArticleTitle = article?.Title ?? "News Article";
                model.ImagePath = existing.ImagePath;
                return View(model);
            }

            var imagePath = await ResolveImageFileAsync(model.ImageFile, existing.ImagePath, removeFlag: false, "news/gallery", cancellationToken);

            await _newsCatalog.SaveGalleryImageAsync(new NewsGalleryImage
            {
                Id = existing.Id,
                NewsArticleId = existing.NewsArticleId,
                ImagePath = imagePath ?? existing.ImagePath,
                AltText = model.AltText?.Trim(),
                DisplayOrder = existing.DisplayOrder,
                IsActive = model.IsActive
            }, cancellationToken);

            TempData["SuccessMessage"] = "Gallery image updated successfully.";
            return RedirectToAction(nameof(Gallery), "News", new { area = "Admin", id = existing.NewsArticleId });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteGalleryImage(int id, CancellationToken cancellationToken)
        {
            var deleted = await _newsCatalog.DeleteGalleryImageAsync(id, cancellationToken);
            if (deleted is not null)
            {
                FileStorage.DeleteFile(deleted.ImagePath);
                TempData["SuccessMessage"] = "Gallery image deleted successfully.";
                return RedirectToAction(nameof(Gallery), "News", new { area = "Admin", id = deleted.NewsArticleId });
            }

            TempData["SuccessMessage"] = "Gallery image deleted successfully.";
            return RedirectToAction(nameof(Index), "News", new { area = "Admin" });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateGalleryImageOrders(int articleId, [FromBody] List<int> orderedIds, CancellationToken cancellationToken)
        {
            if (articleId <= 0 || orderedIds is null || orderedIds.Count == 0)
            {
                return BadRequest();
            }

            await _newsCatalog.UpdateGalleryImageOrdersAsync(articleId, orderedIds, cancellationToken);
            return Ok(new { success = true });
        }

        #endregion

        private async Task ValidateArticleSlugAsync(NewsFormModel model, int? excludeArticleId, CancellationToken cancellationToken)
        {
            var candidate = string.IsNullOrWhiteSpace(model.PageUrl) ? model.Title : model.PageUrl;
            var normalized = SlugHelper.Normalize(candidate);
            model.PageUrl = normalized;

            if (string.IsNullOrWhiteSpace(normalized))
            {
                ModelState.AddModelError(nameof(model.PageUrl), "URL Slug is required and must contain letters or numbers.");
                return;
            }

            if (int.TryParse(normalized, out _) || string.Equals(normalized, "details", StringComparison.OrdinalIgnoreCase))
            {
                ModelState.AddModelError(nameof(model.PageUrl), "URL Slug cannot be purely numeric or \"details\".");
                return;
            }

            if (await _newsCatalog.IsPageUrlTakenAsync(normalized, excludeArticleId, cancellationToken))
            {
                ModelState.AddModelError(nameof(model.PageUrl), "Another news article already uses this URL slug.");
            }
        }
    }
}
