// ========================================
// FILE: Services/IResourceService.cs (NEW)
// ========================================
using ProjectApplication.Integration.Entities;

namespace ProjectApplication.webapi.Services
{
    public interface IResourceService
    {
        Task<List<Resource>> GetAllResourcesAsync();
        Task<Resource?> GetResourceByIdAsync(int id);
    }
}