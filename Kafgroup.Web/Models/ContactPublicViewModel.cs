using System.ComponentModel.DataAnnotations;
using Kafgroup.Application.DTOs;

namespace Kafgroup.Web.Models
{
    public class ContactPublicViewModel
    {
        public ContactPublicPageDto Page { get; set; } = null!;
        public ContactInquiryInputModel Inquiry { get; set; } = new();
        public bool IsRecaptchaConfigured { get; set; }
        public bool IsPreHostingRecaptchaPlaceholder { get; set; }
        public string? RecaptchaSiteKey { get; set; }
    }

    public class ContactInquiryInputModel
    {
        [Required(ErrorMessage = "Please enter your name.")]
        [MaxLength(200)]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "Please enter a valid email address.")]
        [EmailAddress(ErrorMessage = "Please enter a valid email address.")]
        [MaxLength(200)]
        public string Email { get; set; } = string.Empty;

        [MaxLength(60)]
        public string? PhoneNumber { get; set; }

        [MaxLength(200)]
        public string? Subject { get; set; }

        [Required(ErrorMessage = "Please enter your message.")]
        public string Message { get; set; } = string.Empty;

        public bool RecaptchaLocalChecked { get; set; }
    }
}
