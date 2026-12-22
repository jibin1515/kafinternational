using Kafgroup.Domain.Entities.Common;

namespace Kafgroup.Domain.Entities
{
    public class HomeCertifications : BaseEntity, IOrderedEntity
    {
        public string? Title { get; set; }
        public string? TitleAr { get; set; }
        public string ImagePath { get; set; } = string.Empty;
        public string? AltText { get; set; }
        public int DisplayOrder { get; set; }
    }
}
