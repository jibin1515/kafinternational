using Kafgroup.Domain.Entities.Common;

namespace Kafgroup.Domain.Entities
{
    public class AboutFoundationItem : BaseEntity, IOrderedEntity
    {
        public string TabTitle { get; set; } = string.Empty;
        public string? TabTitleAr { get; set; }
        public string? ContentTitle { get; set; }
        public string? ContentTitleAr { get; set; }
        public string? Description { get; set; }
        public string? DescriptionAr { get; set; }
        public string? ImagePath { get; set; }
        public string? ImageAltText { get; set; }
        public int DisplayOrder { get; set; }
    }
}
