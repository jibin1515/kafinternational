using Kafgroup.Domain.Entities.Common;

namespace Kafgroup.Domain.Entities
{
    public class NewsGalleryImage : BaseEntity
    {
        public int NewsArticleId { get; set; }
        public NewsArticle? NewsArticle { get; set; }
        public string ImagePath { get; set; } = string.Empty;
        public string? AltText { get; set; }
        public int DisplayOrder { get; set; }
    }
}
