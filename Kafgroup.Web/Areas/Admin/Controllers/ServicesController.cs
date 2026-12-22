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
    public class ServicesController : AdminControllerBase
    {
        private readonly IServiceCatalogService _serviceCatalog;

        public ServicesController(IServiceCatalogService serviceCatalog, IFileStorageService fileStorage)
            : base(fileStorage)
        {
            _serviceCatalog = serviceCatalog;
        }

        #region Services CRUD

        [HttpGet]
        public async Task<IActionResult> Index(CancellationToken cancellationToken)
        {
            var model = await _serviceCatalog.GetAdminIndexAsync(cancellationToken);
            return View(model);
        }

        [HttpGet]
        public IActionResult Create() => View(new ServiceFormModel());

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(ServiceFormModel model, CancellationToken cancellationToken)
        {
            await ValidateServiceSlugAsync(model, excludeServiceId: null, cancellationToken);

            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var cardImagePath = await ResolveImageFileAsync(model.CardImageFile, null, model.RemoveCardImage, "services/cards", cancellationToken);
            var detailImagePath = await ResolveImageFileAsync(model.DetailImageFile, null, model.RemoveDetailImage, "services/details", cancellationToken);
            var processImagePath = await ResolveImageFileAsync(model.ProcessImageFile, null, model.RemoveProcessImage, "services/process", cancellationToken);
            var bannerImagePath = await ResolveImageFileAsync(model.BannerImageFile, null, model.RemoveBannerImage, "services/banners", cancellationToken);

            var saved = await _serviceCatalog.SaveServiceAsync(new Service
            {
                Title = model.Title.Trim(),
                TitleAr = model.TitleAr?.Trim(),
                PageUrl = model.PageUrl,
                ShortDescription = model.ShortDescription,
                ShortDescriptionAr = model.ShortDescriptionAr,
                Overview = model.Overview,
                OverviewAr = model.OverviewAr,
                CardImagePath = cardImagePath,
                CardImageAltText = model.CardImageAltText?.Trim(),
                DetailImagePath = detailImagePath,
                DetailImageAltText = model.DetailImageAltText?.Trim(),
                ProcessImagePath = processImagePath,
                ProcessImageAltText = model.ProcessImageAltText?.Trim(),
                BannerImagePath = bannerImagePath,
                BannerImageAltText = model.BannerImageAltText?.Trim(),
                ButtonText = model.ButtonText?.Trim(),
                ButtonTextAr = model.ButtonTextAr?.Trim(),
                ShowOnHome = model.ShowOnHome,
                IsActive = model.IsActive,
                MetaTitle = model.MetaTitle?.Trim(),
                MetaTitleAr = model.MetaTitleAr?.Trim(),
                MetaDescription = model.MetaDescription,
                MetaDescriptionAr = model.MetaDescriptionAr
            }, cancellationToken);

            TempData["SuccessMessage"] = $"Service \"{saved.Title}\" created successfully.";
            return RedirectToAction(nameof(Index), "Services", new { area = "Admin" });
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id, CancellationToken cancellationToken)
        {
            var entity = await _serviceCatalog.GetByIdAsync(id, includeFeatures: true, cancellationToken);
            if (entity is null)
            {
                return NotFound();
            }

            ViewBag.FeaturesCount = entity.Features.Count;
            return View(new ServiceFormModel
            {
                Id = entity.Id,
                Title = entity.Title,
                TitleAr = entity.TitleAr,
                PageUrl = entity.PageUrl,
                ShortDescription = entity.ShortDescription,
                ShortDescriptionAr = entity.ShortDescriptionAr,
                Overview = entity.Overview,
                OverviewAr = entity.OverviewAr,
                CardImagePath = entity.CardImagePath,
                CardImageAltText = entity.CardImageAltText,
                DetailImagePath = entity.DetailImagePath,
                DetailImageAltText = entity.DetailImageAltText,
                ProcessImagePath = entity.ProcessImagePath,
                ProcessImageAltText = entity.ProcessImageAltText,
                BannerImagePath = entity.BannerImagePath,
                BannerImageAltText = entity.BannerImageAltText,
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
        public async Task<IActionResult> Edit(ServiceFormModel model, CancellationToken cancellationToken)
        {
            var existing = await _serviceCatalog.GetByIdAsync(model.Id, includeFeatures: true, cancellationToken);
            if (existing is null)
            {
                return NotFound();
            }

            await ValidateServiceSlugAsync(model, excludeServiceId: existing.Id, cancellationToken);

            if (!ModelState.IsValid)
            {
                model.CardImagePath = existing.CardImagePath;
                model.DetailImagePath = existing.DetailImagePath;
                model.ProcessImagePath = existing.ProcessImagePath;
                model.BannerImagePath = existing.BannerImagePath;
                ViewBag.FeaturesCount = existing.Features.Count;
                return View(model);
            }

            var cardImagePath = await ResolveImageFileAsync(model.CardImageFile, existing.CardImagePath, model.RemoveCardImage, "services/cards", cancellationToken);
            var detailImagePath = await ResolveImageFileAsync(model.DetailImageFile, existing.DetailImagePath, model.RemoveDetailImage, "services/details", cancellationToken);
            var processImagePath = await ResolveImageFileAsync(model.ProcessImageFile, existing.ProcessImagePath, model.RemoveProcessImage, "services/process", cancellationToken);
            var bannerImagePath = await ResolveImageFileAsync(model.BannerImageFile, existing.BannerImagePath, model.RemoveBannerImage, "services/banners", cancellationToken);

            await _serviceCatalog.SaveServiceAsync(new Service
            {
                Id = existing.Id,
                Title = model.Title.Trim(),
                TitleAr = model.TitleAr?.Trim(),
                PageUrl = model.PageUrl,
                ShortDescription = model.ShortDescription,
                ShortDescriptionAr = model.ShortDescriptionAr,
                Overview = model.Overview,
                OverviewAr = model.OverviewAr,
                CardImagePath = cardImagePath,
                CardImageAltText = model.CardImageAltText?.Trim(),
                DetailImagePath = detailImagePath,
                DetailImageAltText = model.DetailImageAltText?.Trim(),
                ProcessImagePath = processImagePath,
                ProcessImageAltText = model.ProcessImageAltText?.Trim(),
                BannerImagePath = bannerImagePath,
                BannerImageAltText = model.BannerImageAltText?.Trim(),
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

            TempData["SuccessMessage"] = "Service updated successfully.";
            return RedirectToAction(nameof(Index), "Services", new { area = "Admin" });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
        {
            var deleted = await _serviceCatalog.DeleteServiceAsync(id, cancellationToken);
            if (deleted is not null)
            {
                FileStorage.DeleteFile(deleted.CardImagePath);
                FileStorage.DeleteFile(deleted.DetailImagePath);
                FileStorage.DeleteFile(deleted.ProcessImagePath);
                FileStorage.DeleteFile(deleted.BannerImagePath);
            }

            TempData["SuccessMessage"] = "Service deleted successfully.";
            return RedirectToAction(nameof(Index), "Services", new { area = "Admin" });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateServiceOrders([FromBody] List<int> orderedIds, CancellationToken cancellationToken)
        {
            if (orderedIds is null || orderedIds.Count == 0)
            {
                return BadRequest();
            }

            await _serviceCatalog.UpdateServiceOrdersAsync(orderedIds, cancellationToken);
            return Ok(new { success = true });
        }

        #endregion

        #region Service Process / Feature Steps CRUD

        [HttpGet]
        public async Task<IActionResult> Features(int id, CancellationToken cancellationToken)
        {
            var service = await _serviceCatalog.GetByIdAsync(id, includeFeatures: false, cancellationToken);
            if (service is null)
            {
                return NotFound();
            }

            var features = await _serviceCatalog.GetFeaturesAsync(id, cancellationToken);
            return View(new ServiceFeaturesPageViewModel
            {
                Service = service,
                Features = features
            });
        }

        [HttpGet]
        public async Task<IActionResult> CreateFeature(int serviceId, CancellationToken cancellationToken)
        {
            var service = await _serviceCatalog.GetByIdAsync(serviceId, includeFeatures: false, cancellationToken);
            if (service is null)
            {
                return NotFound();
            }

            return View(new ServiceFeatureFormModel
            {
                ServiceId = service.Id,
                ServiceTitle = service.Title
            });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateFeature(ServiceFeatureFormModel model, CancellationToken cancellationToken)
        {
            var service = await _serviceCatalog.GetByIdAsync(model.ServiceId, includeFeatures: false, cancellationToken);
            if (service is null)
            {
                return NotFound();
            }

            if (!ModelState.IsValid)
            {
                model.ServiceTitle = service.Title;
                return View(model);
            }

            await _serviceCatalog.SaveFeatureAsync(new ServiceFeature
            {
                ServiceId = service.Id,
                Title = model.Title.Trim(),
                TitleAr = model.TitleAr?.Trim(),
                Description = model.Description,
                DescriptionAr = model.DescriptionAr,
                IsActive = model.IsActive
            }, cancellationToken);

            TempData["SuccessMessage"] = "Process step added successfully.";
            return RedirectToAction(nameof(Features), "Services", new { area = "Admin", id = service.Id });
        }

        [HttpGet]
        public async Task<IActionResult> EditFeature(int id, CancellationToken cancellationToken)
        {
            var feature = await _serviceCatalog.GetFeatureByIdAsync(id, cancellationToken);
            if (feature is null)
            {
                return NotFound();
            }

            var service = await _serviceCatalog.GetByIdAsync(feature.ServiceId, includeFeatures: false, cancellationToken);

            return View(new ServiceFeatureFormModel
            {
                Id = feature.Id,
                ServiceId = feature.ServiceId,
                ServiceTitle = service?.Title ?? "Service",
                Title = feature.Title,
                TitleAr = feature.TitleAr,
                Description = feature.Description,
                DescriptionAr = feature.DescriptionAr,
                DisplayOrder = feature.DisplayOrder,
                IsActive = feature.IsActive
            });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditFeature(ServiceFeatureFormModel model, CancellationToken cancellationToken)
        {
            var existing = await _serviceCatalog.GetFeatureByIdAsync(model.Id, cancellationToken);
            if (existing is null)
            {
                return NotFound();
            }

            var service = await _serviceCatalog.GetByIdAsync(existing.ServiceId, includeFeatures: false, cancellationToken);
            if (!ModelState.IsValid)
            {
                model.ServiceId = existing.ServiceId;
                model.ServiceTitle = service?.Title ?? "Service";
                return View(model);
            }

            await _serviceCatalog.SaveFeatureAsync(new ServiceFeature
            {
                Id = existing.Id,
                ServiceId = existing.ServiceId,
                Title = model.Title.Trim(),
                TitleAr = model.TitleAr?.Trim(),
                Description = model.Description,
                DescriptionAr = model.DescriptionAr,
                DisplayOrder = existing.DisplayOrder,
                IsActive = model.IsActive
            }, cancellationToken);

            TempData["SuccessMessage"] = "Process step updated successfully.";
            return RedirectToAction(nameof(Features), "Services", new { area = "Admin", id = existing.ServiceId });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteFeature(int id, CancellationToken cancellationToken)
        {
            var deleted = await _serviceCatalog.DeleteFeatureAsync(id, cancellationToken);
            TempData["SuccessMessage"] = "Process step deleted successfully.";
            if (deleted is not null)
            {
                return RedirectToAction(nameof(Features), "Services", new { area = "Admin", id = deleted.ServiceId });
            }

            return RedirectToAction(nameof(Index), "Services", new { area = "Admin" });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateServiceFeatureOrders(int serviceId, [FromBody] List<int> orderedIds, CancellationToken cancellationToken)
        {
            if (serviceId <= 0 || orderedIds is null || orderedIds.Count == 0)
            {
                return BadRequest();
            }

            await _serviceCatalog.UpdateFeatureOrdersAsync(serviceId, orderedIds, cancellationToken);
            return Ok(new { success = true });
        }

        #endregion

        private async Task ValidateServiceSlugAsync(ServiceFormModel model, int? excludeServiceId, CancellationToken cancellationToken)
        {
            var candidate = string.IsNullOrWhiteSpace(model.PageUrl) ? model.Title : model.PageUrl;
            var normalized = SlugHelper.Normalize(candidate);
            model.PageUrl = normalized;

            if (string.IsNullOrWhiteSpace(normalized))
            {
                ModelState.AddModelError(nameof(model.PageUrl), "URL Slug is required and must contain letters or numbers.");
                return;
            }

            if (int.TryParse(normalized, out _))
            {
                ModelState.AddModelError(nameof(model.PageUrl), "URL Slug cannot be purely numeric; include at least one letter (e.g., service-1).");
                return;
            }

            if (await _serviceCatalog.IsPageUrlTakenAsync(normalized, excludeServiceId, cancellationToken))
            {
                ModelState.AddModelError(nameof(model.PageUrl), "Another service already uses this URL slug.");
            }
        }
    }
}
