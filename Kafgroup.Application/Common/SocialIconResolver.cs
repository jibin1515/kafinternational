namespace Kafgroup.Application.Common
{
    public static class SocialIconResolver
    {
        public static readonly IReadOnlyList<(string[] Keywords, string IconClass)> Mappings =
        [
            (["instagram", "insta"], "ri-instagram-line"),
            (["facebook", "fb"], "ri-facebook-fill"),
            (["linkedin"], "ri-linkedin-fill"),
            (["twitter"], "ri-twitter-fill"),
            (["youtube", "yt"], "ri-youtube-fill"),
            (["tiktok", "tik tok"], "ri-tiktok-fill"),
            (["whatsapp", "wa"], "ri-whatsapp-fill"),
            (["snapchat", "snap"], "ri-snapchat-fill"),
            (["threads"], "ri-threads-fill"),
            (["telegram"], "ri-telegram-fill"),
            (["pinterest"], "ri-pinterest-fill"),
            (["github"], "ri-github-fill"),
            (["behance"], "ri-behance-fill"),
            (["dribbble"], "ri-dribbble-fill"),
            (["discord"], "ri-discord-fill"),
            (["reddit"], "ri-reddit-fill"),
            (["vimeo"], "ri-vimeo-fill"),
            (["skype"], "ri-skype-fill"),
            (["wechat"], "ri-wechat-fill"),
            (["line"], "ri-line-fill"),
            (["x"], "ri-twitter-x-fill")
        ];

        public static string ResolveIconClass(string? platformName)
        {
            if (string.IsNullOrWhiteSpace(platformName))
            {
                return "ri-global-line";
            }

            var normalized = platformName.Trim().ToLowerInvariant();
            if (normalized == "x" || normalized == "x.com" || normalized == "x / twitter" || normalized == "twitter / x")
            {
                return "ri-twitter-x-fill";
            }

            foreach (var (keywords, iconClass) in Mappings)
            {
                foreach (var keyword in keywords)
                {
                    if (keyword.Length <= 2)
                    {
                        if (string.Equals(normalized, keyword, StringComparison.OrdinalIgnoreCase))
                        {
                            return iconClass;
                        }
                    }
                    else if (normalized.Contains(keyword, StringComparison.OrdinalIgnoreCase))
                    {
                        return iconClass;
                    }
                }
            }

            return "ri-global-line";
        }
    }
}
