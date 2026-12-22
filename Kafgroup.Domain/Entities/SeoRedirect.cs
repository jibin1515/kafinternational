namespace Kafgroup.Domain.Entities
{
    /// <summary>
    /// Redirect rule sending visitors and crawlers from an old path to a new path or external URL.
    /// </summary>
    public class SeoRedirect
    {
        public int Id { get; set; }
        public string FromPath { get; set; } = string.Empty;
        public string ToUrl { get; set; } = string.Empty;
        public bool Permanent { get; set; } = true;
        public bool IsActive { get; set; } = true;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
