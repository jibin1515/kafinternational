namespace Kafgroup.Application.Common
{
    public static class StandardPages
    {
        public const string HomeSlug = "index";

        public sealed record StandardPageDefinition(
            string Slug,
            string Name,
            string BannerTitle,
            string BannerTitleAr,
            string DefaultSeoTitle,
            string DefaultSeoTitleAr,
            string DefaultSeoDescription,
            string DefaultSeoDescriptionAr,
            bool IsPermanent = false);

        public static readonly IReadOnlyList<StandardPageDefinition> Definitions =
        [
            new(
                HomeSlug,
                "Home",
                "Home",
                "الرئيسية",
                "KAF International | Premier Engineering & Contracting Solutions",
                "شركة كاف الدولية | حلول هندسية ومقاولات رائدة",
                "KAF International delivers integrated engineering, contracting, civil infrastructure, and industrial solutions with world-class quality and safety.",
                "تقدم شركة كاف الدولية حلولاً متكاملة في الهندسة والمقاولات والبنية التحتية والمشاريع الصناعية وفق أعلى معايير الجودة والسلامة.",
                IsPermanent: true),
            new(
                "about",
                "About Us",
                "About Us",
                "من نحن",
                "About Us | KAF International",
                "من نحن | شركة كاف الدولية",
                "Discover KAF International's corporate foundation, leadership values, decades of industry expertise, and commitment to excellence.",
                "تعرّف على أسس شركة كاف الدولية وقيمها المؤسسية وخبراتها الممتدة والتزامها بالتميز الهندسي."),
            new(
                "services",
                "Services",
                "Services",
                "خدماتنا",
                "Services | KAF International",
                "خدماتنا | شركة كاف الدولية",
                "Explore KAF International's specialized engineering, civil works, electromechanical, and turnkey contracting services.",
                "استكشف خدمات شركة كاف الدولية المتخصصة في الهندسة والأعمال المدنية والكهروميكانيكية والمقاولات المتكاملة."),
            new(
                "projects",
                "Projects",
                "Projects",
                "مشاريعنا",
                "Projects | KAF International",
                "مشاريعنا | شركة كاف الدولية",
                "View completed, ongoing, and landmark infrastructure projects delivered by KAF International.",
                "استعرض المشاريع المنجزة والجارية ومشاريع البنية التحتية الرائدة التي نفذتها شركة كاف الدولية."),
            new(
                "subsidiaries",
                "Subsidiaries",
                "Subsidiaries",
                "الشركات التابعة",
                "Subsidiaries | KAF International",
                "الشركات التابعة | شركة كاف الدولية",
                "Meet KAF International's specialized subsidiary companies operating across construction, engineering, and industrial sectors.",
                "تعرّف على الشركات التابعة لشركة كاف الدولية العاملة في قطاعات الإنشاءات والهندسة والصناعة."),
            new(
                "clients-partners",
                "Clients & Partners",
                "Clients & Partners",
                "العملاء والشركاء",
                "Clients & Partners | KAF International",
                "العملاء والشركاء | شركة كاف الدولية",
                "Trusted by government authorities, leading enterprises, and strategic global technology partners.",
                "شريك موثوق للجهات الحكومية والشركات الرائدة والشركاء الاستراتيجيين العالميين."),
            new(
                "news",
                "News",
                "News",
                "الأخبار",
                "News & Updates | KAF International",
                "الأخبار والمستجدات | شركة كاف الدولية",
                "Read the latest announcements, project milestones, and corporate updates from KAF International.",
                "اطلع على أحدث الأخبار وإنجازات المشاريع والمستجدات المؤسسية من شركة كاف الدولية."),
            new(
                "contact",
                "Contact Us",
                "Contact Us",
                "اتصل بنا",
                "Contact Us | KAF International",
                "اتصل بنا | شركة كاف الدولية",
                "Connect with KAF International's corporate office and submit project, partnership, or general inquiries.",
                "تواصل مع المقر الرئيسي لشركة كاف الدولية وأرسل استفسارات المشاريع والشراكات.")
        ];

        public static string NormalizeSlug(string? slug)
        {
            var cleaned = (slug ?? string.Empty).Trim().Trim('/').ToLowerInvariant();
            return cleaned;
        }

        public static bool IsHomeSlug(string? slug)
        {
            if (string.IsNullOrWhiteSpace(slug))
            {
                return false;
            }

            var trimmed = slug.Trim();
            return trimmed == "/" || string.Equals(NormalizeSlug(trimmed), HomeSlug, StringComparison.OrdinalIgnoreCase);
        }

        public static StandardPageDefinition? FindBySlug(string? slug)
        {
            var normalized = IsHomeSlug(slug) ? HomeSlug : NormalizeSlug(slug);
            return Definitions.FirstOrDefault(x => string.Equals(x.Slug, normalized, StringComparison.OrdinalIgnoreCase));
        }

        public static string GetPublicUrl(string? slug)
        {
            var normalized = NormalizeSlug(slug);
            return string.IsNullOrEmpty(normalized) || normalized == HomeSlug ? "/" : $"/{normalized}";
        }
    }
}
