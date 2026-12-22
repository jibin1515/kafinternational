using Kafgroup.Application.DTOs;
using Kafgroup.Domain.Entities;

namespace Kafgroup.Application.Services
{
    public interface ISubsidiaryCatalogService
    {
        Task<SubsidiaryAdminIndexDto> GetAdminIndexAsync(CancellationToken cancellationToken = default);
        Task<SubsidiaryPublicPageDto> GetPublicPageAsync(bool isArabic, CancellationToken cancellationToken = default);
        Task<Subsidiary?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
        Task<Subsidiary> SaveAsync(Subsidiary entity, CancellationToken cancellationToken = default);
        Task<Subsidiary?> DeleteAsync(int id, CancellationToken cancellationToken = default);
        Task UpdateOrdersAsync(List<int> orderedIds, CancellationToken cancellationToken = default);
    }
}
