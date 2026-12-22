using Kafgroup.Application.Interfaces;
using Kafgroup.Domain.Entities;
using Kafgroup.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Kafgroup.Infrastructure.Repositories
{
    public class HomepageRepository : EfCmsRepository, IHomepageRepository
    {
        public HomepageRepository(KafgroupDbContext context) : base(context)
        {
        }

        public Task<List<HomeSectionSetting>> GetSectionSettingsAsync(CancellationToken cancellationToken = default) =>
            Context.HomeSectionSettings
                .AsNoTracking()
                .OrderBy(x => x.DisplayOrder)
                .ToListAsync(cancellationToken);

        public async Task SetSectionActiveAsync(string sectionKey, string sectionName, int displayOrder, bool isActive, CancellationToken cancellationToken = default)
        {
            var setting = await Context.HomeSectionSettings
                .FirstOrDefaultAsync(x => x.SectionKey == sectionKey, cancellationToken);

            if (setting is null)
            {
                Context.HomeSectionSettings.Add(new HomeSectionSetting
                {
                    SectionKey = sectionKey,
                    SectionName = sectionName,
                    DisplayOrder = displayOrder,
                    IsActive = isActive
                });
            }
            else
            {
                setting.SectionName = sectionName;
                setting.DisplayOrder = displayOrder;
                setting.IsActive = isActive;
            }

            await Context.SaveChangesAsync(cancellationToken);
        }

        public async Task EnsureSectionSettingExistsAsync(string sectionKey, string sectionName, int displayOrder, CancellationToken cancellationToken = default)
        {
            var exists = await Context.HomeSectionSettings
                .AnyAsync(x => x.SectionKey == sectionKey, cancellationToken);

            if (!exists)
            {
                Context.HomeSectionSettings.Add(new HomeSectionSetting
                {
                    SectionKey = sectionKey,
                    SectionName = sectionName,
                    DisplayOrder = displayOrder,
                    IsActive = true
                });
                await Context.SaveChangesAsync(cancellationToken);
            }
        }

        public Task<List<Service>> GetHomeServicesListAsync(CancellationToken cancellationToken = default) =>
            Context.Services
                .AsNoTracking()
                .Where(x => x.IsActive && x.ShowOnHome)
                .OrderBy(x => x.DisplayOrder)
                .ThenBy(x => x.Id)
                .ToListAsync(cancellationToken);

        public Task<List<Project>> GetHomeProjectsListAsync(CancellationToken cancellationToken = default) =>
            Context.Projects
                .AsNoTracking()
                .Include(x => x.ProjectCategory)
                .Where(x => x.IsActive && x.ShowOnHome)
                .OrderBy(x => x.DisplayOrder)
                .ThenBy(x => x.Id)
                .ToListAsync(cancellationToken);

        public Task<List<NewsArticle>> GetHomeNewsListAsync(CancellationToken cancellationToken = default) =>
            Context.NewsArticles
                .AsNoTracking()
                .Where(x => x.IsActive && x.ShowOnHome)
                .OrderBy(x => x.DisplayOrder)
                .ThenByDescending(x => x.PublishedDate)
                .ToListAsync(cancellationToken);

        public Task<List<Client>> GetHomeClientsListAsync(CancellationToken cancellationToken = default) =>
            Context.Clients
                .AsNoTracking()
                .Where(x => x.IsActive && x.ShowOnHome)
                .OrderBy(x => x.DisplayOrder)
                .ThenBy(x => x.Id)
                .ToListAsync(cancellationToken);
    }
}
