using Kafgroup.Application.Common;
using Kafgroup.Application.DTOs;
using Kafgroup.Application.Interfaces;
using Kafgroup.Domain.Entities;

namespace Kafgroup.Application.Services
{
    public class ProjectCatalogService : IProjectCatalogService
    {
        private readonly IProjectRepository _repository;

        public ProjectCatalogService(IProjectRepository repository)
        {
            _repository = repository;
        }

        public async Task<ProjectAdminIndexDto> GetAdminIndexAsync(CancellationToken cancellationToken = default)
        {
            return new ProjectAdminIndexDto
            {
                Projects = await _repository.GetProjectsWithDetailsAsync(activeOnly: false, cancellationToken),
                ProjectsPageSetting = await _repository.GetPageBySlugAsync("projects", activeOnly: false, cancellationToken)
            };
        }

        public async Task<ProjectPublicIndexDto> GetPublicListAsync(bool isArabic, CancellationToken cancellationToken = default)
        {
            return new ProjectPublicIndexDto
            {
                IsArabic = isArabic,
                PageBanner = await _repository.GetPageBySlugAsync("projects", activeOnly: true, cancellationToken),
                Projects = await _repository.GetProjectsWithDetailsAsync(activeOnly: true, cancellationToken)
            };
        }

        public async Task<ProjectPublicDetailsDto?> GetPublicDetailsBySlugAsync(string pageUrl, bool isArabic, CancellationToken cancellationToken = default)
        {
            var normalized = SlugHelper.Normalize(pageUrl);
            if (string.IsNullOrEmpty(normalized))
            {
                return null;
            }

            var project = await _repository.GetProjectBySlugAsync(normalized, activeOnly: true, includeGallery: true, cancellationToken);
            if (project is null)
            {
                return null;
            }

            return new ProjectPublicDetailsDto
            {
                IsArabic = isArabic,
                ProjectsPageBanner = await _repository.GetPageBySlugAsync("projects", activeOnly: true, cancellationToken),
                Project = project,
                GalleryImages = project.GalleryImages
                    .Where(g => g.IsActive)
                    .OrderBy(g => g.DisplayOrder)
                    .ThenBy(g => g.Id)
                    .ToList()
            };
        }

        public async Task<Project?> GetPublicProjectByIdAsync(int id, CancellationToken cancellationToken = default)
        {
            var project = await _repository.GetProjectByIdAsync(id, includeGallery: false, cancellationToken);
            return project is not null && project.IsActive ? project : null;
        }

        public Task<Project?> GetFirstActiveProjectAsync(CancellationToken cancellationToken = default) =>
            _repository.GetFirstActiveProjectAsync(cancellationToken);

        public Task<Project?> GetProjectByIdAsync(int id, bool includeGallery = false, CancellationToken cancellationToken = default) =>
            _repository.GetProjectByIdAsync(id, includeGallery, cancellationToken);

        public Task<bool> IsProjectPageUrlTakenAsync(string pageUrl, int? excludeProjectId = null, CancellationToken cancellationToken = default) =>
            _repository.IsProjectPageUrlTakenAsync(SlugHelper.Normalize(pageUrl), excludeProjectId, cancellationToken);

        public Task<Project> SaveProjectAsync(Project project, CancellationToken cancellationToken = default)
        {
            project.PageUrl = SlugHelper.Normalize(project.PageUrl);
            return _repository.SaveOrderedAsync(project, cancellationToken);
        }

        public Task<Project?> DeleteProjectAsync(int id, CancellationToken cancellationToken = default) =>
            _repository.DeleteWithOrderShiftAsync<Project>(id, cancellationToken);

        public Task UpdateProjectOrdersAsync(List<int> orderedIds, CancellationToken cancellationToken = default) =>
            _repository.UpdateDisplayOrdersAsync<Project>(orderedIds, cancellationToken);

        public Task<List<ProjectGalleryImage>> GetGalleryImagesAsync(int projectId, CancellationToken cancellationToken = default) =>
            _repository.GetGalleryImagesByProjectIdAsync(projectId, activeOnly: false, cancellationToken);

        public Task<ProjectGalleryImage?> GetGalleryImageByIdAsync(int id, CancellationToken cancellationToken = default) =>
            _repository.GetByIdAsync<ProjectGalleryImage>(id, cancellationToken);

        public Task<ProjectGalleryImage> SaveGalleryImageAsync(ProjectGalleryImage image, CancellationToken cancellationToken = default) =>
            _repository.SaveGalleryImageAsync(image, cancellationToken);

        public Task<ProjectGalleryImage?> DeleteGalleryImageAsync(int id, CancellationToken cancellationToken = default) =>
            _repository.DeleteGalleryImageWithOrderShiftAsync(id, cancellationToken);

        public Task UpdateGalleryImageOrdersAsync(int projectId, List<int> orderedIds, CancellationToken cancellationToken = default) =>
            _repository.UpdateGalleryDisplayOrdersAsync(projectId, orderedIds, cancellationToken);
    }
}
