namespace Kafgroup.Application.Interfaces
{
    public interface IFileStorageService
    {
        Task<string> SaveFileAsync(Stream fileStream, string originalFileName, string subFolder, CancellationToken cancellationToken = default);
        void DeleteFile(string? relativeWebPath);
        bool IsAllowedImage(string fileName);
        bool IsAllowedVideo(string fileName);
    }
}
