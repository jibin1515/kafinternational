using Kafgroup.Application.Common;
using Kafgroup.Application.Interfaces;
using Kafgroup.Application.Services;
using Kafgroup.Domain.Entities;
using Kafgroup.Web.Analytics;
using Kafgroup.Web.Filters;
using Kafgroup.Web.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;

namespace Kafgroup.Web.Controllers
{
    [RequireActivePage(NavbarSections.Contact)]
    public class ContactController : Controller
    {
        private readonly IContactService _contactService;
        private readonly IRecaptchaVerifier _recaptchaVerifier;
        private readonly RecaptchaOptions _recaptchaOptions;
        private readonly AnalyticsIngestService _analyticsIngest;

        public ContactController(
            IContactService contactService,
            IRecaptchaVerifier recaptchaVerifier,
            IOptions<RecaptchaOptions> recaptchaOptions,
            AnalyticsIngestService analyticsIngest)
        {
            _contactService = contactService;
            _recaptchaVerifier = recaptchaVerifier;
            _recaptchaOptions = recaptchaOptions.Value;
            _analyticsIngest = analyticsIngest;
        }

        [HttpGet("/contact")]
        public Task<IActionResult> Index(CancellationToken cancellationToken) =>
            RenderAsync(isArabic: false, inquiry: null, cancellationToken);

        [HttpGet("/ar/contact")]
        public Task<IActionResult> IndexAr(CancellationToken cancellationToken) =>
            RenderAsync(isArabic: true, inquiry: null, cancellationToken);

        [HttpPost("/contact")]
        [ValidateAntiForgeryToken]
        public Task<IActionResult> Submit(ContactInquiryInputModel inquiry, CancellationToken cancellationToken) =>
            HandleSubmitAsync(isArabic: false, inquiry, cancellationToken);

        [HttpPost("/ar/contact")]
        [ValidateAntiForgeryToken]
        public Task<IActionResult> SubmitAr(ContactInquiryInputModel inquiry, CancellationToken cancellationToken) =>
            HandleSubmitAsync(isArabic: true, inquiry, cancellationToken);

        [HttpGet("/Home/Contact")]
        [HttpGet("/contact.html")]
        public IActionResult LegacyRedirect() => RedirectPermanent("/contact");

        [HttpGet("/ar/contact.html")]
        public IActionResult LegacyArRedirect() => RedirectPermanent("/ar/contact");

        private async Task<IActionResult> RenderAsync(bool isArabic, ContactInquiryInputModel? inquiry, CancellationToken cancellationToken)
        {
            var page = await _contactService.GetPublicPageAsync(isArabic, cancellationToken);
            var banner = page.PageBanner;
            var defaultTitle = isArabic ? "اتصل بنا - KAF International" : "Contact Us - KAF International";

            ViewData["IsArabic"] = isArabic;
            ViewData["PageSlug"] = "contact";
            ViewData["IsDetailPage"] = false;
            ViewData["Title"] = isArabic
                ? (banner?.MetaTitleAr ?? banner?.BannerTitleAr ?? banner?.MetaTitle ?? banner?.BannerTitle ?? defaultTitle)
                : (banner?.MetaTitle ?? banner?.BannerTitle ?? defaultTitle);
            ViewData["MetaDescription"] = isArabic
                ? (banner?.MetaDescriptionAr ?? banner?.MetaDescription ?? string.Empty)
                : (banner?.MetaDescription ?? string.Empty);

            var vm = new ContactPublicViewModel
            {
                Page = page,
                Inquiry = inquiry ?? new ContactInquiryInputModel(),
                IsRecaptchaConfigured = _recaptchaOptions.IsConfigured,
                IsPreHostingRecaptchaPlaceholder = !_recaptchaOptions.HasAnyKey,
                RecaptchaSiteKey = _recaptchaOptions.SiteKey
            };

            return View("Index", vm);
        }

        private async Task<IActionResult> HandleSubmitAsync(bool isArabic, ContactInquiryInputModel inquiry, CancellationToken cancellationToken)
        {
            if (_recaptchaOptions.HasAnyKey)
            {
                var token = Request.Form["g-recaptcha-response"].ToString();
                var remoteIp = HttpContext.Connection.RemoteIpAddress?.ToString();
                var verified = _recaptchaOptions.IsConfigured
                    && await _recaptchaVerifier.VerifyTokenAsync(token, remoteIp, cancellationToken);

                if (!verified)
                {
                    ModelState.AddModelError("Recaptcha", isArabic
                        ? "يرجى إكمال التحقق الأمني (أنا لست برنامج روبوت)."
                        : "Please verify that you are not a robot.");
                }
            }
            else if (!inquiry.RecaptchaLocalChecked)
            {
                ModelState.AddModelError("Recaptcha", isArabic
                    ? "يرجى تحديد مربع التحقق قبل الإرسال."
                    : "Please check the \"I'm not a robot\" box before submitting.");
            }

            if (!ModelState.IsValid)
            {
                return await RenderAsync(isArabic, inquiry, cancellationToken);
            }

            var saved = await _contactService.SubmitInquiryAsync(new ContactInquiry
            {
                Name = inquiry.Name.Trim(),
                Email = inquiry.Email.Trim(),
                PhoneNumber = inquiry.PhoneNumber?.Trim(),
                Subject = inquiry.Subject?.Trim(),
                Message = inquiry.Message.Trim(),
                IsArabic = isArabic,
                IsRead = false,
                IsActive = true
            }, cancellationToken);

            _analyticsIngest.TrackLead(HttpContext, "contact", saved.Id);

            TempData["ContactSuccessMessage"] = isArabic
                ? "شكراً لتواصلك معنا! تم استلام رسالتك بنجاح."
                : "Thank you for contacting us! Your inquiry has been sent successfully.";

            return Redirect(isArabic ? "/ar/contact#contactFormSection" : "/contact#contactFormSection");
        }
    }
}
