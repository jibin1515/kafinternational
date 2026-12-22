using Kafgroup.Domain.Entities;
using Microsoft.AspNetCore.Http;
using System.ComponentModel.DataAnnotations;

namespace Kafgroup.Web.Areas.Admin.Models
{
    public class ProjectFormModel
    {
        public int Id { get; set; }

        [Required]
        [MaxLength(250)]
        public string Title { get; set; } = string.Empty;

        [MaxLength(250)]
        public string? TitleAr { get; set; }

        [Required]
        [MaxLength(200)]
        public string PageUrl { get; set; } = string.Empty;

        [MaxLength(150)]
        public string? SectorLabel { get; set; }

        [MaxLength(150)]
        public string? SectorLabelAr { get; set; }

        [MaxLength(200)]
        public string? Location { get; set; }

        [MaxLength(200)]
        public string? LocationAr { get; set; }

        [DataType(DataType.Date)]
        public DateTime? ProjectDate { get; set; }

        [MaxLength(100)]
        public string? Status { get; set; }

        [MaxLength(100)]
        public string? StatusAr { get; set; }

        public string? Overview { get; set; }
        public string? OverviewAr { get; set; }

        public string? BannerImagePath { get; set; }
        [MaxLength(300)]
        public string? BannerImageAltText { get; set; }
        public IFormFile? BannerImageFile { get; set; }
        public bool RemoveBannerImage { get; set; }

        public string? CardImagePath { get; set; }
        [MaxLength(300)]
        public string? CardImageAltText { get; set; }
        public IFormFile? CardImageFile { get; set; }
        public bool RemoveCardImage { get; set; }

        public string? DetailImagePath { get; set; }
        [MaxLength(300)]
        public string? DetailImageAltText { get; set; }
        public IFormFile? DetailImageFile { get; set; }
        public bool RemoveDetailImage { get; set; }

        [MaxLength(100)]
        public string? ButtonText { get; set; }

        [MaxLength(100)]
        public string? ButtonTextAr { get; set; }

        public bool ShowOnHome { get; set; } = true;
        public bool IsActive { get; set; } = true;
        public int DisplayOrder { get; set; }

        [MaxLength(300)]
        public string? MetaTitle { get; set; }

        [MaxLength(300)]
        public string? MetaTitleAr { get; set; }

        public string? MetaDescription { get; set; }
        public string? MetaDescriptionAr { get; set; }
    }

    public class ProjectGalleryPageViewModel
    {
        public Project Project { get; set; } = null!;
        public List<ProjectGalleryImage> GalleryImages { get; set; } = [];
    }

    public class ProjectGalleryImageFormModel
    {
        public int Id { get; set; }
        public int ProjectId { get; set; }
        public string ProjectTitle { get; set; } = string.Empty;

        public string? ImagePath { get; set; }
        [MaxLength(300)]
        public string? AltText { get; set; }
        public IFormFile? ImageFile { get; set; }
        public bool RemoveImage { get; set; }
        public int DisplayOrder { get; set; }
        public bool IsActive { get; set; } = true;
    }
}
