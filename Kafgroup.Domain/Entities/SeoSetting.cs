namespace Kafgroup.Domain.Entities
{
    /// <summary>
    /// Site-wide SEO or tracking setting managed in Admin &gt; SEO (robots.txt, llms.txt, GA4, GTM, verification tags).
    /// </summary>
    public class SeoSetting
    {
        public int Id { get; set; }
        public string SettingKey { get; set; } = string.Empty;
        public string? SettingValue { get; set; }
    }
}
