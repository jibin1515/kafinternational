using Kafgroup.Domain.Entities.Common;

namespace Kafgroup.Domain.Entities
{
    public class ProjectCategory : BaseEntity, IOrderedEntity
    {
        public string Name { get; set; } = string.Empty;
        public string? NameAr { get; set; }
        public string Slug { get; set; } = string.Empty;
        public int DisplayOrder { get; set; }

        public ICollection<Project> Projects { get; set; } = new List<Project>();
    }
}
