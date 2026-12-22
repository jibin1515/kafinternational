using Kafgroup.Domain.Entities.Common;

namespace Kafgroup.Domain.Entities
{
    public class SocialMediaLink : BaseEntity, IOrderedEntity
    {
        public string Name { get; set; } = string.Empty;
        public string Url { get; set; } = string.Empty;
        public string IconClass { get; set; } = "ri-global-line";
        public int DisplayOrder { get; set; }
    }
}
