namespace Kafgroup.Domain.Entities
{
    /// <summary>
    /// Site-wide social sharing configuration (default image, site name, X handle, optional Facebook App credentials).
    /// </summary>
    public class SocialSetting
    {
        public const string OgDefaultImage = "social.og_default_image";
        public const string OgSiteName = "social.og_site_name";
        public const string TwitterHandle = "social.twitter_handle";
        public const string FacebookAppId = "social.facebook_app_id";
        public const string FacebookAppSecret = "social.facebook_app_secret";

        public int Id { get; set; }
        public string Key { get; set; } = string.Empty;
        public string? Value { get; set; }
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
    }
}
