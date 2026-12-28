namespace Kafgroup.Application.Common
{
    public static class NavbarSections
    {
        public const string About = "about";
        public const string Services = "services";
        public const string Projects = "projects";
        public const string Subsidiaries = "subsidiaries";
        public const string Clients = "clients-partners";
        public const string News = "news";
        public const string Contact = "contact";

        public sealed record NavbarMenuDefinition(
            string Key,
            string DefaultName,
            string DefaultNameAr,
            string RoutePath,
            string? HomepageSectionKey,
            string? HomepageSectionName,
            int Order);

        public static readonly IReadOnlyList<NavbarMenuDefinition> All =
        [
            new(About, "About Us", "من نحن", "/about", HomepageSections.About, "About Us Section", 1),
            new(Services, "Services", "الخدمات", "/services", HomepageSections.Services, "Services Section", 2),
            new(Projects, "Projects", "المشاريع", "/projects", HomepageSections.Projects, "Projects Section", 3),
            new(Subsidiaries, "Subsidiaries", "الشركات التابعة", "/subsidiaries", null, null, 4),
            new(Clients, "Clients & Partners", "العملاء والشركاء", "/clients-partners", HomepageSections.Clients, "Clients Section", 5),
            new(News, "News", "الأخبار", "/news", HomepageSections.News, "News & Articles Section", 6),
            new(Contact, "Contact Us", "اتصل بنا", "/contact", null, null, 7)
        ];

        public static bool TryGetMetadata(string? key, out NavbarMenuDefinition metadata)
        {
            var normalized = StandardPages.NormalizeSlug(key);
            foreach (var item in All)
            {
                if (string.Equals(item.Key, normalized, StringComparison.OrdinalIgnoreCase))
                {
                    metadata = item;
                    return true;
                }
            }

            metadata = default!;
            return false;
        }
    }
}
