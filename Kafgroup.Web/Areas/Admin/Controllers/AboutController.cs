using Kafgroup.Application.Interfaces;
using Kafgroup.Application.Services;
using Kafgroup.Domain.Entities;
using Kafgroup.Domain.Entities.Common;
using Kafgroup.Web.Areas.Admin.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Kafgroup.Web.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize]
    public class AboutController : AdminControllerBase
    {
        private readonly IAboutService _aboutService;

        public AboutController(IAboutService aboutService, IFileStorageService fileStorage)
            : base(fileStorage)
        {
            _aboutService = aboutService;
        }

        [HttpGet]
        public async Task<IActionResult> Index(CancellationToken cancellationToken)
        {
            var model = await _aboutService.GetAdminDashboardAsync(cancellationToken);
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ToggleSection([FromBody] ToggleSectionRequest request, CancellationToken cancellationToken)
        {
            if (string.IsNullOrWhiteSpace(request.SectionKey))
            {
                return BadRequest("SectionKey is required.");
            }

            await _aboutService.ToggleSectionAsync(request.SectionKey, request.IsActive, cancellationToken);
            return Ok(new { success = true, sectionKey = request.SectionKey, isActive = request.IsActive });
        }

        #region Single-Record Sections

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SaveIntro(AboutIntroFormModel model, CancellationToken cancellationToken)
        {
            var existing = await _aboutService.GetSingleSectionAsync<AboutIntro>(cancellationToken);
            var imagePath = await ResolveImageFileAsync(model.ImageFile, existing?.ImagePath, model.RemoveMainImage, "about/intro", cancellationToken);
            var iconPath = await ResolveImageFileAsync(model.ExperienceIconFile, existing?.ExperienceIconPath, model.RemoveExperienceIconImage, "about/intro", cancellationToken);

            await _aboutService.SaveIntroAsync(new AboutIntro
            {
                SectionLabel = model.SectionLabel,
                SectionLabelAr = model.SectionLabelAr,
                Title = model.Title,
                TitleAr = model.TitleAr,
                Description = model.Description,
                DescriptionAr = model.DescriptionAr,
                ImagePath = imagePath,
                ImageAltText = model.ImageAltText,
                ExperienceValue = model.ExperienceValue,
                ExperienceSuffix = model.ExperienceSuffix,
                ExperienceSuffixAr = model.ExperienceSuffixAr,
                ExperienceLabel = model.ExperienceLabel,
                ExperienceLabelAr = model.ExperienceLabelAr,
                ExperienceIconPath = iconPath,
                ExperienceIconAltText = model.ExperienceIconAltText,
                IsActive = model.IsActive
            }, cancellationToken);

            TempData["SuccessMessage"] = "About intro section saved successfully.";
            return RedirectToAdminAbout("Index");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SaveWhyChoose(AboutWhyChooseFormModel model, bool removeImage = false, CancellationToken cancellationToken = default)
        {
            var existing = await _aboutService.GetSingleSectionAsync<AboutWhyChoose>(cancellationToken);
            var centerImagePath = await ResolveImageFileAsync(model.ImageFile, existing?.CenterImagePath, removeImage || model.RemoveImage, "about/why-choose", cancellationToken);

            await _aboutService.SaveWhyChooseAsync(new AboutWhyChoose
            {
                SectionLabel = model.SectionLabel,
                SectionLabelAr = model.SectionLabelAr,
                Title = model.Title,
                TitleAr = model.TitleAr,
                CenterImagePath = centerImagePath,
                CenterImageAltText = model.CenterImageAltText,
                IsActive = model.IsActive
            }, cancellationToken);

            TempData["SuccessMessage"] = "Why Choose Us section saved successfully.";
            return RedirectToAdminAbout("Index");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SaveFoundation(AboutFoundationFormModel model, bool removeImage = false, CancellationToken cancellationToken = default)
        {
            var existing = await _aboutService.GetSingleSectionAsync<AboutFoundation>(cancellationToken);
            var bgPath = await ResolveImageFileAsync(model.ImageFile, existing?.BackgroundImagePath, removeImage || model.RemoveImage, "about/foundation", cancellationToken);

            await _aboutService.SaveFoundationAsync(new AboutFoundation
            {
                SectionLabel = model.SectionLabel,
                SectionLabelAr = model.SectionLabelAr,
                Title = model.Title,
                TitleAr = model.TitleAr,
                BackgroundImagePath = bgPath,
                BackgroundImageAltText = model.BackgroundImageAltText,
                IsActive = model.IsActive
            }, cancellationToken);

            TempData["SuccessMessage"] = "Foundation section header saved successfully.";
            return RedirectToAdminAbout("Index");
        }

        #endregion

        #region Why Choose Us Feature Items (Ordered)

        [HttpGet]
        public IActionResult CreateWhyChooseItem() => View(new AboutWhyChooseItemFormModel());

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateWhyChooseItem(AboutWhyChooseItemFormModel model, CancellationToken cancellationToken)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            await _aboutService.SaveOrderedItemAsync(new AboutWhyChooseItem
            {
                Title = model.Title,
                TitleAr = model.TitleAr,
                Description = model.Description,
                DescriptionAr = model.DescriptionAr,
                ColumnSide = NormalizeColumnSide(model.ColumnSide),
                IsActive = model.IsActive
            }, cancellationToken);

            TempData["SuccessMessage"] = "Why Choose Us card created successfully.";
            return RedirectToAdminAbout("Index");
        }

        [HttpGet]
        public async Task<IActionResult> EditWhyChooseItem(int id, CancellationToken cancellationToken)
        {
            var entity = await _aboutService.GetOrderedItemByIdAsync<AboutWhyChooseItem>(id, cancellationToken);
            if (entity is null)
            {
                return NotFound();
            }

            return View(new AboutWhyChooseItemFormModel
            {
                Id = entity.Id,
                Title = entity.Title,
                TitleAr = entity.TitleAr,
                Description = entity.Description,
                DescriptionAr = entity.DescriptionAr,
                ColumnSide = entity.ColumnSide,
                DisplayOrder = entity.DisplayOrder,
                IsActive = entity.IsActive
            });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditWhyChooseItem(AboutWhyChooseItemFormModel model, CancellationToken cancellationToken)
        {
            var existing = await _aboutService.GetOrderedItemByIdAsync<AboutWhyChooseItem>(model.Id, cancellationToken);
            if (existing is null)
            {
                return NotFound();
            }

            if (!ModelState.IsValid)
            {
                return View(model);
            }

            await _aboutService.SaveOrderedItemAsync(new AboutWhyChooseItem
            {
                Id = existing.Id,
                Title = model.Title,
                TitleAr = model.TitleAr,
                Description = model.Description,
                DescriptionAr = model.DescriptionAr,
                ColumnSide = NormalizeColumnSide(model.ColumnSide),
                DisplayOrder = existing.DisplayOrder,
                IsActive = model.IsActive
            }, cancellationToken);

            TempData["SuccessMessage"] = "Why Choose Us card updated successfully.";
            return RedirectToAdminAbout("Index");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteWhyChooseItem(int id, CancellationToken cancellationToken)
        {
            await _aboutService.DeleteOrderedItemAsync<AboutWhyChooseItem>(id, cancellationToken);
            TempData["SuccessMessage"] = "Why Choose Us card deleted successfully.";
            return RedirectToAdminAbout("Index");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public Task<IActionResult> UpdateWhyChooseItemOrders([FromBody] List<int> orderedIds, CancellationToken cancellationToken) =>
            UpdateOrdersCoreAsync<AboutWhyChooseItem>(orderedIds, cancellationToken);

        #endregion

        #region Foundation Tabs (Ordered)

        [HttpGet]
        public IActionResult CreateFoundationItem() => View(new AboutFoundationItemFormModel());

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateFoundationItem(AboutFoundationItemFormModel model, bool removeImage = false, CancellationToken cancellationToken = default)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var imagePath = await ResolveImageFileAsync(model.ImageFile, null, removeImage, "about/foundation", cancellationToken);

            await _aboutService.SaveOrderedItemAsync(new AboutFoundationItem
            {
                TabTitle = model.TabTitle,
                TabTitleAr = model.TabTitleAr,
                ContentTitle = model.ContentTitle,
                ContentTitleAr = model.ContentTitleAr,
                Description = model.Description,
                DescriptionAr = model.DescriptionAr,
                ImagePath = imagePath,
                ImageAltText = model.ImageAltText,
                IsActive = model.IsActive
            }, cancellationToken);

            TempData["SuccessMessage"] = "Foundation tab created successfully.";
            return RedirectToAdminAbout("Index");
        }

        [HttpGet]
        public async Task<IActionResult> EditFoundationItem(int id, CancellationToken cancellationToken)
        {
            var entity = await _aboutService.GetOrderedItemByIdAsync<AboutFoundationItem>(id, cancellationToken);
            if (entity is null)
            {
                return NotFound();
            }

            return View(new AboutFoundationItemFormModel
            {
                Id = entity.Id,
                TabTitle = entity.TabTitle,
                TabTitleAr = entity.TabTitleAr,
                ContentTitle = entity.ContentTitle,
                ContentTitleAr = entity.ContentTitleAr,
                Description = entity.Description,
                DescriptionAr = entity.DescriptionAr,
                ImagePath = entity.ImagePath,
                ImageAltText = entity.ImageAltText,
                DisplayOrder = entity.DisplayOrder,
                IsActive = entity.IsActive
            });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditFoundationItem(AboutFoundationItemFormModel model, bool removeImage = false, CancellationToken cancellationToken = default)
        {
            var existing = await _aboutService.GetOrderedItemByIdAsync<AboutFoundationItem>(model.Id, cancellationToken);
            if (existing is null)
            {
                return NotFound();
            }

            if (!ModelState.IsValid)
            {
                model.ImagePath = existing.ImagePath;
                return View(model);
            }

            var imagePath = await ResolveImageFileAsync(model.ImageFile, existing.ImagePath, removeImage || model.RemoveImage, "about/foundation", cancellationToken);

            await _aboutService.SaveOrderedItemAsync(new AboutFoundationItem
            {
                Id = existing.Id,
                TabTitle = model.TabTitle,
                TabTitleAr = model.TabTitleAr,
                ContentTitle = model.ContentTitle,
                ContentTitleAr = model.ContentTitleAr,
                Description = model.Description,
                DescriptionAr = model.DescriptionAr,
                ImagePath = imagePath,
                ImageAltText = model.ImageAltText,
                DisplayOrder = existing.DisplayOrder,
                IsActive = model.IsActive
            }, cancellationToken);

            TempData["SuccessMessage"] = "Foundation tab updated successfully.";
            return RedirectToAdminAbout("Index");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteFoundationItem(int id, CancellationToken cancellationToken)
        {
            var deleted = await _aboutService.DeleteOrderedItemAsync<AboutFoundationItem>(id, cancellationToken);
            if (deleted is not null)
            {
                FileStorage.DeleteFile(deleted.ImagePath);
            }

            TempData["SuccessMessage"] = "Foundation tab deleted successfully.";
            return RedirectToAdminAbout("Index");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public Task<IActionResult> UpdateFoundationItemOrders([FromBody] List<int> orderedIds, CancellationToken cancellationToken) =>
            UpdateOrdersCoreAsync<AboutFoundationItem>(orderedIds, cancellationToken);

        #endregion

        private async Task<IActionResult> UpdateOrdersCoreAsync<T>(List<int> orderedIds, CancellationToken cancellationToken) where T : BaseEntity, IOrderedEntity
        {
            if (orderedIds is null || orderedIds.Count == 0)
            {
                return BadRequest();
            }

            await _aboutService.UpdateDisplayOrdersAsync<T>(orderedIds, cancellationToken);
            return Ok(new { success = true });
        }

        private IActionResult RedirectToAdminAbout(string fragment) =>
            RedirectToAction(nameof(Index), "About", new { area = "Admin" }, fragment);

        private static string NormalizeColumnSide(string? side) =>
            string.Equals(side, "Right", StringComparison.OrdinalIgnoreCase) ? "Right" : "Left";
    }
}
