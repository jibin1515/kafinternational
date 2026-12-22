namespace Kafgroup.Application.Common
{
    public class RecaptchaOptions
    {
        public const string SectionName = "Recaptcha";

        public string? SiteKey { get; set; }
        public string? SecretKey { get; set; }

        public bool IsConfigured =>
            !string.IsNullOrWhiteSpace(SiteKey) && !string.IsNullOrWhiteSpace(SecretKey);

        public bool HasAnyKey =>
            !string.IsNullOrWhiteSpace(SiteKey) || !string.IsNullOrWhiteSpace(SecretKey);
    }
}
