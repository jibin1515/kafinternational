using Kafgroup.Application.Common;
using Kafgroup.Application.Services;
using Kafgroup.Domain.Entities;
using Kafgroup.Web.Areas.Admin.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Kafgroup.Web.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize]
    public class SmtpSettingsController : Controller
    {
        private readonly ISmtpSettingService _smtpSettingService;

        public SmtpSettingsController(ISmtpSettingService smtpSettingService)
        {
            _smtpSettingService = smtpSettingService;
        }

        [HttpGet]
        public async Task<IActionResult> Index(CancellationToken cancellationToken)
        {
            var existing = await _smtpSettingService.GetByPurposeAsync(SmtpPurposes.ContactUs, cancellationToken);

            var model = new SmtpSettingFormModel
            {
                PurposeKey = SmtpPurposes.ContactUs,
                SmtpHost = existing?.SmtpHost ?? string.Empty,
                Port = existing is not null && existing.Port > 0 ? existing.Port : 587,
                Username = existing?.Username ?? string.Empty,
                HasSavedPassword = !string.IsNullOrWhiteSpace(existing?.Password),
                FromName = existing?.FromName,
                FromEmail = existing?.FromEmail,
                NotificationRecipients = existing?.NotificationRecipients,
                EnableSsl = existing?.EnableSsl ?? true,
                IsActive = existing?.IsActive ?? true
            };

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Index(SmtpSettingFormModel model, CancellationToken cancellationToken)
        {
            var existing = await _smtpSettingService.GetByPurposeAsync(SmtpPurposes.ContactUs, cancellationToken);
            var hasSavedPassword = !string.IsNullOrWhiteSpace(existing?.Password);
            model.HasSavedPassword = hasSavedPassword;

            if (model.IsActive && !hasSavedPassword && string.IsNullOrWhiteSpace(model.Password))
            {
                ModelState.AddModelError(nameof(model.Password), "SMTP Password / App Password is required.");
            }

            if (!ModelState.IsValid)
            {
                return View(model);
            }

            await _smtpSettingService.SaveByPurposeAsync(new SmtpSetting
            {
                PurposeKey = SmtpPurposes.ContactUs,
                SmtpHost = model.SmtpHost.Trim(),
                Port = model.Port,
                Username = model.Username.Trim(),
                Password = string.IsNullOrWhiteSpace(model.Password) ? null : model.Password,
                FromName = model.FromName?.Trim(),
                FromEmail = string.IsNullOrWhiteSpace(model.FromEmail) ? model.Username.Trim() : model.FromEmail.Trim(),
                NotificationRecipients = model.NotificationRecipients?.Trim(),
                EnableSsl = model.EnableSsl,
                IsActive = model.IsActive
            }, cancellationToken);

            TempData["SuccessMessage"] = "Contact Us SMTP email settings saved successfully.";
            return RedirectToAction(nameof(Index), "SmtpSettings", new { area = "Admin" });
        }
    }
}
