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
    public class SubsidiariesController : AdminControllerBase
    {
        private readonly ISubsidiaryCatalogService _subsidiaryCatalog;

        public SubsidiariesController(ISubsidiaryCatalogService subsidiaryCatalog, IFileStorageService fileStorage)
            : base(fileStorage)
        {
            _subsidiaryCatalog = subsidiaryCatalog;
        }

        [HttpGet]
        public async Task<IActionResult> Index(CancellationToken cancellationToken)
        {
            var model = await _subsidiaryCatalog.GetAdminIndexAsync(cancellationToken);
            return View(model);
        }

        [HttpGet]
        public IActionResult Create() => View(new SubsidiaryFormModel());

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(SubsidiaryFormModel model, bool removeImage = false, CancellationToken cancellationToken = default)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var logoPath = await ResolveImageFileAsync(model.ImageFile, null, removeImage || model.RemoveImage, "subsidiaries", cancellationToken);

            var saved = await _subsidiaryCatalog.SaveAsync(new Subsidiary
            {
                Title = model.Title.Trim(),
                TitleAr = model.TitleAr?.Trim(),
                Description = model.Description,
                DescriptionAr = model.DescriptionAr,
                LogoPath = logoPath,
                LogoAltText = model.LogoAltText?.Trim(),
                ButtonText = model.ButtonText?.Trim(),
                ButtonTextAr = model.ButtonTextAr?.Trim(),
                ButtonUrl = model.ButtonUrl?.Trim(),
                OpenInNewTab = model.OpenInNewTab,
                IsActive = model.IsActive
            }, cancellationToken);

            TempData["SuccessMessage"] = $"Subsidiary \"{saved.Title}\" created successfully.";
            return RedirectToAction(nameof(Index), "Subsidiaries", new { area = "Admin" });
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id, CancellationToken cancellationToken)
        {
            var entity = await _subsidiaryCatalog.GetByIdAsync(id, cancellationToken);
            if (entity is null)
            {
                return NotFound();
            }

            return View(new SubsidiaryFormModel
            {
                Id = entity.Id,
                Title = entity.Title,
                TitleAr = entity.TitleAr,
                Description = entity.Description,
                DescriptionAr = entity.DescriptionAr,
                LogoPath = entity.LogoPath,
                LogoAltText = entity.LogoAltText,
                ButtonText = entity.ButtonText,
                ButtonTextAr = entity.ButtonTextAr,
                ButtonUrl = entity.ButtonUrl,
                OpenInNewTab = entity.OpenInNewTab,
                DisplayOrder = entity.DisplayOrder,
                IsActive = entity.IsActive
            });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(SubsidiaryFormModel model, bool removeImage = false, CancellationToken cancellationToken = default)
        {
            var existing = await _subsidiaryCatalog.GetByIdAsync(model.Id, cancellationToken);
            if (existing is null)
            {
                return NotFound();
            }

            if (!ModelState.IsValid)
            {
                model.LogoPath = existing.LogoPath;
                return View(model);
            }

            var logoPath = await ResolveImageFileAsync(model.ImageFile, existing.LogoPath, removeImage || model.RemoveImage, "subsidiaries", cancellationToken);

            await _subsidiaryCatalog.SaveAsync(new Subsidiary
            {
                Id = existing.Id,
                Title = model.Title.Trim(),
                TitleAr = model.TitleAr?.Trim(),
                Description = model.Description,
                DescriptionAr = model.DescriptionAr,
                LogoPath = logoPath,
                LogoAltText = model.LogoAltText?.Trim(),
                ButtonText = model.ButtonText?.Trim(),
                ButtonTextAr = model.ButtonTextAr?.Trim(),
                ButtonUrl = model.ButtonUrl?.Trim(),
                OpenInNewTab = model.OpenInNewTab,
                DisplayOrder = existing.DisplayOrder,
                IsActive = model.IsActive
            }, cancellationToken);

            TempData["SuccessMessage"] = "Subsidiary updated successfully.";
            return RedirectToAction(nameof(Index), "Subsidiaries", new { area = "Admin" });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
        {
            var deleted = await _subsidiaryCatalog.DeleteAsync(id, cancellationToken);
            if (deleted is not null)
            {
                FileStorage.DeleteFile(deleted.LogoPath);
            }

            TempData["SuccessMessage"] = "Subsidiary deleted successfully.";
            return RedirectToAction(nameof(Index), "Subsidiaries", new { area = "Admin" });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateSubsidiaryOrders([FromBody] List<int> orderedIds, CancellationToken cancellationToken)
        {
            if (orderedIds is null || orderedIds.Count == 0)
            {
                return BadRequest();
            }

            await _subsidiaryCatalog.UpdateOrdersAsync(orderedIds, cancellationToken);
            return Ok(new { success = true });
        }
    }
}
