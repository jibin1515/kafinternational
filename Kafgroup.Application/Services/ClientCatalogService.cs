using Kafgroup.Application.Common;
using Kafgroup.Application.DTOs;
using Kafgroup.Application.Interfaces;
using Kafgroup.Domain.Entities;

namespace Kafgroup.Application.Services
{
    public class ClientCatalogService : IClientCatalogService
    {
        private readonly ICmsRepository _repository;

        public ClientCatalogService(ICmsRepository repository)
        {
            _repository = repository;
        }

        public async Task<ClientAdminIndexDto> GetAdminIndexAsync(CancellationToken cancellationToken = default)
        {
            return new ClientAdminIndexDto
            {
                Clients = await _repository.GetOrderedListAsync<Client>(activeOnly: false, cancellationToken),
                ClientsPageSetting = await _repository.GetPageBySlugAsync("clients-partners", activeOnly: false, cancellationToken)
            };
        }

        public async Task<ClientPublicPageDto> GetPublicPageAsync(bool isArabic, CancellationToken cancellationToken = default)
        {
            var activeItems = await _repository.GetOrderedListAsync<Client>(activeOnly: true, cancellationToken);

            return new ClientPublicPageDto
            {
                IsArabic = isArabic,
                PageBanner = await _repository.GetPageBySlugAsync("clients-partners", activeOnly: true, cancellationToken),
                Partners = activeItems
                    .Where(x => ClientGroups.Normalize(x.Type) == ClientGroups.Partner)
                    .ToList(),
                Clients = activeItems
                    .Where(x => ClientGroups.Normalize(x.Type) == ClientGroups.Client)
                    .ToList()
            };
        }

        public Task<Client?> GetByIdAsync(int id, CancellationToken cancellationToken = default) =>
            _repository.GetByIdAsync<Client>(id, cancellationToken);

        public Task<Client> SaveAsync(Client entity, CancellationToken cancellationToken = default)
        {
            entity.Type = ClientGroups.Normalize(entity.Type);
            entity.Name ??= string.Empty;
            return _repository.SaveOrderedAsync(entity, cancellationToken);
        }

        public Task<Client?> DeleteAsync(int id, CancellationToken cancellationToken = default) =>
            _repository.DeleteWithOrderShiftAsync<Client>(id, cancellationToken);

        public Task<List<Client>> DeleteManyAsync(IEnumerable<int> ids, CancellationToken cancellationToken = default) =>
            _repository.DeleteManyWithOrderShiftAsync<Client>(ids, cancellationToken);

        public Task UpdateOrdersAsync(List<int> orderedIds, CancellationToken cancellationToken = default) =>
            _repository.UpdateDisplayOrdersAsync<Client>(orderedIds, cancellationToken);
    }
}
