using Kafgroup.Application.DTOs;
using Kafgroup.Domain.Entities;

namespace Kafgroup.Application.Services
{
    public interface IClientCatalogService
    {
        Task<ClientAdminIndexDto> GetAdminIndexAsync(CancellationToken cancellationToken = default);
        Task<ClientPublicPageDto> GetPublicPageAsync(bool isArabic, CancellationToken cancellationToken = default);
        Task<Client?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
        Task<Client> SaveAsync(Client entity, CancellationToken cancellationToken = default);
        Task<Client?> DeleteAsync(int id, CancellationToken cancellationToken = default);
        Task<List<Client>> DeleteManyAsync(IEnumerable<int> ids, CancellationToken cancellationToken = default);
        Task UpdateOrdersAsync(List<int> orderedIds, CancellationToken cancellationToken = default);
    }
}
