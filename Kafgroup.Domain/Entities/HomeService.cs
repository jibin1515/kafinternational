using Kafgroup.Domain.Entities.Common;

namespace Kafgroup.Domain.Entities
{
    public class HomeService : BaseEntity
    {
        // Section Details (Service cards live in the separate origin Services module)
        public string? SectionLabel { get; set; }
        public string? SectionLabelAr { get; set; }

        public string? Title { get; set; }
        public string? TitleAr { get; set; }
    }
}