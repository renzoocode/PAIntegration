// ========================================
// FILE: Services/ResourceService.cs (NEW)
// ========================================
using ProjectApplication.Integration.Entities;
using ProjectApplication.Integration.Manager;

namespace ProjectApplication.webapi.Services
{
    public class ResourceService : IResourceService
    {
        private readonly IReqresApiManager _apiManager;

        public ResourceService(IReqresApiManager apiManager)
        {
            _apiManager = apiManager;
        }

        public async Task<List<Resource>> GetAllResourcesAsync()
        {
            return await _apiManager.GetAllResourcesAsync();
        }

        public async Task<Resource?> GetResourceByIdAsync(int id)
        {
            return await _apiManager.GetResourceByIdAsync(id);
        }
    }
}