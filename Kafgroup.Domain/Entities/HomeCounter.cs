using Kafgroup.Domain.Entities.Common;

namespace Kafgroup.Domain.Entities
{
    public class HomeCounter : BaseEntity, IOrderedEntity
    {
        public string? Value { get; set; }
        public string? Suffix { get; set; }
        public string? SuffixAr { get; set; }
        public string? Label { get; set; }
        public string? LabelAr { get; set; }
        public int DisplayOrder { get; set; }
    }
}