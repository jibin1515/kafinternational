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
    public class PagesController : AdminControllerBase
    {
        private readonly IPageSettingService _pageSettingService;

        public PagesController(IPageSettingService pageSettingService, IFileStorageService fileStorage)
            : base(fileStorage)
        {
            _pageSettingService = pageSettingService;
        }

        [HttpGet]
        public async Task<IActionResult> Index(CancellationToken cancellationToken)
        {
            var pages = await _pageSettingService.GetAllAsync(cancellationToken);
            return View(pages);
        }

        [HttpGet]
        public IActionResult Create(string? slug = null, string? name = null)
        {
            var def = !string.IsNullOrWhiteSpace(slug) ? StandardPages.FindBySlug(slug) : null;
            var isPermanent = def?.IsPermanent == true || StandardPages.IsHomeSlug(slug);
            var resolvedSlug = isPermanent
                ? StandardPages.HomeSlug
                : (!string.IsNullOrWhiteSpace(slug) ? StandardPages.NormalizeSlug(slug) : string.Empty);

            return View(new PageSettingFormModel
            {
                PageSlug = resolvedSlug,
                PageName = !string.IsNullOrWhiteSpace(name) ? name : (def?.Name ?? string.Empty),
                PageNameAr = def?.BannerTitleAr,
                ShowOnFooter = def is not null,
                BannerTitle = !isPermanent ? (def?.BannerTitle ?? name) : null,
                BannerTitleAr = !isPermanent ? def?.BannerTitleAr : null,
                BreadcrumbLabel = !isPermanent ? def?.BannerTitle : null,
                BreadcrumbLabelAr = !isPermanent ? def?.BannerTitleAr : null,
                IsPermanent = isPermanent,
                IsActive = true
            });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(PageSettingFormModel model, bool removeImage = false, CancellationToken cancellationToken = default)
        {
            var isPermanent = model.IsPermanent || StandardPages.IsHomeSlug(model.PageSlug);
            var normalizedSlug = isPermanent
                ? StandardPages.HomeSlug
                : StandardPages.NormalizeSlug(model.PageSlug);

            model.IsPermanent = isPermanent;
            model.PageSlug = normalizedSlug;

            if (!isPermanent && string.IsNullOrWhiteSpace(normalizedSlug))
            {
                ModelState.AddModelError(nameof(model.PageSlug), "Page URL / Slug is required.");
            }

            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var existingBySlug = await _pageSettingService.GetBySlugAsync(normalizedSlug, activeOnly: false, cancellationToken);
            if (existingBySlug is not null)
            {
                ModelState.AddModelError(nameof(model.PageSlug), "A page with this slug already exists.");
                return View(model);
            }

            var bannerPath = isPermanent
                ? null
                : await ResolveImageFileAsync(model.ImageFile, null, removeImage, "pages/banners", cancellationToken);

            await _pageSettingService.SaveAsync(new PageSetting
            {
                PageSlug = normalizedSlug,
                PageName = model.PageName.Trim(),
                PageNameAr = model.PageNameAr?.Trim(),
                ShowOnFooter = model.ShowOnFooter,
                BannerTitle = isPermanent ? null : model.BannerTitle,
                BannerTitleAr = isPermanent ? null : model.BannerTitleAr,
                BannerImagePath = bannerPath,
                BannerAltText = isPermanent ? null : model.BannerAltText,
                BreadcrumbLabel = isPermanent ? null : model.BreadcrumbLabel,
                BreadcrumbLabelAr = isPermanent ? null : model.BreadcrumbLabelAr,
                MetaTitle = model.MetaTitle,
                MetaTitleAr = model.MetaTitleAr,
                MetaDescription = model.MetaDescription,
                MetaDescriptionAr = model.MetaDescriptionAr,
                IsPermanent = isPermanent,
                IsActive = isPermanent || model.IsActive
            }, cancellationToken);

            TempData["SuccessMessage"] = "Page settings created successfully.";
            return RedirectToAction(nameof(Index), "Pages", new { area = "Admin" });
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id, CancellationToken cancellationToken)
        {
            var entity = await _pageSettingService.GetByIdAsync(id, cancellationToken);
            if (entity is null)
            {
                return NotFound();
            }

            return View(new PageSettingFormModel
            {
                Id = entity.Id,
                DisplayOrder = entity.DisplayOrder,
                IsPermanent = entity.IsPermanent,
                PageSlug = entity.PageSlug,
                PageName = entity.PageName,
                PageNameAr = entity.PageNameAr,
                ShowOnFooter = entity.ShowOnFooter,
                BannerTitle = entity.BannerTitle,
                BannerTitleAr = entity.BannerTitleAr,
                BannerImagePath = entity.BannerImagePath,
                BannerAltText = entity.BannerAltText,
                BreadcrumbLabel = entity.BreadcrumbLabel,
                BreadcrumbLabelAr = entity.BreadcrumbLabelAr,
                MetaTitle = entity.MetaTitle,
                MetaTitleAr = entity.MetaTitleAr,
                MetaDescription = entity.MetaDescription,
                MetaDescriptionAr = entity.MetaDescriptionAr,
                IsActive = entity.IsActive
            });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(PageSettingFormModel model, bool removeImage = false, CancellationToken cancellationToken = default)
        {
            var existing = await _pageSettingService.GetByIdAsync(model.Id, cancellationToken);
            if (existing is null)
            {
                return NotFound();
            }

            var isPermanent = existing.IsPermanent;
            var normalizedSlug = isPermanent
                ? existing.PageSlug
                : (StandardPages.IsHomeSlug(model.PageSlug) ? StandardPages.HomeSlug : StandardPages.NormalizeSlug(model.PageSlug));

            model.IsPermanent = isPermanent;
            model.DisplayOrder = existing.DisplayOrder;
            model.PageSlug = normalizedSlug;

            if (!isPermanent && normalizedSlug == StandardPages.HomeSlug)
            {
                var conflictingHome = await _pageSettingService.GetBySlugAsync(StandardPages.HomeSlug, activeOnly: false, cancellationToken);
                if (conflictingHome is not null && conflictingHome.Id != existing.Id)
                {
                    ModelState.AddModelError(nameof(model.PageSlug), "Another page already uses the Home route.");
                }
            }

            if (!isPermanent)
            {
                if (string.IsNullOrWhiteSpace(normalizedSlug))
                {
                    ModelState.AddModelError(nameof(model.PageSlug), "Page URL / Slug is required.");
                }
                else
                {
                    var existingBySlug = await _pageSettingService.GetBySlugAsync(normalizedSlug, activeOnly: false, cancellationToken);
                    if (existingBySlug is not null && existingBySlug.Id != existing.Id)
                    {
                        ModelState.AddModelError(nameof(model.PageSlug), "Another page already uses this slug.");
                    }
                }
            }

            if (!ModelState.IsValid)
            {
                model.BannerImagePath = existing.BannerImagePath;
                return View(model);
            }

            var bannerPath = isPermanent
                ? null
                : await ResolveImageFileAsync(model.ImageFile, existing.BannerImagePath, removeImage || model.RemoveImage, "pages/banners", cancellationToken);

            await _pageSettingService.SaveAsync(new PageSetting
            {
                Id = existing.Id,
                DisplayOrder = existing.DisplayOrder,
                IsPermanent = isPermanent,
                PageSlug = normalizedSlug,
                PageName = model.PageName.Trim(),
                PageNameAr = model.PageNameAr?.Trim(),
                ShowOnFooter = model.ShowOnFooter,
                BannerTitle = isPermanent ? null : model.BannerTitle,
                BannerTitleAr = isPermanent ? null : model.BannerTitleAr,
                BannerImagePath = bannerPath,
                BannerAltText = isPermanent ? null : model.BannerAltText,
                BreadcrumbLabel = isPermanent ? null : model.BreadcrumbLabel,
                BreadcrumbLabelAr = isPermanent ? null : model.BreadcrumbLabelAr,
                MetaTitle = model.MetaTitle,
                MetaTitleAr = model.MetaTitleAr,
                MetaDescription = model.MetaDescription,
                MetaDescriptionAr = model.MetaDescriptionAr,
                IsActive = isPermanent || model.IsActive
            }, cancellationToken);

            TempData["SuccessMessage"] = "Page settings updated successfully.";
            return RedirectToAction(nameof(Index), "Pages", new { area = "Admin" });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
        {
            var existing = await _pageSettingService.GetByIdAsync(id, cancellationToken);
            if (existing is null)
            {
                return RedirectToAction(nameof(Index), "Pages", new { area = "Admin" });
            }

            if (existing.IsPermanent)
            {
                TempData["ErrorMessage"] = "The permanent Home page cannot be deleted.";
                return RedirectToAction(nameof(Index), "Pages", new { area = "Admin" });
            }

            var deleted = await _pageSettingService.DeleteAsync(id, cancellationToken);
            if (deleted is not null)
            {
                FileStorage.DeleteFile(deleted.BannerImagePath);
            }

            TempData["SuccessMessage"] = "Page record deleted successfully.";
            return RedirectToAction(nameof(Index), "Pages", new { area = "Admin" });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SyncStandardPages(CancellationToken cancellationToken)
        {
            var addedCount = await _pageSettingService.SyncStandardPagesAsync(cancellationToken);
            TempData["SuccessMessage"] = addedCount > 0
                ? $"Added {addedCount} available website page(s) to Page management."
                : "All available website pages are already configured.";
            return RedirectToAction(nameof(Index), "Pages", new { area = "Admin" });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdatePageOrders([FromBody] List<int> orderedIds, CancellationToken cancellationToken)
        {
            if (orderedIds is null || orderedIds.Count == 0)
            {
                return BadRequest();
            }

            await _pageSettingService.UpdateDisplayOrdersAsync(orderedIds, cancellationToken);
            return Ok(new { success = true });
        }
    }
}
