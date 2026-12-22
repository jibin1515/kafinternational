using Kafgroup.Domain.Entities.Common;

namespace Kafgroup.Domain.Entities
{
    public class HomeProject : BaseEntity
    {
        public string? SectionLabel { get; set; }
        public string? SectionLabelAr { get; set; }
        public string? Title { get; set; }
        public string? TitleAr { get; set; }
    }
}
