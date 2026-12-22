using Kafgroup.Domain.Entities.Common;

namespace Kafgroup.Domain.Entities
{
    public class ProjectGalleryImage : BaseEntity, IOrderedEntity
    {
        public int ProjectId { get; set; }
        public Project? Project { get; set; }
        public string ImagePath { get; set; } = string.Empty;
        public string? AltText { get; set; }
        public int DisplayOrder { get; set; }
    }
}
