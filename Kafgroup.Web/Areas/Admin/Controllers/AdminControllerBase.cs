using Kafgroup.Application.Interfaces;
using Kafgroup.Application.Services;
using Kafgroup.Domain.Entities.Common;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Kafgroup.Web.Areas.Admin.Controllers
{
    public abstract class AdminControllerBase : Controller
    {
        protected readonly IFileStorageService FileStorage;

        protected AdminControllerBase(IFileStorageService fileStorage)
        {
            FileStorage = fileStorage;
        }

        protected async Task<string?> ResolveImageFileAsync(
            IFormFile? uploadedFile,
            string? existingPath,
            bool removeFlag,
            string folder,
            CancellationToken cancellationToken)
        {
            if (uploadedFile is not null && uploadedFile.Length > 0)
            {
                if (!FileStorage.IsAllowedImage(uploadedFile.FileName))
                {
                    return existingPath;
                }

                await using var stream = uploadedFile.OpenReadStream();
                var savedPath = await FileStorage.SaveFileAsync(stream, uploadedFile.FileName, folder, cancellationToken);
                FileStorage.DeleteFile(existingPath);
                return savedPath;
            }

            if (removeFlag)
            {
                FileStorage.DeleteFile(existingPath);
                return null;
            }

            return existingPath;
        }
    }
}
