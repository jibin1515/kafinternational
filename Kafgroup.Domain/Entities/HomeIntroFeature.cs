using Kafgroup.Domain.Entities.Common;

namespace Kafgroup.Domain.Entities
{
    public class HomeIntroFeature : BaseEntity, IOrderedEntity
    {
        public string? IconPath { get; set; }
        public string? IconAltText { get; set; }
        public string? Title { get; set; }
        public string? TitleAr { get; set; }
        public string? Description { get; set; }
        public string? DescriptionAr { get; set; }
        public int DisplayOrder { get; set; }
    }
}
