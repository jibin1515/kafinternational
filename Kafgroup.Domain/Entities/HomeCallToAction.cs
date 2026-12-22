using Kafgroup.Domain.Entities.Common;

namespace Kafgroup.Domain.Entities
{
    public class HomeCallToAction : BaseEntity
    {
        public string? BackgroundImagePath { get; set; }
        public string? BackgroundImageAltText { get; set; }
        public string? SubTitle { get; set; }
        public string? SubTitleAr { get; set; }
        public string? Title { get; set; }
        public string? TitleAr { get; set; }
        public string? TitleHighlight { get; set; }
        public string? TitleHighlightAr { get; set; }
        public string? ButtonText { get; set; }
        public string? ButtonTextAr { get; set; }
        public string? ButtonLink { get; set; }
    }
}
