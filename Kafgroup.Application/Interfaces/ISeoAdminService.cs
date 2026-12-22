using Kafgroup.Application.DTOs.Seo;

namespace Kafgroup.Application.Interfaces
{
    public interface ISeoAdminService
    {
        Task<List<SeoGroup>> LoadAllAsync();
        Task<List<SeoRow>> LoadAsync(string type);
        Task<SeoRow?> SaveAsync(SeoSaveRequest request);
    }
}
