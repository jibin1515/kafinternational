using Kafgroup.Domain.Entities.Common;

namespace Kafgroup.Domain.Entities
{
    public class Subsidiary : BaseEntity, IOrderedEntity
    {
        public string Title { get; set; } = string.Empty;
        public string? TitleAr { get; set; }
        public string? Description { get; set; }
        public string? DescriptionAr { get; set; }
        public string? LogoPath { get; set; }
        public string? LogoAltText { get; set; }
        public string? ButtonText { get; set; }
        public string? ButtonTextAr { get; set; }
        public string? ButtonUrl { get; set; }
        public bool OpenInNewTab { get; set; } = true;
        public int DisplayOrder { get; set; }
    }
}
