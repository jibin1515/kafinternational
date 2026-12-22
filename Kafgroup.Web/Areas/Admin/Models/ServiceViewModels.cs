using Kafgroup.Domain.Entities;
using Microsoft.AspNetCore.Http;
using System.ComponentModel.DataAnnotations;

namespace Kafgroup.Web.Areas.Admin.Models
{
    public class ServiceFormModel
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

        public string? ShortDescription { get; set; }
        public string? ShortDescriptionAr { get; set; }
        public string? Overview { get; set; }
        public string? OverviewAr { get; set; }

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

        public string? ProcessImagePath { get; set; }
        [MaxLength(300)]
        public string? ProcessImageAltText { get; set; }
        public IFormFile? ProcessImageFile { get; set; }
        public bool RemoveProcessImage { get; set; }

        public string? BannerImagePath { get; set; }
        [MaxLength(300)]
        public string? BannerImageAltText { get; set; }
        public IFormFile? BannerImageFile { get; set; }
        public bool RemoveBannerImage { get; set; }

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

    public class ServiceFeaturesPageViewModel
    {
        public Service Service { get; set; } = null!;
        public List<ServiceFeature> Features { get; set; } = [];
    }

    public class ServiceFeatureFormModel
    {
        public int Id { get; set; }
        public int ServiceId { get; set; }
        public string ServiceTitle { get; set; } = string.Empty;

        [Required]
        [MaxLength(250)]
        public string Title { get; set; } = string.Empty;

        [MaxLength(250)]
        public string? TitleAr { get; set; }

        public string? Description { get; set; }
        public string? DescriptionAr { get; set; }
        public int DisplayOrder { get; set; }
        public bool IsActive { get; set; } = true;
    }
}
