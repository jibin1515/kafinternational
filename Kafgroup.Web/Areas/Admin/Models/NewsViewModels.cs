using Kafgroup.Domain.Entities;
using Microsoft.AspNetCore.Http;
using System.ComponentModel.DataAnnotations;

namespace Kafgroup.Web.Areas.Admin.Models
{
    public class NewsFormModel
    {
        public int Id { get; set; }

        [Required]
        [MaxLength(300)]
        public string Title { get; set; } = string.Empty;

        [MaxLength(300)]
        public string? TitleAr { get; set; }

        [Required]
        [MaxLength(200)]
        public string PageUrl { get; set; } = string.Empty;

        [MaxLength(150)]
        public string? Category { get; set; }

        [MaxLength(150)]
        public string? CategoryAr { get; set; }

        [Required]
        [DataType(DataType.Date)]
        public DateTime PublishedDate { get; set; } = DateTime.Today;

        public string? Content { get; set; }
        public string? ContentAr { get; set; }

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

    public class NewsGalleryPageViewModel
    {
        public NewsArticle Article { get; set; } = null!;
        public List<NewsGalleryImage> GalleryImages { get; set; } = [];
    }

    public class NewsGalleryImageFormModel
    {
        public int Id { get; set; }
        public int NewsArticleId { get; set; }
        public string ArticleTitle { get; set; } = string.Empty;

        public string? ImagePath { get; set; }
        [MaxLength(300)]
        public string? AltText { get; set; }
        public IFormFile? ImageFile { get; set; }
        public bool RemoveImage { get; set; }

        public int DisplayOrder { get; set; }
        public bool IsActive { get; set; } = true;
    }
}
