using Kafgroup.Domain.Entities.Common;

namespace Kafgroup.Domain.Entities
{
    public class NavbarSection : BaseEntity
    {
        public string MenuKey { get; set; } = string.Empty;
        public string MenuName { get; set; } = string.Empty;
        public int DisplayOrder { get; set; }
    }
}
