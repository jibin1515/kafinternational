using Kafgroup.Domain.Entities.Common;

namespace Kafgroup.Domain.Entities
{
    public class HomeBanner : BaseEntity, IOrderedEntity
    {
        public string? Title { get; set; }
        public string? TitleAr { get; set; }
        public string? SubTitle { get; set; }
        public string? SubTitleAr { get; set; }
        public string? Description { get; set; }
        public string? DescriptionAr { get; set; }
        public string? ButtonText { get; set; }
        public string? ButtonTextAr { get; set; }
        public string? ButtonLink { get; set; }
        public string MediaType { get; set; } = string.Empty;
        public string MediaPath { get; set; } = string.Empty;
        public string? MediaAltText { get; set; }
        public int DisplayOrder { get; set; }
    }
}
