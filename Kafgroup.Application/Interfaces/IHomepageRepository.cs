using Kafgroup.Domain.Entities;

namespace Kafgroup.Application.Interfaces
{
    public interface IHomepageRepository : ICmsRepository
    {
        Task<List<HomeSectionSetting>> GetSectionSettingsAsync(CancellationToken cancellationToken = default);
        Task SetSectionActiveAsync(string sectionKey, string sectionName, int displayOrder, bool isActive, CancellationToken cancellationToken = default);
        Task EnsureSectionSettingExistsAsync(string sectionKey, string sectionName, int displayOrder, CancellationToken cancellationToken = default);

        Task<List<Service>> GetHomeServicesListAsync(CancellationToken cancellationToken = default);
        Task<List<Project>> GetHomeProjectsListAsync(CancellationToken cancellationToken = default);
        Task<List<NewsArticle>> GetHomeNewsListAsync(CancellationToken cancellationToken = default);
        Task<List<Client>> GetHomeClientsListAsync(CancellationToken cancellationToken = default);
    }
}
