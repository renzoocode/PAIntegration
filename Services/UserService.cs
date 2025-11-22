
// ============================================================
// FILE: Services/UserService.cs (UPDATED - With Local Storage)
// ============================================================
using ProjectApplication.Integration.Entities;
using ProjectApplication.Integration.Manager;

namespace ProjectApplication.webapi.Services
{
    public class UserService : IUserService
    {
        private readonly IReqresApiManager _apiManager;

        // Static in-memory storage for locally created users
        private static List<User> _localUsers = new List<User>();
        private static int _nextLocalId = 100; // Start from 100 to avoid conflict with Reqres IDs (1-12)

        public UserService(IReqresApiManager apiManager)
        {
            _apiManager = apiManager;
        }

        public async Task<List<User>> GetAllUsersAsync()
        {
            // Get users from Reqres API
            var apiUsers = await _apiManager.GetAllUsersAsync();

            // Combine with locally created users
            var allUsers = new List<User>();
            allUsers.AddRange(apiUsers);
            allUsers.AddRange(_localUsers);

            return allUsers;
        }

        public async Task<User?> GetUserByIdAsync(int id)
        {
            // First check local storage
            var localUser = _localUsers.FirstOrDefault(u => u.Id == id);
            if (localUser != null)
                return localUser;

            // If not found locally, try Reqres API
            return await _apiManager.GetUserByIdAsync(id);
        }

        public async Task<ApiCreateResponse?> CreateUserAsync(User user)
        {
            // Call Reqres API (for demonstration - shows POST works)
            var apiResponse = await _apiManager.CreateUserAsync(user);

            if (apiResponse != null)
            {
                // Also store locally so we can retrieve it later
                var newUser = new User
                {
                    Id = _nextLocalId++,
                    FirstName = user.FirstName,
                    LastName = user.LastName,
                    Email = $"{user.FirstName.ToLower()}.{user.LastName.ToLower()}@local.com",
                    Job = user.Job,
                    Avatar = "https://via.placeholder.com/128"
                };
                _localUsers.Add(newUser);

                // Return response with local ID
                return new ApiCreateResponse
                {
                    Id = newUser.Id.ToString(),
                    Name = $"{user.FirstName} {user.LastName}",
                    Job = user.Job,
                    CreatedAt = apiResponse.CreatedAt
                };
            }

            return null;
        }

        public async Task<ApiCreateResponse?> UpdateUserAsync(int id, User user)
        {
            // Check if it's a local user
            var localUser = _localUsers.FirstOrDefault(u => u.Id == id);
            if (localUser != null)
            {
                // Update local user
                localUser.FirstName = user.FirstName;
                localUser.LastName = user.LastName;
                localUser.Job = user.Job;

                return new ApiCreateResponse
                {
                    Id = id.ToString(),
                    Name = $"{user.FirstName} {user.LastName}",
                    Job = user.Job,
                    UpdatedAt = DateTime.UtcNow.ToString("o")
                };
            }

            // For Reqres users, call the API (won't actually persist)
            return await _apiManager.UpdateUserAsync(id, user);
        }

        public async Task<ApiCreateResponse?> PatchUserJobAsync(int id, string job)
        {
            // Check if it's a local user
            var localUser = _localUsers.FirstOrDefault(u => u.Id == id);
            if (localUser != null)
            {
                // Update local user's job
                localUser.Job = job;

                return new ApiCreateResponse
                {
                    Id = id.ToString(),
                    Job = job,
                    UpdatedAt = DateTime.UtcNow.ToString("o")
                };
            }

            // For Reqres users, call the API (won't actually persist)
            return await _apiManager.PatchUserAsync(id, new { job });
        }

        public async Task<bool> DeleteUserAsync(int id)
        {
            // Check if it's a local user
            var localUser = _localUsers.FirstOrDefault(u => u.Id == id);
            if (localUser != null)
            {
                _localUsers.Remove(localUser);
                return true;
            }

            // For Reqres users, call the API (won't actually delete from Reqres)
            return await _apiManager.DeleteUserAsync(id);
        }
    }
}