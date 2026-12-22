namespace Kafgroup.Application.Interfaces
{
    public interface IRecaptchaVerifier
    {
        Task<bool> VerifyTokenAsync(string? token, string? remoteIp, CancellationToken cancellationToken = default);
    }
}
