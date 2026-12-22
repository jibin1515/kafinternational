using Kafgroup.Application.DTOs;
using Kafgroup.Application.Interfaces;
using Kafgroup.Domain.Entities;
using Kafgroup.Domain.Entities.Common;

namespace Kafgroup.Application.Services
{
    public class AboutService : IAboutService
    {
        private readonly ICmsRepository _repository;

        public AboutService(ICmsRepository repository)
        {
            _repository = repository;
        }

        public async Task<AboutAdminDashboardDto> GetAdminDashboardAsync(CancellationToken cancellationToken = default)
        {
            return new AboutAdminDashboardDto
            {
                Intro = await _repository.GetSingleAsync<AboutIntro>(cancellationToken),
                WhyChoose = await _repository.GetSingleAsync<AboutWhyChoose>(cancellationToken),
                WhyChooseItems = await _repository.GetOrderedListAsync<AboutWhyChooseItem>(false, cancellationToken),
                Foundation = await _repository.GetSingleAsync<AboutFoundation>(cancellationToken),
                FoundationItems = await _repository.GetOrderedListAsync<AboutFoundationItem>(false, cancellationToken),
                AboutPageSetting = await _repository.GetPageBySlugAsync("about", activeOnly: false, cancellationToken)
            };
        }

        public async Task<AboutPublicPageDto> GetPublicPageAsync(bool isArabic, CancellationToken cancellationToken = default)
        {
            var intro = await _repository.GetSingleAsync<AboutIntro>(cancellationToken);
            var whyChoose = await _repository.GetSingleAsync<AboutWhyChoose>(cancellationToken);
            var whyChooseItems = (whyChoose is not null && whyChoose.IsActive)
                ? await _repository.GetOrderedListAsync<AboutWhyChooseItem>(true, cancellationToken)
                : [];

            var foundation = await _repository.GetSingleAsync<AboutFoundation>(cancellationToken);
            var foundationItems = (foundation is not null && foundation.IsActive)
                ? await _repository.GetOrderedListAsync<AboutFoundationItem>(true, cancellationToken)
                : [];

            return new AboutPublicPageDto
            {
                IsArabic = isArabic,
                PageBanner = await _repository.GetPageBySlugAsync("about", activeOnly: true, cancellationToken),
                Intro = intro is not null && intro.IsActive ? intro : null,
                WhyChoose = whyChoose is not null && whyChoose.IsActive ? whyChoose : null,
                LeftWhyChooseItems = whyChooseItems.Where(x => !string.Equals(x.ColumnSide, "Right", StringComparison.OrdinalIgnoreCase)).ToList(),
                RightWhyChooseItems = whyChooseItems.Where(x => string.Equals(x.ColumnSide, "Right", StringComparison.OrdinalIgnoreCase)).ToList(),
                Foundation = foundation is not null && foundation.IsActive ? foundation : null,
                FoundationItems = foundationItems
            };
        }

        public async Task ToggleSectionAsync(string sectionKey, bool isActive, CancellationToken cancellationToken = default)
        {
            switch (sectionKey.Trim())
            {
                case "Intro":
                    await ToggleSingleAsync<AboutIntro>(isActive, cancellationToken);
                    break;
                case "WhyChoose":
                    await ToggleSingleAsync<AboutWhyChoose>(isActive, cancellationToken);
                    break;
                case "Foundation":
                    await ToggleSingleAsync<AboutFoundation>(isActive, cancellationToken);
                    break;
                default:
                    throw new ArgumentException($"Unknown about section key: {sectionKey}", nameof(sectionKey));
            }
        }

        public Task<T?> GetSingleSectionAsync<T>(CancellationToken cancellationToken = default) where T : BaseEntity =>
            _repository.GetSingleAsync<T>(cancellationToken);

        public Task SaveIntroAsync(AboutIntro entity, CancellationToken cancellationToken = default) =>
            _repository.UpsertSingleAsync(entity, cancellationToken);

        public Task SaveWhyChooseAsync(AboutWhyChoose entity, CancellationToken cancellationToken = default) =>
            _repository.UpsertSingleAsync(entity, cancellationToken);

        public Task SaveFoundationAsync(AboutFoundation entity, CancellationToken cancellationToken = default) =>
            _repository.UpsertSingleAsync(entity, cancellationToken);

        public Task<T?> GetOrderedItemByIdAsync<T>(int id, CancellationToken cancellationToken = default) where T : BaseEntity, IOrderedEntity =>
            _repository.GetByIdAsync<T>(id, cancellationToken);

        public Task<T> SaveOrderedItemAsync<T>(T entity, CancellationToken cancellationToken = default) where T : BaseEntity, IOrderedEntity =>
            _repository.SaveOrderedAsync(entity, cancellationToken);

        public Task<T?> DeleteOrderedItemAsync<T>(int id, CancellationToken cancellationToken = default) where T : BaseEntity, IOrderedEntity =>
            _repository.DeleteWithOrderShiftAsync<T>(id, cancellationToken);

        public Task UpdateDisplayOrdersAsync<T>(List<int> orderedIds, CancellationToken cancellationToken = default) where T : BaseEntity, IOrderedEntity =>
            _repository.UpdateDisplayOrdersAsync<T>(orderedIds, cancellationToken);

        private async Task ToggleSingleAsync<T>(bool isActive, CancellationToken cancellationToken) where T : BaseEntity, new()
        {
            var existing = await _repository.GetSingleAsync<T>(cancellationToken);
            if (existing is not null)
            {
                await _repository.ToggleActiveAsync<T>(existing.Id, isActive, cancellationToken);
                return;
            }

            await _repository.UpsertSingleAsync(new T { IsActive = isActive }, cancellationToken);
        }
    }
}
