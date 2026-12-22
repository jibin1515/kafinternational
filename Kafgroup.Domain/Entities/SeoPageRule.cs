namespace Kafgroup.Domain.Entities
{
    /// <summary>
    /// Indexing and canonical rules for a single public page, keyed by its URL path ("/" for home).
    /// </summary>
    public class SeoPageRule
    {
        public int Id { get; set; }
        public string Path { get; set; } = string.Empty;
        public bool NoIndex { get; set; }
        public bool ExcludeFromSitemap { get; set; }
        public string? CanonicalUrl { get; set; }
    }
}
