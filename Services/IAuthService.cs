// ========================================
// FILE: Services/IAuthService.cs (NEW)
// ========================================
using ProjectApplication.Integration.Entities;

namespace ProjectApplication.webapi.Services
{
    public interface IAuthService
    {
        Task<LoginResponse> LoginAsync(string email, string password);
    }
}