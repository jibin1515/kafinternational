using Kafgroup.Application.Common;
using Kafgroup.Application.Interfaces;
using Kafgroup.Application.Services;
using Kafgroup.Domain.Entities;
using Kafgroup.Web.Areas.Admin.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;

namespace Kafgroup.Web.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize]
    public class ContactController : AdminControllerBase
    {
        private readonly IContactService _contactService;
        private readonly ISmtpSettingService _smtpSettingService;
        private readonly RecaptchaOptions _recaptchaOptions;
        private readonly EmailSettingsOptions _emailOptions;

        public ContactController(
            IContactService contactService,
            ISmtpSettingService smtpSettingService,
            IFileStorageService fileStorage,
            IOptions<RecaptchaOptions> recaptchaOptions,
            IOptions<EmailSettingsOptions> emailOptions)
            : base(fileStorage)
        {
            _contactService = contactService;
            _smtpSettingService = smtpSettingService;
            _recaptchaOptions = recaptchaOptions.Value;
            _emailOptions = emailOptions.Value;
        }

        [HttpGet]
        public async Task<IActionResult> Index(CancellationToken cancellationToken)
        {
            var data = await _contactService.GetAdminIndexAsync(cancellationToken);
            var smtp = await _smtpSettingService.GetByPurposeAsync(SmtpPurposes.ContactUs, cancellationToken);
            return View(BuildPageViewModel(data, MapSettingsToForm(data.Settings), smtp));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SaveSettings(ContactSettingFormModel form, CancellationToken cancellationToken)
        {
            if (!ModelState.IsValid)
            {
                var data = await _contactService.GetAdminIndexAsync(cancellationToken);
                var smtp = await _smtpSettingService.GetByPurposeAsync(SmtpPurposes.ContactUs, cancellationToken);
                var existing = data.Settings;
                form.CallImagePath = existing?.CallImagePath;
                form.EmailImagePath = existing?.EmailImagePath;
                form.AddressImagePath = existing?.AddressImagePath;
                form.FormBackgroundImagePath = existing?.FormBackgroundImagePath;
                form.FormSubTitle = existing?.FormSubTitle;
                form.FormSubTitleAr = existing?.FormSubTitleAr;
                form.FormTitle = existing?.FormTitle;
                form.FormTitleAr = existing?.FormTitleAr;
                form.FormBackgroundImageAltText = existing?.FormBackgroundImageAltText;
                form.MapEmbedUrl = existing?.MapEmbedUrl;

                return View("Index", BuildPageViewModel(data, form, smtp));
            }

            var current = await _contactService.GetSiteSettingsAsync(cancellationToken);
            var callImg = await ResolveImageFileAsync(form.CallImageFile, current?.CallImagePath, form.RemoveCallImage, "contact/cards", cancellationToken);
            var emailImg = await ResolveImageFileAsync(form.EmailImageFile, current?.EmailImagePath, form.RemoveEmailImage, "contact/cards", cancellationToken);
            var addressImg = await ResolveImageFileAsync(form.AddressImageFile, current?.AddressImagePath, form.RemoveAddressImage, "contact/cards", cancellationToken);

            await _contactService.SaveSettingsAsync(new ContactSetting
            {
                CallTitle = form.CallTitle?.Trim(),
                CallTitleAr = form.CallTitleAr?.Trim(),
                Phone1 = form.Phone1?.Trim(),
                Phone2 = form.Phone2?.Trim(),
                CallImagePath = callImg,
                CallImageAltText = form.CallImageAltText?.Trim(),
                EmailTitle = form.EmailTitle?.Trim(),
                EmailTitleAr = form.EmailTitleAr?.Trim(),
                Email1 = form.Email1?.Trim(),
                Email2 = form.Email2?.Trim(),
                GetInTouchText = form.GetInTouchText?.Trim(),
                GetInTouchTextAr = form.GetInTouchTextAr?.Trim(),
                EmailImagePath = emailImg,
                EmailImageAltText = form.EmailImageAltText?.Trim(),
                AddressTitle = form.AddressTitle?.Trim(),
                AddressTitleAr = form.AddressTitleAr?.Trim(),
                Address = form.Address?.Trim(),
                AddressAr = form.AddressAr?.Trim(),
                AddressImagePath = addressImg,
                AddressImageAltText = form.AddressImageAltText?.Trim(),
                FormSubTitle = current?.FormSubTitle,
                FormSubTitleAr = current?.FormSubTitleAr,
                FormTitle = current?.FormTitle,
                FormTitleAr = current?.FormTitleAr,
                FormBackgroundImagePath = current?.FormBackgroundImagePath,
                FormBackgroundImageAltText = current?.FormBackgroundImageAltText,
                MapEmbedUrl = current?.MapEmbedUrl,
                FooterTagline = form.FooterTagline?.Trim(),
                FooterTaglineAr = form.FooterTaglineAr?.Trim(),
                CopyrightText = form.CopyrightText?.Trim(),
                CopyrightTextAr = form.CopyrightTextAr?.Trim(),
                SideMenuDescription = form.SideMenuDescription?.Trim(),
                SideMenuDescriptionAr = form.SideMenuDescriptionAr?.Trim(),
                IsActive = form.IsActive
            }, cancellationToken);

            TempData["SuccessMessage"] = "Contact info and Footer settings saved successfully.";
            return RedirectToAction(nameof(Index), "Contact", new { area = "Admin" });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SaveFormAndMapSettings(ContactFormMapFormModel form, CancellationToken cancellationToken)
        {
            var current = await _contactService.GetSiteSettingsAsync(cancellationToken);
            if (!ModelState.IsValid)
            {
                var data = await _contactService.GetAdminIndexAsync(cancellationToken);
                var smtp = await _smtpSettingService.GetByPurposeAsync(SmtpPurposes.ContactUs, cancellationToken);
                var pageForm = MapSettingsToForm(data.Settings);
                pageForm.FormSubTitle = form.FormSubTitle;
                pageForm.FormSubTitleAr = form.FormSubTitleAr;
                pageForm.FormTitle = form.FormTitle;
                pageForm.FormTitleAr = form.FormTitleAr;
                pageForm.FormBackgroundImageAltText = form.FormBackgroundImageAltText;
                pageForm.MapEmbedUrl = form.MapEmbedUrl;
                return View("Index", BuildPageViewModel(data, pageForm, smtp));
            }

            var formBgImg = await ResolveImageFileAsync(form.FormBackgroundImageFile, current?.FormBackgroundImagePath, form.RemoveFormBackgroundImage, "contact/form", cancellationToken);

            await _contactService.SaveSettingsAsync(new ContactSetting
            {
                CallTitle = current?.CallTitle,
                CallTitleAr = current?.CallTitleAr,
                Phone1 = current?.Phone1,
                Phone2 = current?.Phone2,
                CallImagePath = current?.CallImagePath,
                CallImageAltText = current?.CallImageAltText,
                EmailTitle = current?.EmailTitle,
                EmailTitleAr = current?.EmailTitleAr,
                Email1 = current?.Email1,
                Email2 = current?.Email2,
                GetInTouchText = current?.GetInTouchText,
                GetInTouchTextAr = current?.GetInTouchTextAr,
                EmailImagePath = current?.EmailImagePath,
                EmailImageAltText = current?.EmailImageAltText,
                AddressTitle = current?.AddressTitle,
                AddressTitleAr = current?.AddressTitleAr,
                Address = current?.Address,
                AddressAr = current?.AddressAr,
                AddressImagePath = current?.AddressImagePath,
                AddressImageAltText = current?.AddressImageAltText,
                FormSubTitle = form.FormSubTitle?.Trim(),
                FormSubTitleAr = form.FormSubTitleAr?.Trim(),
                FormTitle = form.FormTitle?.Trim(),
                FormTitleAr = form.FormTitleAr?.Trim(),
                FormBackgroundImagePath = formBgImg,
                FormBackgroundImageAltText = form.FormBackgroundImageAltText?.Trim(),
                MapEmbedUrl = form.MapEmbedUrl?.Trim(),
                FooterTagline = current?.FooterTagline,
                FooterTaglineAr = current?.FooterTaglineAr,
                CopyrightText = current?.CopyrightText,
                CopyrightTextAr = current?.CopyrightTextAr,
                SideMenuDescription = current?.SideMenuDescription,
                SideMenuDescriptionAr = current?.SideMenuDescriptionAr,
                IsActive = current?.IsActive ?? true
            }, cancellationToken);

            TempData["SuccessMessage"] = "Contact form section & map settings saved successfully.";
            return RedirectToAction(nameof(Index), "Contact", new { area = "Admin" });
        }

        [HttpGet]
        public async Task<IActionResult> Inquiry(int id, CancellationToken cancellationToken)
        {
            var entity = await _contactService.GetInquiryByIdAsync(id, cancellationToken);
            if (entity is null)
            {
                return NotFound();
            }

            await _contactService.MarkInquiryReadAsync(id, cancellationToken);
            return View(entity);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteInquiry(int id, CancellationToken cancellationToken)
        {
            await _contactService.DeleteInquiryAsync(id, cancellationToken);
            TempData["SuccessMessage"] = "Inquiry deleted successfully.";
            return RedirectToAction(nameof(Index), "Contact", new { area = "Admin" });
        }

        #region Enquiry Dropdown Subjects CRUD

        [HttpGet]
        public IActionResult CreateSubject() => View(new ContactSubjectFormModel());

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateSubject(ContactSubjectFormModel model, CancellationToken cancellationToken)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            await _contactService.SaveSubjectAsync(new ContactSubject
            {
                Title = model.Title,
                TitleAr = model.TitleAr,
                IsActive = model.IsActive
            }, cancellationToken);

            TempData["SuccessMessage"] = "Enquiry subject added successfully.";
            return RedirectToAction(nameof(Index), "Contact", new { area = "Admin" });
        }

        [HttpGet]
        public async Task<IActionResult> EditSubject(int id, CancellationToken cancellationToken)
        {
            var entity = await _contactService.GetSubjectByIdAsync(id, cancellationToken);
            if (entity is null)
            {
                return NotFound();
            }

            return View(new ContactSubjectFormModel
            {
                Id = entity.Id,
                Title = entity.Title,
                TitleAr = entity.TitleAr,
                DisplayOrder = entity.DisplayOrder,
                IsActive = entity.IsActive
            });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditSubject(ContactSubjectFormModel model, CancellationToken cancellationToken)
        {
            var existing = await _contactService.GetSubjectByIdAsync(model.Id, cancellationToken);
            if (existing is null)
            {
                return NotFound();
            }

            if (!ModelState.IsValid)
            {
                return View(model);
            }

            await _contactService.SaveSubjectAsync(new ContactSubject
            {
                Id = existing.Id,
                Title = model.Title,
                TitleAr = model.TitleAr,
                DisplayOrder = existing.DisplayOrder,
                IsActive = model.IsActive
            }, cancellationToken);

            TempData["SuccessMessage"] = "Enquiry subject updated successfully.";
            return RedirectToAction(nameof(Index), "Contact", new { area = "Admin" });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteSubject(int id, CancellationToken cancellationToken)
        {
            await _contactService.DeleteSubjectAsync(id, cancellationToken);
            TempData["SuccessMessage"] = "Enquiry subject deleted successfully.";
            return RedirectToAction(nameof(Index), "Contact", new { area = "Admin" });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateSubjectOrders([FromBody] List<int> orderedIds, CancellationToken cancellationToken)
        {
            if (orderedIds is null || orderedIds.Count == 0)
            {
                return BadRequest();
            }

            await _contactService.UpdateSubjectOrdersAsync(orderedIds, cancellationToken);
            return Ok(new { success = true });
        }

        #endregion

        #region Social Media Links CRUD

        [HttpGet]
        public IActionResult CreateSocialLink() => View(new SocialMediaLinkFormModel());

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateSocialLink(SocialMediaLinkFormModel model, CancellationToken cancellationToken)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            await _contactService.SaveSocialLinkAsync(new SocialMediaLink
            {
                Name = model.Name,
                Url = model.Url,
                IsActive = model.IsActive
            }, cancellationToken);

            TempData["SuccessMessage"] = "Social media link added successfully.";
            return RedirectToAction(nameof(Index), "Contact", new { area = "Admin" });
        }

        [HttpGet]
        public async Task<IActionResult> EditSocialLink(int id, CancellationToken cancellationToken)
        {
            var entity = await _contactService.GetSocialLinkByIdAsync(id, cancellationToken);
            if (entity is null)
            {
                return NotFound();
            }

            return View(new SocialMediaLinkFormModel
            {
                Id = entity.Id,
                Name = entity.Name,
                Url = entity.Url,
                DisplayOrder = entity.DisplayOrder,
                IsActive = entity.IsActive
            });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditSocialLink(SocialMediaLinkFormModel model, CancellationToken cancellationToken)
        {
            var existing = await _contactService.GetSocialLinkByIdAsync(model.Id, cancellationToken);
            if (existing is null)
            {
                return NotFound();
            }

            if (!ModelState.IsValid)
            {
                return View(model);
            }

            await _contactService.SaveSocialLinkAsync(new SocialMediaLink
            {
                Id = existing.Id,
                Name = model.Name,
                Url = model.Url,
                DisplayOrder = existing.DisplayOrder,
                IsActive = model.IsActive
            }, cancellationToken);

            TempData["SuccessMessage"] = "Social media link updated successfully.";
            return RedirectToAction(nameof(Index), "Contact", new { area = "Admin" });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteSocialLink(int id, CancellationToken cancellationToken)
        {
            await _contactService.DeleteSocialLinkAsync(id, cancellationToken);
            TempData["SuccessMessage"] = "Social media link deleted successfully.";
            return RedirectToAction(nameof(Index), "Contact", new { area = "Admin" });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateSocialLinkOrders([FromBody] List<int> orderedIds, CancellationToken cancellationToken)
        {
            if (orderedIds is null || orderedIds.Count == 0)
            {
                return BadRequest();
            }

            await _contactService.UpdateSocialLinkOrdersAsync(orderedIds, cancellationToken);
            return Ok(new { success = true });
        }

        #endregion

        private ContactAdminPageViewModel BuildPageViewModel(Kafgroup.Application.DTOs.ContactAdminIndexDto data, ContactSettingFormModel form, SmtpSetting? smtp)
        {
            var smtpActive = smtp is not null
                ? (smtp.IsActive && !string.IsNullOrWhiteSpace(smtp.SmtpHost))
                : _emailOptions.IsConfigured;

            return new()
            {
                Form = form,
                ContactPageSetting = data.ContactPageSetting,
                Subjects = data.Subjects,
                SocialLinks = data.SocialLinks,
                Inquiries = data.Inquiries,
                IsRecaptchaConfigured = _recaptchaOptions.IsConfigured,
                IsEmailConfigured = smtpActive
            };
        }

        private static ContactSettingFormModel MapSettingsToForm(ContactSetting? s) => new()
        {
            CallTitle = s?.CallTitle,
            CallTitleAr = s?.CallTitleAr,
            Phone1 = s?.Phone1,
            Phone2 = s?.Phone2,
            CallImagePath = s?.CallImagePath,
            CallImageAltText = s?.CallImageAltText,
            EmailTitle = s?.EmailTitle,
            EmailTitleAr = s?.EmailTitleAr,
            Email1 = s?.Email1,
            Email2 = s?.Email2,
            GetInTouchText = s?.GetInTouchText,
            GetInTouchTextAr = s?.GetInTouchTextAr,
            EmailImagePath = s?.EmailImagePath,
            EmailImageAltText = s?.EmailImageAltText,
            AddressTitle = s?.AddressTitle,
            AddressTitleAr = s?.AddressTitleAr,
            Address = s?.Address,
            AddressAr = s?.AddressAr,
            AddressImagePath = s?.AddressImagePath,
            AddressImageAltText = s?.AddressImageAltText,
            FormSubTitle = s?.FormSubTitle,
            FormSubTitleAr = s?.FormSubTitleAr,
            FormTitle = s?.FormTitle,
            FormTitleAr = s?.FormTitleAr,
            FormBackgroundImagePath = s?.FormBackgroundImagePath,
            FormBackgroundImageAltText = s?.FormBackgroundImageAltText,
            MapEmbedUrl = s?.MapEmbedUrl,
            FooterTagline = s?.FooterTagline,
            FooterTaglineAr = s?.FooterTaglineAr,
            CopyrightText = s?.CopyrightText,
            CopyrightTextAr = s?.CopyrightTextAr,
            SideMenuDescription = s?.SideMenuDescription,
            SideMenuDescriptionAr = s?.SideMenuDescriptionAr,
            IsActive = s?.IsActive ?? true
        };
    }
}
