namespace Kafgroup.Application.Common
{
    public static class ClientGroups
    {
        public const string Partner = "Partner";
        public const string Client = "Client";

        public static string Normalize(string? type) =>
            string.Equals(type?.Trim(), Partner, StringComparison.OrdinalIgnoreCase)
                ? Partner
                : Client;

        public static string GetDisplayLabel(string? type, bool isArabic = false) =>
            Normalize(type) == Partner
                ? (isArabic ? "شركاؤنا" : "Our Partners")
                : (isArabic ? "عملاؤنا" : "Our Clients");
    }
}
