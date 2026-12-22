using Microsoft.AspNetCore.Http;
using System.ComponentModel.DataAnnotations;

namespace Kafgroup.Web.Areas.Admin.Models
{
    public class SubsidiaryFormModel
    {
        public int Id { get; set; }

        [Required]
        [MaxLength(250)]
        public string Title { get; set; } = string.Empty;

        [MaxLength(250)]
        public string? TitleAr { get; set; }

        public string? Description { get; set; }
        public string? DescriptionAr { get; set; }

        public string? LogoPath { get; set; }

        [MaxLength(300)]
        public string? LogoAltText { get; set; }

        public IFormFile? ImageFile { get; set; }
        public bool RemoveImage { get; set; }

        [MaxLength(100)]
        public string? ButtonText { get; set; }

        [MaxLength(100)]
        public string? ButtonTextAr { get; set; }

        [MaxLength(500)]
        public string? ButtonUrl { get; set; }

        public bool OpenInNewTab { get; set; } = true;
        public int DisplayOrder { get; set; }
        public bool IsActive { get; set; } = true;
    }
}
