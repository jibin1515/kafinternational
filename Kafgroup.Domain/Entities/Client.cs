using Kafgroup.Domain.Entities.Common;

namespace Kafgroup.Domain.Entities
{
    public class Client : BaseEntity, IOrderedEntity
    {
        public string Name { get; set; } = string.Empty;
        public string? NameAr { get; set; }
        public string LogoPath { get; set; } = string.Empty;
        public string? LogoAltText { get; set; }
        public string Type { get; set; } = "Client";
        public string? WebsiteUrl { get; set; }
        public bool ShowOnHome { get; set; } = true;
        public int DisplayOrder { get; set; }
    }
}
