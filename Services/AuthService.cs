// ========================================
// FILE: Services/AuthService.cs (NEW)
// ========================================
using ProjectApplication.Integration.Entities;
using ProjectApplication.Integration.Manager;

namespace ProjectApplication.webapi.Services
{
    public class AuthService : IAuthService
    {
        private readonly IReqresApiManager _apiManager;

        public AuthService(IReqresApiManager apiManager)
        {
            _apiManager = apiManager;
        }

        public async Task<LoginResponse> LoginAsync(string email, string password)
        {
            var request = new LoginRequest
            {
                Email = email,
                Password = password
            };
            return await _apiManager.LoginAsync(request);
        }
    }
}
