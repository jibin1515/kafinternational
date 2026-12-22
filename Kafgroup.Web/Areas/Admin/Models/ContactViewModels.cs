using Kafgroup.Domain.Entities;
using Microsoft.AspNetCore.Http;
using System.ComponentModel.DataAnnotations;

namespace Kafgroup.Web.Areas.Admin.Models
{
    public class ContactSettingFormModel
    {
        [MaxLength(150)]
        public string? CallTitle { get; set; }
        [MaxLength(150)]
        public string? CallTitleAr { get; set; }
        [MaxLength(60)]
        public string? Phone1 { get; set; }
        [MaxLength(60)]
        public string? Phone2 { get; set; }
        public string? CallImagePath { get; set; }
        [MaxLength(300)]
        public string? CallImageAltText { get; set; }
        public IFormFile? CallImageFile { get; set; }
        public bool RemoveCallImage { get; set; }

        [MaxLength(150)]
        public string? EmailTitle { get; set; }
        [MaxLength(150)]
        public string? EmailTitleAr { get; set; }
        [MaxLength(200)]
        public string? Email1 { get; set; }
        [MaxLength(200)]
        public string? Email2 { get; set; }
        [MaxLength(200)]
        public string? GetInTouchText { get; set; }
        [MaxLength(200)]
        public string? GetInTouchTextAr { get; set; }
        public string? EmailImagePath { get; set; }
        [MaxLength(300)]
        public string? EmailImageAltText { get; set; }
        public IFormFile? EmailImageFile { get; set; }
        public bool RemoveEmailImage { get; set; }

        [MaxLength(150)]
        public string? AddressTitle { get; set; }
        [MaxLength(150)]
        public string? AddressTitleAr { get; set; }
        [MaxLength(500)]
        public string? Address { get; set; }
        [MaxLength(500)]
        public string? AddressAr { get; set; }
        public string? AddressImagePath { get; set; }
        [MaxLength(300)]
        public string? AddressImageAltText { get; set; }
        public IFormFile? AddressImageFile { get; set; }
        public bool RemoveAddressImage { get; set; }

        [MaxLength(200)]
        public string? FormSubTitle { get; set; }
        [MaxLength(200)]
        public string? FormSubTitleAr { get; set; }
        [MaxLength(300)]
        public string? FormTitle { get; set; }
        [MaxLength(300)]
        public string? FormTitleAr { get; set; }
        public string? FormBackgroundImagePath { get; set; }
        [MaxLength(300)]
        public string? FormBackgroundImageAltText { get; set; }
        public IFormFile? FormBackgroundImageFile { get; set; }
        public bool RemoveFormBackgroundImage { get; set; }

        [MaxLength(1500)]
        public string? MapEmbedUrl { get; set; }

        [MaxLength(150)]
        public string? FooterTagline { get; set; }
        [MaxLength(150)]
        public string? FooterTaglineAr { get; set; }
        [MaxLength(300)]
        public string? CopyrightText { get; set; }
        [MaxLength(300)]
        public string? CopyrightTextAr { get; set; }
        [MaxLength(1500)]
        public string? SideMenuDescription { get; set; }
        [MaxLength(1500)]
        public string? SideMenuDescriptionAr { get; set; }

        public bool IsActive { get; set; } = true;
    }

    public class ContactFormMapFormModel
    {
        [MaxLength(200)]
        public string? FormSubTitle { get; set; }
        [MaxLength(200)]
        public string? FormSubTitleAr { get; set; }
        [MaxLength(300)]
        public string? FormTitle { get; set; }
        [MaxLength(300)]
        public string? FormTitleAr { get; set; }
        public string? FormBackgroundImagePath { get; set; }
        [MaxLength(300)]
        public string? FormBackgroundImageAltText { get; set; }
        public IFormFile? FormBackgroundImageFile { get; set; }
        public bool RemoveFormBackgroundImage { get; set; }

        [MaxLength(1500)]
        public string? MapEmbedUrl { get; set; }
    }

    public class ContactAdminPageViewModel
    {
        public ContactSettingFormModel Form { get; set; } = new();
        public PageSetting? ContactPageSetting { get; set; }
        public List<ContactSubject> Subjects { get; set; } = [];
        public List<SocialMediaLink> SocialLinks { get; set; } = [];
        public List<ContactInquiry> Inquiries { get; set; } = [];
        public bool IsRecaptchaConfigured { get; set; }
        public bool IsEmailConfigured { get; set; }
    }

    public class ContactSubjectFormModel
    {
        public int Id { get; set; }

        [Required]
        [MaxLength(200)]
        public string Title { get; set; } = string.Empty;

        [MaxLength(200)]
        public string? TitleAr { get; set; }

        public int DisplayOrder { get; set; }
        public bool IsActive { get; set; } = true;
    }

    public class SocialMediaLinkFormModel
    {
        public int Id { get; set; }

        [Required]
        [MaxLength(100)]
        public string Name { get; set; } = string.Empty;

        [Required]
        [MaxLength(500)]
        public string Url { get; set; } = string.Empty;

        public int DisplayOrder { get; set; }
        public bool IsActive { get; set; } = true;
    }
}
