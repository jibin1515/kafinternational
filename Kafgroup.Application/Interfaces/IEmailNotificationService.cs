using Kafgroup.Domain.Entities;

namespace Kafgroup.Application.Interfaces
{
    public interface IEmailNotificationService
    {
        Task SendContactInquiryAlertAsync(ContactInquiry inquiry, string? fallbackAdminEmail, CancellationToken cancellationToken = default);
    }
}
