namespace Kafgroup.Application.Common
{
    public static class HomepageSections
    {
        public const string Banner = "Banner";
        public const string Intro = "Intro";
        public const string IntroFeatures = "IntroFeatures";
        public const string About = "About";
        public const string Services = "Services";
        public const string Projects = "Projects";
        public const string Counters = "Counters";
        public const string CallToAction = "CallToAction";
        public const string News = "News";
        public const string Clients = "Clients";
        public const string Certifications = "Certifications";

        public static readonly IReadOnlyList<(string Key, string Name, int Order)> All =
        [
            (Banner, "Hero Banner", 1),
            (Intro, "Intro Highlight Card", 2),
            (IntroFeatures, "Intro Feature Cards", 3),
            (About, "About Us Section", 4),
            (Services, "Services Section", 5),
            (Projects, "Projects Section", 6),
            (Counters, "Counters Section", 7),
            (CallToAction, "Call To Action Section", 8),
            (News, "News & Articles Section", 9),
            (Clients, "Clients Section", 10),
            (Certifications, "Certifications Section", 11)
        ];

        public static bool TryGetMetadata(string key, out (string Key, string Name, int Order) metadata)
        {
            foreach (var item in All)
            {
                if (string.Equals(item.Key, key, StringComparison.OrdinalIgnoreCase))
                {
                    metadata = item;
                    return true;
                }
            }

            metadata = default;
            return false;
        }
    }
}
