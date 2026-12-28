using Kafgroup.Domain.Entities;

namespace Kafgroup.Application.Interfaces
{
    public interface INavbarRepository
    {
        Task<List<NavbarSection>> GetAllAsync(CancellationToken cancellationToken = default);
        Task SetMenuActiveAsync(string menuKey, string menuName, int displayOrder, bool isActive, CancellationToken cancellationToken = default);
    }
}
