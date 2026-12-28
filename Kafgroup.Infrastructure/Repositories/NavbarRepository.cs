using Kafgroup.Application.Interfaces;
using Kafgroup.Domain.Entities;
using Kafgroup.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Kafgroup.Infrastructure.Repositories
{
    public class NavbarRepository : INavbarRepository
    {
        private readonly KafgroupDbContext _context;

        public NavbarRepository(KafgroupDbContext context)
        {
            _context = context;
        }

        public Task<List<NavbarSection>> GetAllAsync(CancellationToken cancellationToken = default) =>
            _context.NavbarSections
                .AsNoTracking()
                .OrderBy(x => x.DisplayOrder)
                .ThenBy(x => x.Id)
                .ToListAsync(cancellationToken);

        public async Task SetMenuActiveAsync(string menuKey, string menuName, int displayOrder, bool isActive, CancellationToken cancellationToken = default)
        {
            var setting = await _context.NavbarSections
                .FirstOrDefaultAsync(x => x.MenuKey == menuKey, cancellationToken);

            if (setting is null)
            {
                _context.NavbarSections.Add(new NavbarSection
                {
                    MenuKey = menuKey,
                    MenuName = menuName,
                    DisplayOrder = displayOrder,
                    IsActive = isActive
                });
            }
            else
            {
                setting.MenuName = menuName;
                setting.DisplayOrder = displayOrder;
                setting.IsActive = isActive;
            }

            await _context.SaveChangesAsync(cancellationToken);
        }
    }
}
