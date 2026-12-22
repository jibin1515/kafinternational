using Kafgroup.Domain.Entities;

namespace Kafgroup.Application.DTOs
{
    public class SubsidiaryAdminIndexDto
    {
        public List<Subsidiary> Subsidiaries { get; set; } = [];
        public PageSetting? SubsidiariesPageSetting { get; set; }
    }

    public class SubsidiaryPublicPageDto
    {
        public bool IsArabic { get; set; }
        public PageSetting? PageBanner { get; set; }
        public List<Subsidiary> Subsidiaries { get; set; } = [];
    }
}
