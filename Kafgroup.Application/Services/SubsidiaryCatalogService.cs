using Kafgroup.Application.DTOs;
using Kafgroup.Application.Interfaces;
using Kafgroup.Domain.Entities;

namespace Kafgroup.Application.Services
{
    public class SubsidiaryCatalogService : ISubsidiaryCatalogService
    {
        private readonly ICmsRepository _repository;

        public SubsidiaryCatalogService(ICmsRepository repository)
        {
            _repository = repository;
        }

        public async Task<SubsidiaryAdminIndexDto> GetAdminIndexAsync(CancellationToken cancellationToken = default)
        {
            return new SubsidiaryAdminIndexDto
            {
                Subsidiaries = await _repository.GetOrderedListAsync<Subsidiary>(activeOnly: false, cancellationToken),
                SubsidiariesPageSetting = await _repository.GetPageBySlugAsync("subsidiaries", activeOnly: false, cancellationToken)
            };
        }

        public async Task<SubsidiaryPublicPageDto> GetPublicPageAsync(bool isArabic, CancellationToken cancellationToken = default)
        {
            return new SubsidiaryPublicPageDto
            {
                IsArabic = isArabic,
                PageBanner = await _repository.GetPageBySlugAsync("subsidiaries", activeOnly: true, cancellationToken),
                Subsidiaries = await _repository.GetOrderedListAsync<Subsidiary>(activeOnly: true, cancellationToken)
            };
        }

        public Task<Subsidiary?> GetByIdAsync(int id, CancellationToken cancellationToken = default) =>
            _repository.GetByIdAsync<Subsidiary>(id, cancellationToken);

        public Task<Subsidiary> SaveAsync(Subsidiary entity, CancellationToken cancellationToken = default) =>
            _repository.SaveOrderedAsync(entity, cancellationToken);

        public Task<Subsidiary?> DeleteAsync(int id, CancellationToken cancellationToken = default) =>
            _repository.DeleteWithOrderShiftAsync<Subsidiary>(id, cancellationToken);

        public Task UpdateOrdersAsync(List<int> orderedIds, CancellationToken cancellationToken = default) =>
            _repository.UpdateDisplayOrdersAsync<Subsidiary>(orderedIds, cancellationToken);
    }
}
