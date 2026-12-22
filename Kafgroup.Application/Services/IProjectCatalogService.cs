using Kafgroup.Application.DTOs;
using Kafgroup.Domain.Entities;

namespace Kafgroup.Application.Services
{
    public interface IProjectCatalogService
    {
        Task<ProjectAdminIndexDto> GetAdminIndexAsync(CancellationToken cancellationToken = default);
        Task<ProjectPublicIndexDto> GetPublicListAsync(bool isArabic, CancellationToken cancellationToken = default);
        Task<ProjectPublicDetailsDto?> GetPublicDetailsBySlugAsync(string pageUrl, bool isArabic, CancellationToken cancellationToken = default);
        Task<Project?> GetPublicProjectByIdAsync(int id, CancellationToken cancellationToken = default);
        Task<Project?> GetFirstActiveProjectAsync(CancellationToken cancellationToken = default);

        Task<Project?> GetProjectByIdAsync(int id, bool includeGallery = false, CancellationToken cancellationToken = default);
        Task<bool> IsProjectPageUrlTakenAsync(string pageUrl, int? excludeProjectId = null, CancellationToken cancellationToken = default);
        Task<Project> SaveProjectAsync(Project project, CancellationToken cancellationToken = default);
        Task<Project?> DeleteProjectAsync(int id, CancellationToken cancellationToken = default);
        Task UpdateProjectOrdersAsync(List<int> orderedIds, CancellationToken cancellationToken = default);

        Task<List<ProjectGalleryImage>> GetGalleryImagesAsync(int projectId, CancellationToken cancellationToken = default);
        Task<ProjectGalleryImage?> GetGalleryImageByIdAsync(int id, CancellationToken cancellationToken = default);
        Task<ProjectGalleryImage> SaveGalleryImageAsync(ProjectGalleryImage image, CancellationToken cancellationToken = default);
        Task<ProjectGalleryImage?> DeleteGalleryImageAsync(int id, CancellationToken cancellationToken = default);
        Task UpdateGalleryImageOrdersAsync(int projectId, List<int> orderedIds, CancellationToken cancellationToken = default);
    }
}
