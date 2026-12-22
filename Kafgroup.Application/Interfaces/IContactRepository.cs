using Kafgroup.Domain.Entities;

namespace Kafgroup.Application.Interfaces
{
    public interface IContactRepository : ICmsRepository
    {
        Task<List<ContactInquiry>> GetInquiriesNewestFirstAsync(CancellationToken cancellationToken = default);
        Task MarkInquiryReadAsync(int id, CancellationToken cancellationToken = default);
    }
}
