using Kafgroup.Domain.Entities;

namespace Kafgroup.Application.Services
{
    public interface ISmtpSettingService
    {
        Task<SmtpSetting?> GetByPurposeAsync(string purposeKey, CancellationToken cancellationToken = default);
        Task<SmtpSetting> SaveByPurposeAsync(SmtpSetting entity, CancellationToken cancellationToken = default);
    }
}
