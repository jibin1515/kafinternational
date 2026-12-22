using Kafgroup.Domain.Entities;

namespace Kafgroup.Application.DTOs
{
    public class AboutAdminDashboardDto
    {
        public AboutIntro? Intro { get; set; }
        public AboutWhyChoose? WhyChoose { get; set; }
        public List<AboutWhyChooseItem> WhyChooseItems { get; set; } = [];
        public AboutFoundation? Foundation { get; set; }
        public List<AboutFoundationItem> FoundationItems { get; set; } = [];
        public PageSetting? AboutPageSetting { get; set; }
    }

    public class AboutPublicPageDto
    {
        public bool IsArabic { get; set; }
        public PageSetting? PageBanner { get; set; }
        public AboutIntro? Intro { get; set; }
        public AboutWhyChoose? WhyChoose { get; set; }
        public List<AboutWhyChooseItem> LeftWhyChooseItems { get; set; } = [];
        public List<AboutWhyChooseItem> RightWhyChooseItems { get; set; } = [];
        public AboutFoundation? Foundation { get; set; }
        public List<AboutFoundationItem> FoundationItems { get; set; } = [];
    }
}
