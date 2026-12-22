using Kafgroup.Domain.Entities.Common;

namespace Kafgroup.Domain.Entities
{
    public class AdminAccount : BaseEntity
    {
        public string Email { get; set; } = string.Empty;
        public string DisplayName { get; set; } = string.Empty;
        public string PasswordHash { get; set; } = string.Empty;
        public string PasswordSalt { get; set; } = string.Empty;
        public DateTime? PasswordChangedDate { get; set; }
    }
}
