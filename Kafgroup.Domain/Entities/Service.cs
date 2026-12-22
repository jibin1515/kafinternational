using Kafgroup.Domain.Entities.Common;

namespace Kafgroup.Domain.Entities
{
    public class Service : BaseEntity, IOrderedEntity
    {
        public string Title { get; set; } = string.Empty;
        public string? TitleAr { get; set; }
        public string PageUrl { get; set; } = string.Empty;
        public string? ShortDescription { get; set; }
        public string? ShortDescriptionAr { get; set; }
        public string? Overview { get; set; }
        public string? OverviewAr { get; set; }
        public string? CardImagePath { get; set; }
        public string? CardImageAltText { get; set; }
        public string? DetailImagePath { get; set; }
        public string? DetailImageAltText { get; set; }
        public string? ProcessImagePath { get; set; }
        public string? ProcessImageAltText { get; set; }
        public string? BannerImagePath { get; set; }
        public string? BannerImageAltText { get; set; }
        public string? ButtonText { get; set; }
        public string? ButtonTextAr { get; set; }
        public bool ShowOnHome { get; set; } = true;
        public int DisplayOrder { get; set; }
        public string? MetaTitle { get; set; }
        public string? MetaTitleAr { get; set; }
        public string? MetaDescription { get; set; }
        public string? MetaDescriptionAr { get; set; }

        public ICollection<ServiceFeature> Features { get; set; } = new List<ServiceFeature>();
    }
}
