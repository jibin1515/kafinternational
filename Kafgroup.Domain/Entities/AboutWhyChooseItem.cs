using Kafgroup.Domain.Entities.Common;

namespace Kafgroup.Domain.Entities
{
    public class AboutWhyChooseItem : BaseEntity, IOrderedEntity
    {
        public string Title { get; set; } = string.Empty;
        public string? TitleAr { get; set; }
        public string? Description { get; set; }
        public string? DescriptionAr { get; set; }
        public string ColumnSide { get; set; } = "Left";
        public int DisplayOrder { get; set; }
    }
}
