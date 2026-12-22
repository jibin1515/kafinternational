using Microsoft.AspNetCore.Http;
using System.ComponentModel.DataAnnotations;

namespace Kafgroup.Web.Areas.Admin.Models
{
    public class AboutIntroFormModel
    {
        public string? SectionLabel { get; set; }
        public string? SectionLabelAr { get; set; }
        public string? Title { get; set; }
        public string? TitleAr { get; set; }
        public string? Description { get; set; }
        public string? DescriptionAr { get; set; }
        public string? ImagePath { get; set; }
        public string? ImageAltText { get; set; }
        public string? ExperienceValue { get; set; }
        public string? ExperienceSuffix { get; set; }
        public string? ExperienceSuffixAr { get; set; }
        public string? ExperienceLabel { get; set; }
        public string? ExperienceLabelAr { get; set; }
        public string? ExperienceIconPath { get; set; }
        public string? ExperienceIconAltText { get; set; }
        public bool IsActive { get; set; } = true;

        public IFormFile? ImageFile { get; set; }
        public IFormFile? ExperienceIconFile { get; set; }
        public bool RemoveMainImage { get; set; }
        public bool RemoveExperienceIconImage { get; set; }
    }

    public class AboutWhyChooseFormModel
    {
        public string? SectionLabel { get; set; }
        public string? SectionLabelAr { get; set; }
        public string? Title { get; set; }
        public string? TitleAr { get; set; }
        public string? CenterImagePath { get; set; }
        public string? CenterImageAltText { get; set; }
        public bool IsActive { get; set; } = true;

        public IFormFile? ImageFile { get; set; }
        public bool RemoveImage { get; set; }
    }

    public class AboutWhyChooseItemFormModel
    {
        public int Id { get; set; }
        [Required]
        public string Title { get; set; } = string.Empty;
        public string? TitleAr { get; set; }
        public string? Description { get; set; }
        public string? DescriptionAr { get; set; }
        [Required]
        public string ColumnSide { get; set; } = "Left";
        public int DisplayOrder { get; set; }
        public bool IsActive { get; set; } = true;
    }

    public class AboutFoundationFormModel
    {
        public string? SectionLabel { get; set; }
        public string? SectionLabelAr { get; set; }
        public string? Title { get; set; }
        public string? TitleAr { get; set; }
        public string? BackgroundImagePath { get; set; }
        public string? BackgroundImageAltText { get; set; }
        public bool IsActive { get; set; } = true;

        public IFormFile? ImageFile { get; set; }
        public bool RemoveImage { get; set; }
    }

    public class AboutFoundationItemFormModel
    {
        public int Id { get; set; }
        [Required]
        public string TabTitle { get; set; } = string.Empty;
        public string? TabTitleAr { get; set; }
        public string? ContentTitle { get; set; }
        public string? ContentTitleAr { get; set; }
        public string? Description { get; set; }
        public string? DescriptionAr { get; set; }
        public string? ImagePath { get; set; }
        public string? ImageAltText { get; set; }
        public int DisplayOrder { get; set; }
        public bool IsActive { get; set; } = true;

        public IFormFile? ImageFile { get; set; }
        public bool RemoveImage { get; set; }
    }

    public class PageSettingFormModel
    {
        public int Id { get; set; }
        public int DisplayOrder { get; set; }
        public bool IsPermanent { get; set; }
        [Required]
        public string PageSlug { get; set; } = string.Empty;
        [Required]
        public string PageName { get; set; } = string.Empty;
        public string? PageNameAr { get; set; }
        public bool ShowOnFooter { get; set; }
        public string? BannerTitle { get; set; }
        public string? BannerTitleAr { get; set; }
        public string? BannerImagePath { get; set; }
        public string? BannerAltText { get; set; }
        public string? BreadcrumbLabel { get; set; }
        public string? BreadcrumbLabelAr { get; set; }
        public string? MetaTitle { get; set; }
        public string? MetaTitleAr { get; set; }
        public string? MetaDescription { get; set; }
        public string? MetaDescriptionAr { get; set; }
        public bool IsActive { get; set; } = true;

        public IFormFile? ImageFile { get; set; }
        public bool RemoveImage { get; set; }
    }
}
