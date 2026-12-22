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
    public class ProjectsController : AdminControllerBase
    {
        private readonly IProjectCatalogService _projectCatalog;

        public ProjectsController(IProjectCatalogService projectCatalog, IFileStorageService fileStorage)
            : base(fileStorage)
        {
            _projectCatalog = projectCatalog;
        }

        #region Projects CRUD

        [HttpGet]
        public async Task<IActionResult> Index(CancellationToken cancellationToken)
        {
            var model = await _projectCatalog.GetAdminIndexAsync(cancellationToken);
            return View(model);
        }

        [HttpGet]
        public IActionResult Create() => View(new ProjectFormModel());

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(ProjectFormModel model, CancellationToken cancellationToken)
        {
            await ValidateProjectSlugAsync(model, excludeProjectId: null, cancellationToken);
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var bannerImagePath = await ResolveImageFileAsync(model.BannerImageFile, null, model.RemoveBannerImage, "projects/banners", cancellationToken);
            var cardImagePath = await ResolveImageFileAsync(model.CardImageFile, null, model.RemoveCardImage, "projects/cards", cancellationToken);
            var detailImagePath = await ResolveImageFileAsync(model.DetailImageFile, null, model.RemoveDetailImage, "projects/details", cancellationToken);

            var saved = await _projectCatalog.SaveProjectAsync(new Project
            {
                ProjectCategoryId = null,
                Title = model.Title.Trim(),
                TitleAr = model.TitleAr?.Trim(),
                PageUrl = model.PageUrl,
                SectorLabel = model.SectorLabel?.Trim(),
                SectorLabelAr = model.SectorLabelAr?.Trim(),
                Location = model.Location?.Trim(),
                LocationAr = model.LocationAr?.Trim(),
                ProjectDate = model.ProjectDate,
                Status = model.Status?.Trim(),
                StatusAr = model.StatusAr?.Trim(),
                Overview = model.Overview,
                OverviewAr = model.OverviewAr,
                BannerImagePath = bannerImagePath,
                BannerImageAltText = model.BannerImageAltText?.Trim(),
                CardImagePath = cardImagePath,
                CardImageAltText = model.CardImageAltText?.Trim(),
                DetailImagePath = detailImagePath,
                DetailImageAltText = model.DetailImageAltText?.Trim(),
                ButtonText = model.ButtonText?.Trim(),
                ButtonTextAr = model.ButtonTextAr?.Trim(),
                ShowOnHome = model.ShowOnHome,
                IsActive = model.IsActive,
                MetaTitle = model.MetaTitle?.Trim(),
                MetaTitleAr = model.MetaTitleAr?.Trim(),
                MetaDescription = model.MetaDescription,
                MetaDescriptionAr = model.MetaDescriptionAr
            }, cancellationToken);

            TempData["SuccessMessage"] = $"Project \"{saved.Title}\" created successfully.";
            return RedirectToAction(nameof(Index), "Projects", new { area = "Admin" });
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id, CancellationToken cancellationToken)
        {
            var entity = await _projectCatalog.GetProjectByIdAsync(id, includeGallery: true, cancellationToken);
            if (entity is null)
            {
                return NotFound();
            }

            ViewBag.GalleryCount = entity.GalleryImages.Count;
            return View(new ProjectFormModel
            {
                Id = entity.Id,
                Title = entity.Title,
                TitleAr = entity.TitleAr,
                PageUrl = entity.PageUrl,
                SectorLabel = entity.SectorLabel,
                SectorLabelAr = entity.SectorLabelAr,
                Location = entity.Location,
                LocationAr = entity.LocationAr,
                ProjectDate = entity.ProjectDate,
                Status = entity.Status,
                StatusAr = entity.StatusAr,
                Overview = entity.Overview,
                OverviewAr = entity.OverviewAr,
                BannerImagePath = entity.BannerImagePath,
                BannerImageAltText = entity.BannerImageAltText,
                CardImagePath = entity.CardImagePath,
                CardImageAltText = entity.CardImageAltText,
                DetailImagePath = entity.DetailImagePath,
                DetailImageAltText = entity.DetailImageAltText,
                ButtonText = entity.ButtonText,
                ButtonTextAr = entity.ButtonTextAr,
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
        public async Task<IActionResult> Edit(ProjectFormModel model, CancellationToken cancellationToken)
        {
            var existing = await _projectCatalog.GetProjectByIdAsync(model.Id, includeGallery: true, cancellationToken);
            if (existing is null)
            {
                return NotFound();
            }

            await ValidateProjectSlugAsync(model, excludeProjectId: existing.Id, cancellationToken);
            if (!ModelState.IsValid)
            {
                model.BannerImagePath = existing.BannerImagePath;
                model.CardImagePath = existing.CardImagePath;
                model.DetailImagePath = existing.DetailImagePath;
                ViewBag.GalleryCount = existing.GalleryImages.Count;
                return View(model);
            }

            var bannerImagePath = await ResolveImageFileAsync(model.BannerImageFile, existing.BannerImagePath, model.RemoveBannerImage, "projects/banners", cancellationToken);
            var cardImagePath = await ResolveImageFileAsync(model.CardImageFile, existing.CardImagePath, model.RemoveCardImage, "projects/cards", cancellationToken);
            var detailImagePath = await ResolveImageFileAsync(model.DetailImageFile, existing.DetailImagePath, model.RemoveDetailImage, "projects/details", cancellationToken);

            await _projectCatalog.SaveProjectAsync(new Project
            {
                Id = existing.Id,
                ProjectCategoryId = null,
                Title = model.Title.Trim(),
                TitleAr = model.TitleAr?.Trim(),
                PageUrl = model.PageUrl,
                SectorLabel = model.SectorLabel?.Trim(),
                SectorLabelAr = model.SectorLabelAr?.Trim(),
                Location = model.Location?.Trim(),
                LocationAr = model.LocationAr?.Trim(),
                ProjectDate = model.ProjectDate,
                Status = model.Status?.Trim(),
                StatusAr = model.StatusAr?.Trim(),
                Overview = model.Overview,
                OverviewAr = model.OverviewAr,
                BannerImagePath = bannerImagePath,
                BannerImageAltText = model.BannerImageAltText?.Trim(),
                CardImagePath = cardImagePath,
                CardImageAltText = model.CardImageAltText?.Trim(),
                DetailImagePath = detailImagePath,
                DetailImageAltText = model.DetailImageAltText?.Trim(),
                ButtonText = model.ButtonText?.Trim(),
                ButtonTextAr = model.ButtonTextAr?.Trim(),
                ShowOnHome = model.ShowOnHome,
                IsActive = model.IsActive,
                DisplayOrder = existing.DisplayOrder,
                MetaTitle = model.MetaTitle?.Trim(),
                MetaTitleAr = model.MetaTitleAr?.Trim(),
                MetaDescription = model.MetaDescription,
                MetaDescriptionAr = model.MetaDescriptionAr
            }, cancellationToken);

            TempData["SuccessMessage"] = "Project updated successfully.";
            return RedirectToAction(nameof(Index), "Projects", new { area = "Admin" });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
        {
            var existing = await _projectCatalog.GetProjectByIdAsync(id, includeGallery: true, cancellationToken);
            if (existing is null)
            {
                return RedirectToAction(nameof(Index), "Projects", new { area = "Admin" });
            }

            foreach (var gallery in existing.GalleryImages)
            {
                FileStorage.DeleteFile(gallery.ImagePath);
            }

            var deleted = await _projectCatalog.DeleteProjectAsync(id, cancellationToken);
            if (deleted is not null)
            {
                FileStorage.DeleteFile(deleted.BannerImagePath);
                FileStorage.DeleteFile(deleted.CardImagePath);
                FileStorage.DeleteFile(deleted.DetailImagePath);
            }

            TempData["SuccessMessage"] = "Project deleted successfully.";
            return RedirectToAction(nameof(Index), "Projects", new { area = "Admin" });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateProjectOrders([FromBody] List<int> orderedIds, CancellationToken cancellationToken)
        {
            if (orderedIds is null || orderedIds.Count == 0)
            {
                return BadRequest();
            }

            await _projectCatalog.UpdateProjectOrdersAsync(orderedIds, cancellationToken);
            return Ok(new { success = true });
        }

        #endregion

        #region Project Gallery Images CRUD

        [HttpGet]
        public async Task<IActionResult> Gallery(int id, CancellationToken cancellationToken)
        {
            var project = await _projectCatalog.GetProjectByIdAsync(id, includeGallery: false, cancellationToken);
            if (project is null)
            {
                return NotFound();
            }

            var images = await _projectCatalog.GetGalleryImagesAsync(id, cancellationToken);
            return View(new ProjectGalleryPageViewModel
            {
                Project = project,
                GalleryImages = images
            });
        }

        [HttpGet]
        public async Task<IActionResult> CreateGalleryImage(int projectId, CancellationToken cancellationToken)
        {
            var project = await _projectCatalog.GetProjectByIdAsync(projectId, includeGallery: false, cancellationToken);
            if (project is null)
            {
                return NotFound();
            }

            return View(new ProjectGalleryImageFormModel
            {
                ProjectId = project.Id,
                ProjectTitle = project.Title
            });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateGalleryImage(ProjectGalleryImageFormModel model, CancellationToken cancellationToken)
        {
            var project = await _projectCatalog.GetProjectByIdAsync(model.ProjectId, includeGallery: false, cancellationToken);
            if (project is null)
            {
                return NotFound();
            }

            var imagePath = await ResolveImageFileAsync(model.ImageFile, null, model.RemoveImage, "projects/gallery", cancellationToken);
            if (string.IsNullOrWhiteSpace(imagePath))
            {
                ModelState.AddModelError(nameof(model.ImageFile), "Please select a valid gallery image file.");
            }

            if (!ModelState.IsValid)
            {
                model.ProjectTitle = project.Title;
                return View(model);
            }

            await _projectCatalog.SaveGalleryImageAsync(new ProjectGalleryImage
            {
                ProjectId = project.Id,
                ImagePath = imagePath!,
                AltText = model.AltText?.Trim(),
                IsActive = model.IsActive
            }, cancellationToken);

            TempData["SuccessMessage"] = "Gallery image added successfully.";
            return RedirectToAction(nameof(Gallery), "Projects", new { area = "Admin", id = project.Id });
        }

        [HttpGet]
        public async Task<IActionResult> EditGalleryImage(int id, CancellationToken cancellationToken)
        {
            var image = await _projectCatalog.GetGalleryImageByIdAsync(id, cancellationToken);
            if (image is null)
            {
                return NotFound();
            }

            var project = await _projectCatalog.GetProjectByIdAsync(image.ProjectId, includeGallery: false, cancellationToken);
            return View(new ProjectGalleryImageFormModel
            {
                Id = image.Id,
                ProjectId = image.ProjectId,
                ProjectTitle = project?.Title ?? "Project",
                ImagePath = image.ImagePath,
                AltText = image.AltText,
                DisplayOrder = image.DisplayOrder,
                IsActive = image.IsActive
            });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditGalleryImage(ProjectGalleryImageFormModel model, CancellationToken cancellationToken)
        {
            var existing = await _projectCatalog.GetGalleryImageByIdAsync(model.Id, cancellationToken);
            if (existing is null)
            {
                return NotFound();
            }

            var project = await _projectCatalog.GetProjectByIdAsync(existing.ProjectId, includeGallery: false, cancellationToken);
            if (model.RemoveImage && (model.ImageFile is null || model.ImageFile.Length == 0))
            {
                ModelState.AddModelError(nameof(model.ImageFile), "Gallery image is required. Upload a replacement image or delete this item.");
                model.ProjectId = existing.ProjectId;
                model.ProjectTitle = project?.Title ?? "Project";
                model.ImagePath = existing.ImagePath;
                return View(model);
            }

            if (!ModelState.IsValid)
            {
                model.ProjectId = existing.ProjectId;
                model.ProjectTitle = project?.Title ?? "Project";
                model.ImagePath = existing.ImagePath;
                return View(model);
            }

            var imagePath = await ResolveImageFileAsync(model.ImageFile, existing.ImagePath, removeFlag: false, "projects/gallery", cancellationToken);

            await _projectCatalog.SaveGalleryImageAsync(new ProjectGalleryImage
            {
                Id = existing.Id,
                ProjectId = existing.ProjectId,
                ImagePath = imagePath ?? existing.ImagePath,
                AltText = model.AltText?.Trim(),
                DisplayOrder = existing.DisplayOrder,
                IsActive = model.IsActive
            }, cancellationToken);

            TempData["SuccessMessage"] = "Gallery image updated successfully.";
            return RedirectToAction(nameof(Gallery), "Projects", new { area = "Admin", id = existing.ProjectId });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteGalleryImage(int id, CancellationToken cancellationToken)
        {
            var deleted = await _projectCatalog.DeleteGalleryImageAsync(id, cancellationToken);
            if (deleted is not null)
            {
                FileStorage.DeleteFile(deleted.ImagePath);
                TempData["SuccessMessage"] = "Gallery image deleted successfully.";
                return RedirectToAction(nameof(Gallery), "Projects", new { area = "Admin", id = deleted.ProjectId });
            }

            TempData["SuccessMessage"] = "Gallery image deleted successfully.";
            return RedirectToAction(nameof(Index), "Projects", new { area = "Admin" });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateGalleryImageOrders(int projectId, [FromBody] List<int> orderedIds, CancellationToken cancellationToken)
        {
            if (projectId <= 0 || orderedIds is null || orderedIds.Count == 0)
            {
                return BadRequest();
            }

            await _projectCatalog.UpdateGalleryImageOrdersAsync(projectId, orderedIds, cancellationToken);
            return Ok(new { success = true });
        }

        #endregion

        private async Task ValidateProjectSlugAsync(ProjectFormModel model, int? excludeProjectId, CancellationToken cancellationToken)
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

            if (await _projectCatalog.IsProjectPageUrlTakenAsync(normalized, excludeProjectId, cancellationToken))
            {
                ModelState.AddModelError(nameof(model.PageUrl), "Another project already uses this URL slug.");
            }
        }
    }
}
