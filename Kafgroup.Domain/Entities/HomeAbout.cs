using Kafgroup.Domain.Entities.Common;

namespace Kafgroup.Domain.Entities
{
    public class HomeAbout : BaseEntity
    {
        // Section Label
        public string? SectionLabel { get; set; }
        public string? SectionLabelAr { get; set; }

        // Main Heading
        public string? Title { get; set; }
        public string? TitleAr { get; set; }

        // Main Description
        public string? Description { get; set; }
        public string? DescriptionAr { get; set; }

        // About Images
        public string? Image1Path { get; set; }
        public string? Image1AltText { get; set; }

        public string? Image2Path { get; set; }
        public string? Image2AltText { get; set; }

        // Logo
        public string? LogoPath { get; set; }
        public string? LogoAltText { get; set; }

        // Discover More Button
        public string? ButtonText { get; set; }
        public string? ButtonTextAr { get; set; }

        public string? ButtonLink { get; set; }
    }
}