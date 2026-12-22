using Kafgroup.Domain.Entities;

namespace Kafgroup.Application.DTOs
{
    public class HomeAdminDashboardDto
    {
        public Dictionary<string, bool> SectionActiveStates { get; set; } = new(StringComparer.OrdinalIgnoreCase);

        public List<HomeBanner> Banners { get; set; } = [];
        public HomeIntro? Intro { get; set; }
        public List<HomeIntroFeature> IntroFeatures { get; set; } = [];
        public HomeAbout? About { get; set; }
        public HomeService? ServiceSection { get; set; }
        public HomeProject? ProjectSection { get; set; }
        public List<HomeCounter> Counters { get; set; } = [];
        public HomeCallToAction? CallToAction { get; set; }
        public HomeNews? NewsSection { get; set; }
        public HomeClients? ClientSection { get; set; }
        public List<HomeCertifications> Certifications { get; set; } = [];

        public int ActiveServicesCount { get; set; }
        public int ActiveProjectsCount { get; set; }
        public int ActiveNewsCount { get; set; }
        public int ActiveClientsCount { get; set; }
    }

    public class HomePublicPageDto
    {
        public bool IsArabic { get; set; }
        public Dictionary<string, bool> SectionVisibility { get; set; } = new(StringComparer.OrdinalIgnoreCase);

        public List<HomeBanner> Banners { get; set; } = [];
        public HomeIntro? Intro { get; set; }
        public List<HomeIntroFeature> IntroFeatures { get; set; } = [];
        public HomeAbout? About { get; set; }
        public HomeService? ServiceSection { get; set; }
        public List<Service> Services { get; set; } = [];
        public HomeProject? ProjectSection { get; set; }
        public List<Project> Projects { get; set; } = [];
        public List<HomeCounter> Counters { get; set; } = [];
        public HomeCallToAction? CallToAction { get; set; }
        public HomeNews? NewsSection { get; set; }
        public List<NewsArticle> NewsArticles { get; set; } = [];
        public HomeClients? ClientSection { get; set; }
        public List<Client> Clients { get; set; } = [];
        public List<HomeCertifications> Certifications { get; set; } = [];
    }
}
