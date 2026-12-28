using Kafgroup.Application.DTOs;

namespace Kafgroup.Application.Services
{
    public interface INavbarService
    {
        Task<NavbarAdminDashboardDto> GetAdminDashboardAsync(CancellationToken cancellationToken = default);
        Task<Dictionary<string, bool>> GetVisibilityMapAsync(CancellationToken cancellationToken = default);
        Task<NavbarToggleResultDto> SetMenuVisibilityAsync(string menuKey, bool isVisible, CancellationToken cancellationToken = default);
    }
}
