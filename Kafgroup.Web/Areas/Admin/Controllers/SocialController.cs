using Kafgroup.Application.DTOs.Social;
using Kafgroup.Application.Interfaces;
using Kafgroup.Domain.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Kafgroup.Web.Areas.Admin.Controllers
{
    [Authorize]
    [Area("Admin")]
    public class SocialController : Controller
    {
        private readonly ISocialService _social;
        private readonly ILogger<SocialController> _log;

        public SocialController(ISocialService social, ILogger<SocialController> log)
        {
            _social = social;
            _log = log;
        }

        [HttpGet("/admin/social")]
        public async Task<IActionResult> Index(string? section)
        {
            var sections = await _social.GetSectionsSummaryAsync();
            var activeSection = sections.Any(s => string.Equals(s.Name, section, StringComparison.OrdinalIgnoreCase))
                ? section!
                : sections.FirstOrDefault().Name ?? "Main pages";

            var pages = await _social.GetPagesAsync(activeSection);
            var settings = await _social.GetSettingsAsync();

            ViewBag.Sections = sections;
            ViewBag.Section = activeSection;
            ViewBag.DefaultImage = settings.GetValueOrDefault(SocialSetting.OgDefaultImage, string.Empty);
            ViewBag.FacebookReady = await _social.IsFacebookConfiguredAsync();

            return View(pages);
        }

        [HttpPost("/admin/social/save")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Save([FromBody] SocialSaveRequest request)
        {
            if (string.IsNullOrWhiteSpace(request.Path))
            {
                return BadRequest(new { error = "Page path is required." });
            }

            try
            {
                var error = await _social.SaveAsync(request);
                return error == null ? Json(new { ok = true }) : BadRequest(new { error });
            }
            catch (Exception ex)
            {
                _log.LogError(ex, "Could not save social preview for {Path}", request.Path);
                return BadRequest(new { error = "Could not save social preview. Please try again." });
            }
        }

        [HttpPost("/admin/social/image")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Image(string? path, IFormFile? file)
        {
            if (string.IsNullOrWhiteSpace(path))
            {
                return BadRequest(new { errors = new[] { "Target page path is required." } });
            }

            if (file == null || file.Length == 0)
            {
                return BadRequest(new { errors = new[] { "Please select an image first." } });
            }

            try
            {
                await using var stream = file.OpenReadStream();
                var saved = await _social.SaveImageAsync(path, stream, file.Length, file.FileName);
                return Json(new { ok = true, url = saved.Url, width = saved.Width, height = saved.Height, warnings = saved.Warnings });
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { errors = new[] { ex.Message } });
            }
            catch (Exception ex)
            {
                _log.LogError(ex, "Social preview image upload failed for {Path}", path);
                return BadRequest(new { errors = new[] { "An error occurred during upload. Please try again." } });
            }
        }

        [HttpPost("/admin/social/image/remove")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> RemoveImage([FromBody] SocialPathRequest request)
        {
            if (string.IsNullOrWhiteSpace(request.Path))
            {
                return BadRequest(new { error = "Target path is required." });
            }

            try
            {
                await _social.RemoveImageAsync(request.Path);
                return Json(new { ok = true });
            }
            catch (Exception ex)
            {
                _log.LogError(ex, "Failed to remove social image for {Path}", request.Path);
                return BadRequest(new { error = "Failed to remove image. Please try again." });
            }
        }

        [HttpPost("/admin/social/reset")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Reset([FromBody] SocialPathRequest request)
        {
            if (string.IsNullOrWhiteSpace(request.Path))
            {
                return BadRequest(new { error = "Target path is required." });
            }

            try
            {
                await _social.ResetAsync(request.Path);
                return Json(new { ok = true });
            }
            catch (Exception ex)
            {
                _log.LogError(ex, "Failed to reset social preview for {Path}", request.Path);
                return BadRequest(new { error = "Failed to reset social preview. Please try again." });
            }
        }

        [HttpPost("/admin/social/refresh")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Refresh([FromBody] SocialPathRequest request)
        {
            var baseUrl = Request.Host.Host.Contains("localhost", StringComparison.OrdinalIgnoreCase)
                ? null
                : $"{Request.Scheme}://{Request.Host}";
            var message = await _social.RefreshFacebookAsync(request.Path ?? "/", baseUrl);
            return Json(new { message });
        }

        [HttpGet("/admin/social/settings")]
        [HttpGet("/admin/social/defaults")]
        public async Task<IActionResult> Settings()
        {
            var settings = await _social.GetSettingsAsync();
            ViewBag.HasSecret = !string.IsNullOrWhiteSpace(settings.GetValueOrDefault(SocialSetting.FacebookAppSecret));
            return View(settings);
        }

        [HttpPost("/admin/social/settings")]
        [HttpPost("/admin/social/defaults")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Settings(string? siteName, string? twitter, string? appId, string? appSecret)
        {
            var error = await _social.SaveSettingsAsync(siteName, twitter, appId, appSecret);
            if (error == null)
            {
                TempData["SuccessMessage"] = "Defaults and platform settings saved successfully.";
            }
            else
            {
                TempData["ErrorMessage"] = error;
            }

            return RedirectToAction(nameof(Settings));
        }
    }
}
