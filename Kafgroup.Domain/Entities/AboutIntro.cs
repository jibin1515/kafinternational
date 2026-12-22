using Kafgroup.Domain.Entities.Common;

namespace Kafgroup.Domain.Entities
{
    public class AboutIntro : BaseEntity
    {
        public string? SectionLabel { get; set; }
        public string? SectionLabelAr { get; set; }
        public string? Title { get; set; }
        public string? TitleAr { get; set; }
        public string? Description { get; set; }
        public string? DescriptionAr { get; set; }
        public string? ImagePath { get; set; }
        public string? ImageAltText { get; set; }
        public string? ExperienceValue { get; set; }
        public string? ExperienceSuffix { get; set; }
        public string? ExperienceSuffixAr { get; set; }
        public string? ExperienceLabel { get; set; }
        public string? ExperienceLabelAr { get; set; }
        public string? ExperienceIconPath { get; set; }
        public string? ExperienceIconAltText { get; set; }
    }
}
