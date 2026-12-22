using Kafgroup.Domain.Entities;

namespace Kafgroup.Application.DTOs
{
    public class ClientAdminIndexDto
    {
        public List<Client> Clients { get; set; } = [];
        public PageSetting? ClientsPageSetting { get; set; }
    }

    public class ClientPublicPageDto
    {
        public bool IsArabic { get; set; }
        public PageSetting? PageBanner { get; set; }
        public List<Client> Partners { get; set; } = [];
        public List<Client> Clients { get; set; } = [];
    }
}
