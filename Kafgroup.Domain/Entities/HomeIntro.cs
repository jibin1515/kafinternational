using Kafgroup.Domain.Entities.Common;

namespace Kafgroup.Domain.Entities
{
    public class HomeIntro : BaseEntity
    {
        // Introduction Card
        public string? IconPath { get; set; }
        public string? IconAltText { get; set; }
        public string? LogoPath { get; set; }
        public string? LogoAltText { get; set; }
        public string? BackgroundImagePath { get; set; }
        public string? Title { get; set; }
        public string? TitleAr { get; set; }
    }
}