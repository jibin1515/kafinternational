using Kafgroup.Application.Common;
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
    public class HomepageController : Controller
    {
        private readonly IHomepageService _homepageService;
        private readonly IFileStorageService _fileStorage;

        public HomepageController(IHomepageService homepageService, IFileStorageService fileStorage)
        {
            _homepageService = homepageService;
            _fileStorage = fileStorage;
        }

        [HttpGet]
        public async Task<IActionResult> Index(CancellationToken cancellationToken)
        {
            var dashboard = await _homepageService.GetAdminDashboardAsync(cancellationToken);
            return View(dashboard);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ToggleSection([FromBody] ToggleSectionRequest request, CancellationToken cancellationToken)
        {
            if (string.IsNullOrWhiteSpace(request.SectionKey))
            {
                return BadRequest("SectionKey is required.");
            }

            await _homepageService.ToggleSectionAsync(request.SectionKey, request.IsActive, cancellationToken);
            return Ok(new { success = true, sectionKey = request.SectionKey, isActive = request.IsActive });
        }

        #region Single-Record Homepage Sections

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SaveIntro(HomeIntroFormModel model, CancellationToken cancellationToken)
        {
            var existing = await _homepageService.GetSingleSectionAsync<HomeIntro>(cancellationToken);

            var iconPath = await ResolveFileAsync(model.IconFile, existing?.IconPath, model.RemoveIconImage, "home/intro", isVideoAllowed: false, cancellationToken);
            var logoPath = await ResolveFileAsync(model.LogoFile, existing?.LogoPath, model.RemoveLogoImage, "home/intro", isVideoAllowed: false, cancellationToken);
            var bgPath = await ResolveFileAsync(model.BackgroundImageFile, existing?.BackgroundImagePath, model.RemoveBackgroundImage, "home/intro", isVideoAllowed: false, cancellationToken);

            await _homepageService.SaveIntroAsync(new HomeIntro
            {
                IconPath = iconPath,
                IconAltText = model.IconAltText,
                LogoPath = logoPath,
                LogoAltText = model.LogoAltText,
                BackgroundImagePath = bgPath,
                Title = model.Title,
                TitleAr = model.TitleAr,
                IsActive = model.IsActive
            }, cancellationToken);

            TempData["SuccessMessage"] = "Intro highlight card updated successfully.";
            return RedirectToAdminHomepage("section-intro");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SaveAbout(HomeAboutFormModel model, CancellationToken cancellationToken)
        {
            var existing = await _homepageService.GetSingleSectionAsync<HomeAbout>(cancellationToken);

            var image1Path = await ResolveFileAsync(model.Image1File, existing?.Image1Path, model.RemoveImage1, "home/about", isVideoAllowed: false, cancellationToken);
            var image2Path = await ResolveFileAsync(model.Image2File, existing?.Image2Path, model.RemoveImage2, "home/about", isVideoAllowed: false, cancellationToken);
            var logoPath = await ResolveFileAsync(model.LogoFile, existing?.LogoPath, model.RemoveLogoImage, "home/about", isVideoAllowed: false, cancellationToken);

            await _homepageService.SaveAboutAsync(new HomeAbout
            {
                SectionLabel = model.SectionLabel,
                SectionLabelAr = model.SectionLabelAr,
                Title = model.Title,
                TitleAr = model.TitleAr,
                Description = model.Description,
                DescriptionAr = model.DescriptionAr,
                Image1Path = image1Path,
                Image1AltText = model.Image1AltText,
                Image2Path = image2Path,
                Image2AltText = model.Image2AltText,
                LogoPath = logoPath,
                LogoAltText = model.LogoAltText,
                ButtonText = model.ButtonText,
                ButtonTextAr = model.ButtonTextAr,
                ButtonLink = model.ButtonLink,
                IsActive = model.IsActive
            }, cancellationToken);

            TempData["SuccessMessage"] = "About section updated successfully.";
            return RedirectToAdminHomepage("section-about");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SaveServiceSection(HomeSectionHeaderFormModel model, CancellationToken cancellationToken)
        {
            await _homepageService.SaveServiceSectionAsync(new HomeService
            {
                SectionLabel = model.SectionLabel,
                SectionLabelAr = model.SectionLabelAr,
                Title = model.Title,
                TitleAr = model.TitleAr,
                IsActive = model.IsActive
            }, cancellationToken);

            TempData["SuccessMessage"] = "Services section header updated successfully.";
            return RedirectToAdminHomepage("section-services");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SaveProjectSection(HomeSectionHeaderFormModel model, CancellationToken cancellationToken)
        {
            await _homepageService.SaveProjectSectionAsync(new HomeProject
            {
                SectionLabel = model.SectionLabel,
                SectionLabelAr = model.SectionLabelAr,
                Title = model.Title,
                TitleAr = model.TitleAr,
                IsActive = model.IsActive
            }, cancellationToken);

            TempData["SuccessMessage"] = "Projects section header updated successfully.";
            return RedirectToAdminHomepage("section-projects");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SaveCallToAction(HomeCallToActionFormModel model, bool removeImage = false, CancellationToken cancellationToken = default)
        {
            var existing = await _homepageService.GetSingleSectionAsync<HomeCallToAction>(cancellationToken);
            var bgPath = await ResolveFileAsync(model.ImageFile, existing?.BackgroundImagePath, removeImage || model.RemoveImage, "home/cta", isVideoAllowed: false, cancellationToken);

            await _homepageService.SaveCallToActionAsync(new HomeCallToAction
            {
                BackgroundImagePath = bgPath,
                BackgroundImageAltText = model.BackgroundImageAltText,
                SubTitle = model.SubTitle,
                SubTitleAr = model.SubTitleAr,
                Title = model.Title,
                TitleAr = model.TitleAr,
                TitleHighlight = model.TitleHighlight,
                TitleHighlightAr = model.TitleHighlightAr,
                ButtonText = model.ButtonText,
                ButtonTextAr = model.ButtonTextAr,
                ButtonLink = model.ButtonLink,
                IsActive = model.IsActive
            }, cancellationToken);

            TempData["SuccessMessage"] = "Call To Action section updated successfully.";
            return RedirectToAdminHomepage("section-cta");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SaveNewsSection(HomeSectionHeaderFormModel model, CancellationToken cancellationToken)
        {
            await _homepageService.SaveNewsSectionAsync(new HomeNews
            {
                SectionLabel = model.SectionLabel,
                SectionLabelAr = model.SectionLabelAr,
                Title = model.Title,
                TitleAr = model.TitleAr,
                IsActive = model.IsActive
            }, cancellationToken);

            TempData["SuccessMessage"] = "News section header updated successfully.";
            return RedirectToAdminHomepage("section-news");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SaveClientsSection(HomeSectionHeaderFormModel model, CancellationToken cancellationToken)
        {
            await _homepageService.SaveClientsSectionAsync(new HomeClients
            {
                SectionLabel = model.SectionLabel,
                SectionLabelAr = model.SectionLabelAr,
                Title = model.Title,
                TitleAr = model.TitleAr,
                IsActive = model.IsActive
            }, cancellationToken);

            TempData["SuccessMessage"] = "Clients section header updated successfully.";
            return RedirectToAdminHomepage("section-clients");
        }

        #endregion

        #region Hero Banners (Ordered)

        [HttpGet]
        public IActionResult CreateBanner() => View(new HomeBannerFormModel());

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateBanner(HomeBannerFormModel model, bool removeImage = false, CancellationToken cancellationToken = default)
        {
            if (model.MediaFile is null || model.MediaFile.Length == 0 || removeImage)
            {
                ModelState.AddModelError(nameof(model.MediaFile), "Please upload a banner image or video.");
            }

            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var mediaPath = await SaveValidatedMediaAsync(model.MediaFile!, "home/banners", string.Equals(model.MediaType, "Video", StringComparison.OrdinalIgnoreCase), cancellationToken);
            if (mediaPath is null)
            {
                ModelState.AddModelError(nameof(model.MediaFile), "Invalid file format for selected media type.");
                return View(model);
            }

            await _homepageService.SaveOrderedItemAsync(new HomeBanner
            {
                Title = model.Title,
                TitleAr = model.TitleAr,
                SubTitle = model.SubTitle,
                SubTitleAr = model.SubTitleAr,
                Description = model.Description,
                DescriptionAr = model.DescriptionAr,
                ButtonText = model.ButtonText,
                ButtonTextAr = model.ButtonTextAr,
                ButtonLink = model.ButtonLink,
                MediaType = model.MediaType,
                MediaPath = mediaPath,
                MediaAltText = model.MediaAltText,
                IsActive = model.IsActive
            }, HomepageSections.Banner, cancellationToken);

            TempData["SuccessMessage"] = "Banner slide created successfully.";
            return RedirectToAdminHomepage("section-banners");
        }

        [HttpGet]
        public async Task<IActionResult> EditBanner(int id, CancellationToken cancellationToken)
        {
            var entity = await _homepageService.GetOrderedItemByIdAsync<HomeBanner>(id, cancellationToken);
            if (entity is null)
            {
                return NotFound();
            }

            return View(new HomeBannerFormModel
            {
                Id = entity.Id,
                Title = entity.Title,
                TitleAr = entity.TitleAr,
                SubTitle = entity.SubTitle,
                SubTitleAr = entity.SubTitleAr,
                Description = entity.Description,
                DescriptionAr = entity.DescriptionAr,
                ButtonText = entity.ButtonText,
                ButtonTextAr = entity.ButtonTextAr,
                ButtonLink = entity.ButtonLink,
                MediaType = entity.MediaType,
                MediaPath = entity.MediaPath,
                MediaAltText = entity.MediaAltText,
                DisplayOrder = entity.DisplayOrder,
                IsActive = entity.IsActive
            });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditBanner(HomeBannerFormModel model, bool removeImage = false, CancellationToken cancellationToken = default)
        {
            var existing = await _homepageService.GetOrderedItemByIdAsync<HomeBanner>(model.Id, cancellationToken);
            if (existing is null)
            {
                return NotFound();
            }

            var isVideo = string.Equals(model.MediaType, "Video", StringComparison.OrdinalIgnoreCase);
            string? resolvedMediaPath;

            if (model.MediaFile is not null && model.MediaFile.Length > 0)
            {
                resolvedMediaPath = await SaveValidatedMediaAsync(model.MediaFile, "home/banners", isVideo, cancellationToken);
                if (resolvedMediaPath is null)
                {
                    ModelState.AddModelError(nameof(model.MediaFile), "Invalid file format for selected media type.");
                    model.MediaPath = existing.MediaPath;
                    return View(model);
                }

                _fileStorage.DeleteFile(existing.MediaPath);
            }
            else if (removeImage)
            {
                _fileStorage.DeleteFile(existing.MediaPath);
                resolvedMediaPath = string.Empty;
            }
            else
            {
                resolvedMediaPath = existing.MediaPath;
            }

            if (!ModelState.IsValid)
            {
                model.MediaPath = resolvedMediaPath;
                return View(model);
            }

            await _homepageService.SaveOrderedItemAsync(new HomeBanner
            {
                Id = existing.Id,
                Title = model.Title,
                TitleAr = model.TitleAr,
                SubTitle = model.SubTitle,
                SubTitleAr = model.SubTitleAr,
                Description = model.Description,
                DescriptionAr = model.DescriptionAr,
                ButtonText = model.ButtonText,
                ButtonTextAr = model.ButtonTextAr,
                ButtonLink = model.ButtonLink,
                MediaType = model.MediaType,
                MediaPath = resolvedMediaPath,
                MediaAltText = model.MediaAltText,
                DisplayOrder = existing.DisplayOrder,
                IsActive = model.IsActive
            }, HomepageSections.Banner, cancellationToken);

            TempData["SuccessMessage"] = "Banner slide updated successfully.";
            return RedirectToAdminHomepage("section-banners");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteBanner(int id, CancellationToken cancellationToken)
        {
            var deleted = await _homepageService.DeleteOrderedItemAsync<HomeBanner>(id, cancellationToken);
            if (deleted is not null)
            {
                _fileStorage.DeleteFile(deleted.MediaPath);
            }

            TempData["SuccessMessage"] = "Banner slide deleted successfully.";
            return RedirectToAdminHomepage("section-banners");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public Task<IActionResult> UpdateBannerOrders([FromBody] List<int> orderedIds, CancellationToken cancellationToken) =>
            UpdateOrdersCoreAsync<HomeBanner>(orderedIds, cancellationToken);

        #endregion

        #region Intro Feature Cards (Ordered)

        [HttpGet]
        public IActionResult CreateIntroFeature() => View(new HomeIntroFeatureFormModel());

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateIntroFeature(HomeIntroFeatureFormModel model, bool removeImage = false, CancellationToken cancellationToken = default)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var iconPath = await ResolveFileAsync(model.ImageFile, null, removeImage, "home/intro-features", isVideoAllowed: false, cancellationToken);

            await _homepageService.SaveOrderedItemAsync(new HomeIntroFeature
            {
                IconPath = iconPath,
                IconAltText = model.IconAltText,
                Title = model.Title,
                TitleAr = model.TitleAr,
                Description = model.Description,
                DescriptionAr = model.DescriptionAr,
                IsActive = model.IsActive
            }, HomepageSections.IntroFeatures, cancellationToken);

            TempData["SuccessMessage"] = "Feature card created successfully.";
            return RedirectToAdminHomepage("section-intro-features");
        }

        [HttpGet]
        public async Task<IActionResult> EditIntroFeature(int id, CancellationToken cancellationToken)
        {
            var entity = await _homepageService.GetOrderedItemByIdAsync<HomeIntroFeature>(id, cancellationToken);
            if (entity is null)
            {
                return NotFound();
            }

            return View(new HomeIntroFeatureFormModel
            {
                Id = entity.Id,
                IconPath = entity.IconPath,
                IconAltText = entity.IconAltText,
                Title = entity.Title ?? string.Empty,
                TitleAr = entity.TitleAr,
                Description = entity.Description,
                DescriptionAr = entity.DescriptionAr,
                DisplayOrder = entity.DisplayOrder,
                IsActive = entity.IsActive
            });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditIntroFeature(HomeIntroFeatureFormModel model, bool removeImage = false, CancellationToken cancellationToken = default)
        {
            var existing = await _homepageService.GetOrderedItemByIdAsync<HomeIntroFeature>(model.Id, cancellationToken);
            if (existing is null)
            {
                return NotFound();
            }

            if (!ModelState.IsValid)
            {
                model.IconPath = existing.IconPath;
                return View(model);
            }

            var iconPath = await ResolveFileAsync(model.ImageFile, existing.IconPath, removeImage || model.RemoveImage, "home/intro-features", isVideoAllowed: false, cancellationToken);

            await _homepageService.SaveOrderedItemAsync(new HomeIntroFeature
            {
                Id = existing.Id,
                IconPath = iconPath,
                IconAltText = model.IconAltText,
                Title = model.Title,
                TitleAr = model.TitleAr,
                Description = model.Description,
                DescriptionAr = model.DescriptionAr,
                DisplayOrder = existing.DisplayOrder,
                IsActive = model.IsActive
            }, HomepageSections.IntroFeatures, cancellationToken);

            TempData["SuccessMessage"] = "Feature card updated successfully.";
            return RedirectToAdminHomepage("section-intro-features");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteIntroFeature(int id, CancellationToken cancellationToken)
        {
            var deleted = await _homepageService.DeleteOrderedItemAsync<HomeIntroFeature>(id, cancellationToken);
            if (deleted is not null)
            {
                _fileStorage.DeleteFile(deleted.IconPath);
            }

            TempData["SuccessMessage"] = "Feature card deleted successfully.";
            return RedirectToAdminHomepage("section-intro-features");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public Task<IActionResult> UpdateIntroFeatureOrders([FromBody] List<int> orderedIds, CancellationToken cancellationToken) =>
            UpdateOrdersCoreAsync<HomeIntroFeature>(orderedIds, cancellationToken);

        #endregion

        #region Counters (Ordered)

        [HttpGet]
        public IActionResult CreateCounter() => View(new HomeCounterFormModel());

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateCounter(HomeCounterFormModel model, CancellationToken cancellationToken)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            await _homepageService.SaveOrderedItemAsync(new HomeCounter
            {
                Value = model.Value,
                Suffix = model.Suffix,
                SuffixAr = model.SuffixAr,
                Label = model.Label,
                LabelAr = model.LabelAr,
                IsActive = model.IsActive
            }, HomepageSections.Counters, cancellationToken);

            TempData["SuccessMessage"] = "Counter created successfully.";
            return RedirectToAdminHomepage("section-counters");
        }

        [HttpGet]
        public async Task<IActionResult> EditCounter(int id, CancellationToken cancellationToken)
        {
            var entity = await _homepageService.GetOrderedItemByIdAsync<HomeCounter>(id, cancellationToken);
            if (entity is null)
            {
                return NotFound();
            }

            return View(new HomeCounterFormModel
            {
                Id = entity.Id,
                Value = entity.Value ?? string.Empty,
                Suffix = entity.Suffix,
                SuffixAr = entity.SuffixAr,
                Label = entity.Label ?? string.Empty,
                LabelAr = entity.LabelAr,
                DisplayOrder = entity.DisplayOrder,
                IsActive = entity.IsActive
            });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditCounter(HomeCounterFormModel model, CancellationToken cancellationToken)
        {
            var existing = await _homepageService.GetOrderedItemByIdAsync<HomeCounter>(model.Id, cancellationToken);
            if (existing is null)
            {
                return NotFound();
            }

            if (!ModelState.IsValid)
            {
                return View(model);
            }

            await _homepageService.SaveOrderedItemAsync(new HomeCounter
            {
                Id = existing.Id,
                Value = model.Value,
                Suffix = model.Suffix,
                SuffixAr = model.SuffixAr,
                Label = model.Label,
                LabelAr = model.LabelAr,
                DisplayOrder = existing.DisplayOrder,
                IsActive = model.IsActive
            }, HomepageSections.Counters, cancellationToken);

            TempData["SuccessMessage"] = "Counter updated successfully.";
            return RedirectToAdminHomepage("section-counters");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteCounter(int id, CancellationToken cancellationToken)
        {
            await _homepageService.DeleteOrderedItemAsync<HomeCounter>(id, cancellationToken);
            TempData["SuccessMessage"] = "Counter deleted successfully.";
            return RedirectToAdminHomepage("section-counters");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public Task<IActionResult> UpdateCounterOrders([FromBody] List<int> orderedIds, CancellationToken cancellationToken) =>
            UpdateOrdersCoreAsync<HomeCounter>(orderedIds, cancellationToken);

        #endregion

        #region Certifications (Ordered)

        [HttpGet]
        public IActionResult CreateCertification() => View(new HomeCertificationFormModel());

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateCertification(HomeCertificationFormModel model, bool removeImage = false, CancellationToken cancellationToken = default)
        {
            if (model.ImageFile is null || model.ImageFile.Length == 0 || removeImage)
            {
                ModelState.AddModelError(nameof(model.ImageFile), "Please upload a certificate image.");
            }

            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var imagePath = await ResolveFileAsync(model.ImageFile, null, false, "home/certifications", isVideoAllowed: false, cancellationToken);
            if (string.IsNullOrEmpty(imagePath))
            {
                ModelState.AddModelError(nameof(model.ImageFile), "Invalid certificate image format.");
                return View(model);
            }

            await _homepageService.SaveOrderedItemAsync(new HomeCertifications
            {
                Title = model.Title,
                TitleAr = model.TitleAr,
                ImagePath = imagePath,
                AltText = model.AltText,
                IsActive = model.IsActive
            }, HomepageSections.Certifications, cancellationToken);

            TempData["SuccessMessage"] = "Certificate created successfully.";
            return RedirectToAdminHomepage("section-certifications");
        }

        [HttpGet]
        public async Task<IActionResult> EditCertification(int id, CancellationToken cancellationToken)
        {
            var entity = await _homepageService.GetOrderedItemByIdAsync<HomeCertifications>(id, cancellationToken);
            if (entity is null)
            {
                return NotFound();
            }

            return View(new HomeCertificationFormModel
            {
                Id = entity.Id,
                Title = entity.Title,
                TitleAr = entity.TitleAr,
                ImagePath = entity.ImagePath,
                AltText = entity.AltText,
                DisplayOrder = entity.DisplayOrder,
                IsActive = entity.IsActive
            });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditCertification(HomeCertificationFormModel model, bool removeImage = false, CancellationToken cancellationToken = default)
        {
            var existing = await _homepageService.GetOrderedItemByIdAsync<HomeCertifications>(model.Id, cancellationToken);
            if (existing is null)
            {
                return NotFound();
            }

            if (!ModelState.IsValid)
            {
                model.ImagePath = existing.ImagePath;
                return View(model);
            }

            var imagePath = await ResolveFileAsync(model.ImageFile, existing.ImagePath, removeImage || model.RemoveImage, "home/certifications", isVideoAllowed: false, cancellationToken)
                ?? string.Empty;

            await _homepageService.SaveOrderedItemAsync(new HomeCertifications
            {
                Id = existing.Id,
                Title = model.Title,
                TitleAr = model.TitleAr,
                ImagePath = imagePath,
                AltText = model.AltText,
                DisplayOrder = existing.DisplayOrder,
                IsActive = model.IsActive
            }, HomepageSections.Certifications, cancellationToken);

            TempData["SuccessMessage"] = "Certificate updated successfully.";
            return RedirectToAdminHomepage("section-certifications");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteCertification(int id, CancellationToken cancellationToken)
        {
            var deleted = await _homepageService.DeleteOrderedItemAsync<HomeCertifications>(id, cancellationToken);
            if (deleted is not null)
            {
                _fileStorage.DeleteFile(deleted.ImagePath);
            }

            TempData["SuccessMessage"] = "Certificate deleted successfully.";
            return RedirectToAdminHomepage("section-certifications");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public Task<IActionResult> UpdateCertificationOrders([FromBody] List<int> orderedIds, CancellationToken cancellationToken) =>
            UpdateOrdersCoreAsync<HomeCertifications>(orderedIds, cancellationToken);

        #endregion

        #region Shared Helpers

        private IActionResult RedirectToAdminHomepage(string fragment) =>
            RedirectToAction(nameof(Index), "Homepage", new { area = "Admin" }, fragment);

        private async Task<IActionResult> UpdateOrdersCoreAsync<T>(List<int> orderedIds, CancellationToken cancellationToken) where T : BaseEntity, IOrderedEntity
        {
            if (orderedIds is null || orderedIds.Count == 0)
            {
                return BadRequest();
            }

            await _homepageService.UpdateDisplayOrdersAsync<T>(orderedIds, cancellationToken);
            return Ok(new { success = true });
        }

        private async Task<string?> ResolveFileAsync(
            IFormFile? uploadedFile,
            string? existingPath,
            bool removeFlag,
            string folder,
            bool isVideoAllowed,
            CancellationToken cancellationToken)
        {
            if (uploadedFile is not null && uploadedFile.Length > 0)
            {
                var savedPath = await SaveValidatedMediaAsync(uploadedFile, folder, isVideoAllowed, cancellationToken);
                if (savedPath is not null)
                {
                    _fileStorage.DeleteFile(existingPath);
                    return savedPath;
                }

                return existingPath;
            }

            if (removeFlag)
            {
                _fileStorage.DeleteFile(existingPath);
                return null;
            }

            return existingPath;
        }

        private async Task<string?> SaveValidatedMediaAsync(IFormFile file, string folder, bool allowVideo, CancellationToken cancellationToken)
        {
            var isValid = allowVideo
                ? _fileStorage.IsAllowedVideo(file.FileName) || _fileStorage.IsAllowedImage(file.FileName)
                : _fileStorage.IsAllowedImage(file.FileName);

            if (!isValid)
            {
                return null;
            }

            await using var stream = file.OpenReadStream();
            return await _fileStorage.SaveFileAsync(stream, file.FileName, folder, cancellationToken);
        }

        #endregion
    }
}
