using Kafgroup.Application.Interfaces;
using Kafgroup.Domain.Entities;
using Kafgroup.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Kafgroup.Infrastructure.Repositories
{
    public class ContactRepository : EfCmsRepository, IContactRepository
    {
        public ContactRepository(KafgroupDbContext context) : base(context)
        {
        }

        public Task<List<ContactInquiry>> GetInquiriesNewestFirstAsync(CancellationToken cancellationToken = default) =>
            Context.ContactInquiries
                .AsNoTracking()
                .OrderByDescending(i => i.CreatedDate)
                .ThenByDescending(i => i.Id)
                .ToListAsync(cancellationToken);

        public async Task MarkInquiryReadAsync(int id, CancellationToken cancellationToken = default)
        {
            var entity = await Context.ContactInquiries.FirstOrDefaultAsync(i => i.Id == id, cancellationToken);
            if (entity is null || entity.IsRead)
            {
                return;
            }

            entity.IsRead = true;
            await Context.SaveChangesAsync(cancellationToken);
        }
    }
}
