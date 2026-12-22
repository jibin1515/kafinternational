using Kafgroup.Domain.Entities;

namespace Kafgroup.Application.DTOs
{
    public class ProjectAdminIndexDto
    {
        public List<Project> Projects { get; set; } = [];
        public PageSetting? ProjectsPageSetting { get; set; }
    }

    public class ProjectPublicIndexDto
    {
        public bool IsArabic { get; set; }
        public PageSetting? PageBanner { get; set; }
        public List<Project> Projects { get; set; } = [];
    }

    public class ProjectPublicDetailsDto
    {
        public bool IsArabic { get; set; }
        public PageSetting? ProjectsPageBanner { get; set; }
        public Project Project { get; set; } = null!;
        public List<ProjectGalleryImage> GalleryImages { get; set; } = [];
    }
}
