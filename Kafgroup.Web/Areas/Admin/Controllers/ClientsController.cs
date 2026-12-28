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
    public class ClientsController : AdminControllerBase
    {
        private readonly IClientCatalogService _clientCatalog;

        public ClientsController(IClientCatalogService clientCatalog, IFileStorageService fileStorage)
            : base(fileStorage)
        {
            _clientCatalog = clientCatalog;
        }

        [HttpGet]
        public async Task<IActionResult> Index(CancellationToken cancellationToken)
        {
            var model = await _clientCatalog.GetAdminIndexAsync(cancellationToken);
            return View(model);
        }

        [HttpGet]
        public IActionResult Create(string? type = null) => View(new ClientFormModel
        {
            Type = string.IsNullOrWhiteSpace(type) ? ClientGroups.Partner : ClientGroups.Normalize(type)
        });

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(ClientFormModel model, bool removeImage = false, CancellationToken cancellationToken = default)
        {
            var files = new List<IFormFile>();
            if (model.ImageFiles is { Count: > 0 })
            {
                files.AddRange(model.ImageFiles.Where(f => f is not null && f.Length > 0));
            }
            if (files.Count == 0 && model.ImageFile is not null && model.ImageFile.Length > 0 && !removeImage && !model.RemoveImage)
            {
                files.Add(model.ImageFile);
            }

            if (files.Count == 0)
            {
                ModelState.AddModelError(nameof(model.ImageFile), "Please select at least one logo image.");
            }
            else if (files.Any(f => !FileStorage.IsAllowedImage(f.FileName)))
            {
                ModelState.AddModelError(nameof(model.ImageFile), "All selected files must be valid image files.");
            }

            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var savedCount = 0;
            foreach (var file in files)
            {
                var logoPath = await ResolveImageFileAsync(file, null, false, "clients", cancellationToken);
                if (string.IsNullOrWhiteSpace(logoPath))
                {
                    continue;
                }

                await _clientCatalog.SaveAsync(new Client
                {
                    Type = ClientGroups.Normalize(model.Type),
                    Name = string.Empty,
                    NameAr = null,
                    LogoPath = logoPath,
                    LogoAltText = model.LogoAltText?.Trim(),
                    WebsiteUrl = null,
                    ShowOnHome = true,
                    IsActive = model.IsActive
                }, cancellationToken);

                savedCount++;
            }

            if (savedCount == 0)
            {
                ModelState.AddModelError(nameof(model.ImageFile), "Please upload valid logo image file(s).");
                return View(model);
            }

            TempData["SuccessMessage"] = savedCount == 1
                ? "Logo added successfully."
                : $"{savedCount} logos added successfully.";
            return RedirectToAction(nameof(Index), "Clients", new { area = "Admin" });
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id, CancellationToken cancellationToken)
        {
            var entity = await _clientCatalog.GetByIdAsync(id, cancellationToken);
            if (entity is null)
            {
                return NotFound();
            }

            return View(new ClientFormModel
            {
                Id = entity.Id,
                Type = ClientGroups.Normalize(entity.Type),
                LogoPath = entity.LogoPath,
                LogoAltText = entity.LogoAltText,
                DisplayOrder = entity.DisplayOrder,
                IsActive = entity.IsActive
            });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(ClientFormModel model, bool removeImage = false, CancellationToken cancellationToken = default)
        {
            var existing = await _clientCatalog.GetByIdAsync(model.Id, cancellationToken);
            if (existing is null)
            {
                return NotFound();
            }

            var hasNewFile = model.ImageFile is not null && model.ImageFile.Length > 0;
            if ((removeImage || model.RemoveImage) && !hasNewFile)
            {
                ModelState.AddModelError(nameof(model.ImageFile), "A logo image is required. Upload a new logo before saving.");
            }
            else if (hasNewFile && !FileStorage.IsAllowedImage(model.ImageFile!.FileName))
            {
                ModelState.AddModelError(nameof(model.ImageFile), "Please upload a valid image file.");
            }

            if (!ModelState.IsValid)
            {
                model.LogoPath = existing.LogoPath;
                return View(model);
            }

            var logoPath = await ResolveImageFileAsync(model.ImageFile, existing.LogoPath, removeImage || model.RemoveImage, "clients", cancellationToken);

            await _clientCatalog.SaveAsync(new Client
            {
                Id = existing.Id,
                Type = ClientGroups.Normalize(model.Type),
                Name = existing.Name ?? string.Empty,
                NameAr = existing.NameAr,
                LogoPath = logoPath ?? existing.LogoPath,
                LogoAltText = model.LogoAltText?.Trim(),
                WebsiteUrl = existing.WebsiteUrl,
                ShowOnHome = existing.ShowOnHome,
                DisplayOrder = existing.DisplayOrder,
                IsActive = model.IsActive
            }, cancellationToken);

            TempData["SuccessMessage"] = "Logo updated successfully.";
            return RedirectToAction(nameof(Index), "Clients", new { area = "Admin" });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
        {
            var deleted = await _clientCatalog.DeleteAsync(id, cancellationToken);
            if (deleted is not null)
            {
                FileStorage.DeleteFile(deleted.LogoPath);
            }

            TempData["SuccessMessage"] = "Logo deleted successfully.";
            return RedirectToAction(nameof(Index), "Clients", new { area = "Admin" });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteSelected([FromForm] List<int> selectedIds, CancellationToken cancellationToken)
        {
            if (selectedIds is null || selectedIds.Count == 0)
            {
                TempData["ErrorMessage"] = "Please select at least one logo to delete.";
                return RedirectToAction(nameof(Index), "Clients", new { area = "Admin" });
            }

            var deletedItems = await _clientCatalog.DeleteManyAsync(selectedIds, cancellationToken);
            foreach (var item in deletedItems)
            {
                FileStorage.DeleteFile(item.LogoPath);
            }

            TempData["SuccessMessage"] = deletedItems.Count == 1
                ? "1 logo deleted successfully."
                : $"{deletedItems.Count} logos deleted successfully.";
            return RedirectToAction(nameof(Index), "Clients", new { area = "Admin" });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateClientOrders([FromBody] List<int> orderedIds, CancellationToken cancellationToken)
        {
            if (orderedIds is null || orderedIds.Count == 0)
            {
                return BadRequest();
            }

            await _clientCatalog.UpdateOrdersAsync(orderedIds, cancellationToken);
            return Ok(new { success = true });
        }
    }
}
