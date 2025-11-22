// ============================================================
// FILE: Services/IUserService.cs (UPDATED)
// ============================================================
using ProjectApplication.Integration.Entities;

namespace ProjectApplication.webapi.Services
{
    public interface IUserService
    {
        Task<List<User>> GetAllUsersAsync();
        Task<User?> GetUserByIdAsync(int id);
        Task<ApiCreateResponse?> CreateUserAsync(User user);
        Task<ApiCreateResponse?> UpdateUserAsync(int id, User user);
        Task<ApiCreateResponse?> PatchUserJobAsync(int id, string job);
        Task<bool> DeleteUserAsync(int id);
    }
}
