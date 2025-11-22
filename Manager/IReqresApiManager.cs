// ========================================
// FILE: Manager/IReqresApiManager.cs (NEW)
// ========================================
using ProjectApplication.Integration.Entities;

namespace ProjectApplication.Integration.Manager
{
    public interface IReqresApiManager
    {
        // Authentication
        Task<LoginResponse> LoginAsync(LoginRequest request);

        // Users - GET, POST, PUT, PATCH, DELETE
        Task<List<User>> GetAllUsersAsync();
        Task<User?> GetUserByIdAsync(int id);
        Task<ApiCreateResponse?> CreateUserAsync(User user);
        Task<ApiCreateResponse?> UpdateUserAsync(int id, User user);      // PUT
        Task<ApiCreateResponse?> PatchUserAsync(int id, object data);     // PATCH
        Task<bool> DeleteUserAsync(int id);

        // Resources - GET only
        Task<List<Resource>> GetAllResourcesAsync();
        Task<Resource?> GetResourceByIdAsync(int id);
    }
}