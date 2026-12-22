using Microsoft.AspNetCore.Http;
using System.ComponentModel.DataAnnotations;

namespace Kafgroup.Web.Areas.Admin.Models
{
    public class AdminLoginViewModel
    {
        [Required]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;

        [Required]
        [DataType(DataType.Password)]
        public string Password { get; set; } = string.Empty;

        public bool RememberMe { get; set; }
        public string? ReturnUrl { get; set; }
    }

    public class ChangePasswordViewModel
    {
        [Required(ErrorMessage = "Current password is required.")]
        [DataType(DataType.Password)]
        [Display(Name = "Current Password")]
        public string CurrentPassword { get; set; } = string.Empty;

        [Required(ErrorMessage = "New password is required.")]
        [StringLength(100, MinimumLength = 6, ErrorMessage = "New password must be at least 6 characters long.")]
        [DataType(DataType.Password)]
        [Display(Name = "New Password")]
        public string NewPassword { get; set; } = string.Empty;

        [Required(ErrorMessage = "Please confirm your new password.")]
        [DataType(DataType.Password)]
        [Compare(nameof(NewPassword), ErrorMessage = "New password and confirmation password do not match.")]
        [Display(Name = "Confirm Password")]
        public string ConfirmPassword { get; set; } = string.Empty;
    }

    public class ToggleSectionRequest
    {
        public string SectionKey { get; set; } = string.Empty;
        public bool IsActive { get; set; }
    }

    public class HomeIntroFormModel
    {
        public string? Title { get; set; }
        public string? TitleAr { get; set; }
        public string? IconPath { get; set; }
        public string? IconAltText { get; set; }
        public string? LogoPath { get; set; }
        public string? LogoAltText { get; set; }
        public string? BackgroundImagePath { get; set; }
        public bool IsActive { get; set; } = true;

        public IFormFile? IconFile { get; set; }
        public IFormFile? LogoFile { get; set; }
        public IFormFile? BackgroundImageFile { get; set; }
        public bool RemoveIconImage { get; set; }
        public bool RemoveLogoImage { get; set; }
        public bool RemoveBackgroundImage { get; set; }
    }

    public class HomeAboutFormModel
    {
        public string? SectionLabel { get; set; }
        public string? SectionLabelAr { get; set; }
        public string? Title { get; set; }
        public string? TitleAr { get; set; }
        public string? Description { get; set; }
        public string? DescriptionAr { get; set; }
        public string? Image1Path { get; set; }
        public string? Image1AltText { get; set; }
        public string? Image2Path { get; set; }
        public string? Image2AltText { get; set; }
        public string? LogoPath { get; set; }
        public string? LogoAltText { get; set; }
        public string? ButtonText { get; set; }
        public string? ButtonTextAr { get; set; }
        public string? ButtonLink { get; set; }
        public bool IsActive { get; set; } = true;

        public IFormFile? Image1File { get; set; }
        public IFormFile? Image2File { get; set; }
        public IFormFile? LogoFile { get; set; }
        public bool RemoveImage1 { get; set; }
        public bool RemoveImage2 { get; set; }
        public bool RemoveLogoImage { get; set; }
    }

    public class HomeSectionHeaderFormModel
    {
        public string? SectionLabel { get; set; }
        public string? SectionLabelAr { get; set; }
        public string? Title { get; set; }
        public string? TitleAr { get; set; }
        public bool IsActive { get; set; } = true;
    }

    public class HomeCallToActionFormModel
    {
        public string? BackgroundImagePath { get; set; }
        public string? BackgroundImageAltText { get; set; }
        public string? SubTitle { get; set; }
        public string? SubTitleAr { get; set; }
        public string? Title { get; set; }
        public string? TitleAr { get; set; }
        public string? TitleHighlight { get; set; }
        public string? TitleHighlightAr { get; set; }
        public string? ButtonText { get; set; }
        public string? ButtonTextAr { get; set; }
        public string? ButtonLink { get; set; }
        public bool IsActive { get; set; } = true;

        public IFormFile? ImageFile { get; set; }
        public bool RemoveImage { get; set; }
    }

    public class HomeBannerFormModel
    {
        public int Id { get; set; }
        public string? Title { get; set; }
        public string? TitleAr { get; set; }
        public string? SubTitle { get; set; }
        public string? SubTitleAr { get; set; }
        public string? Description { get; set; }
        public string? DescriptionAr { get; set; }
        public string? ButtonText { get; set; }
        public string? ButtonTextAr { get; set; }
        public string? ButtonLink { get; set; }

        [Required]
        public string MediaType { get; set; } = "Image";

        public string? MediaPath { get; set; }
        public string? MediaAltText { get; set; }
        public int DisplayOrder { get; set; }
        public bool IsActive { get; set; } = true;

        public IFormFile? MediaFile { get; set; }
        public bool RemoveImage { get; set; }
    }

    public class HomeIntroFeatureFormModel
    {
        public int Id { get; set; }
        public string? IconPath { get; set; }
        public string? IconAltText { get; set; }
        [Required]
        public string Title { get; set; } = string.Empty;
        public string? TitleAr { get; set; }
        public string? Description { get; set; }
        public string? DescriptionAr { get; set; }
        public int DisplayOrder { get; set; }
        public bool IsActive { get; set; } = true;

        public IFormFile? ImageFile { get; set; }
        public bool RemoveImage { get; set; }
    }

    public class HomeCounterFormModel
    {
        public int Id { get; set; }
        [Required]
        public string Value { get; set; } = string.Empty;
        public string? Suffix { get; set; }
        public string? SuffixAr { get; set; }
        [Required]
        public string Label { get; set; } = string.Empty;
        public string? LabelAr { get; set; }
        public int DisplayOrder { get; set; }
        public bool IsActive { get; set; } = true;
    }

    public class HomeCertificationFormModel
    {
        public int Id { get; set; }
        public string? Title { get; set; }
        public string? TitleAr { get; set; }
        public string? ImagePath { get; set; }
        public string? AltText { get; set; }
        public int DisplayOrder { get; set; }
        public bool IsActive { get; set; } = true;

        public IFormFile? ImageFile { get; set; }
        public bool RemoveImage { get; set; }
    }
}
