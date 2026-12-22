using Kafgroup.Domain.Entities;

namespace Kafgroup.Application.Interfaces
{
    public interface IProjectRepository : ICmsRepository
    {
        Task<List<Project>> GetProjectsWithDetailsAsync(bool activeOnly = false, CancellationToken cancellationToken = default);
        Task<Project?> GetProjectByIdAsync(int id, bool includeGallery = false, CancellationToken cancellationToken = default);
        Task<Project?> GetProjectBySlugAsync(string pageUrl, bool activeOnly = true, bool includeGallery = true, CancellationToken cancellationToken = default);
        Task<bool> IsProjectPageUrlTakenAsync(string pageUrl, int? excludeProjectId = null, CancellationToken cancellationToken = default);
        Task<Project?> GetFirstActiveProjectAsync(CancellationToken cancellationToken = default);

        Task<List<ProjectGalleryImage>> GetGalleryImagesByProjectIdAsync(int projectId, bool activeOnly = false, CancellationToken cancellationToken = default);
        Task<ProjectGalleryImage> SaveGalleryImageAsync(ProjectGalleryImage image, CancellationToken cancellationToken = default);
        Task<ProjectGalleryImage?> DeleteGalleryImageWithOrderShiftAsync(int imageId, CancellationToken cancellationToken = default);
        Task UpdateGalleryDisplayOrdersAsync(int projectId, List<int> orderedIds, CancellationToken cancellationToken = default);
    }
}
