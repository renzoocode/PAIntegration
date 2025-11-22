// ========================================
// FILE: Manager/ReqresApiManager.cs (NEW)
// ========================================
using System.Text;
using Newtonsoft.Json;
using ProjectApplication.Integration.Entities;

namespace ProjectApplication.Integration.Manager
{
    public class ReqresApiManager : IReqresApiManager
    {
        private readonly HttpClient _httpClient;
        private const string BaseUrl = "https://reqres.in";
        private const string ApiKey = "reqres-free-v1";

        public ReqresApiManager(HttpClient httpClient)
        {
            _httpClient = httpClient;
            _httpClient.BaseAddress = new Uri(BaseUrl);
            // Add the API key header to all requests
            _httpClient.DefaultRequestHeaders.Add("x-api-key", ApiKey);
        }

        #region Authentication

        public async Task<LoginResponse> LoginAsync(LoginRequest request)
        {
            var json = JsonConvert.SerializeObject(request);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            var response = await _httpClient.PostAsync("/api/login", content);
            var responseContent = await response.Content.ReadAsStringAsync();

            if (response.IsSuccessStatusCode)
            {
                return JsonConvert.DeserializeObject<LoginResponse>(responseContent)
                    ?? new LoginResponse { Error = "Unknown error" };
            }

            var error = JsonConvert.DeserializeObject<LoginResponse>(responseContent);
            return new LoginResponse { Error = error?.Error ?? "Login failed" };
        }

        #endregion

        #region Users - GET, POST, PUT, PATCH, DELETE

        public async Task<List<User>> GetAllUsersAsync()
        {
            var users = new List<User>();
            int page = 1;

            // Fetch all pages
            while (true)
            {
                var response = await _httpClient.GetAsync($"/api/users?page={page}");
                if (!response.IsSuccessStatusCode) break;

                var content = await response.Content.ReadAsStringAsync();
                var result = JsonConvert.DeserializeObject<ApiResponse<List<User>>>(content);

                if (result?.Data == null || result.Data.Count == 0) break;

                users.AddRange(result.Data);
                if (page >= result.TotalPages) break;
                page++;
            }

            return users;
        }

        public async Task<User?> GetUserByIdAsync(int id)
        {
            var response = await _httpClient.GetAsync($"/api/users/{id}");
            if (!response.IsSuccessStatusCode) return null;

            var content = await response.Content.ReadAsStringAsync();
            var result = JsonConvert.DeserializeObject<SingleApiResponse<User>>(content);
            return result?.Data;
        }

        // POST - Create
        public async Task<ApiCreateResponse?> CreateUserAsync(User user)
        {
            var payload = new { name = $"{user.FirstName} {user.LastName}", job = user.Job };
            var json = JsonConvert.SerializeObject(payload);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            var response = await _httpClient.PostAsync("/api/users", content);
            if (!response.IsSuccessStatusCode) return null;

            var responseContent = await response.Content.ReadAsStringAsync();
            return JsonConvert.DeserializeObject<ApiCreateResponse>(responseContent);
        }

        // PUT - Full Update
        public async Task<ApiCreateResponse?> UpdateUserAsync(int id, User user)
        {
            var payload = new { name = $"{user.FirstName} {user.LastName}", job = user.Job };
            var json = JsonConvert.SerializeObject(payload);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            var response = await _httpClient.PutAsync($"/api/users/{id}", content);
            if (!response.IsSuccessStatusCode) return null;

            var responseContent = await response.Content.ReadAsStringAsync();
            return JsonConvert.DeserializeObject<ApiCreateResponse>(responseContent);
        }

        // PATCH - Partial Update
        public async Task<ApiCreateResponse?> PatchUserAsync(int id, object data)
        {
            var json = JsonConvert.SerializeObject(data);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            var request = new HttpRequestMessage(HttpMethod.Patch, $"/api/users/{id}")
            {
                Content = content
            };

            var response = await _httpClient.SendAsync(request);
            if (!response.IsSuccessStatusCode) return null;

            var responseContent = await response.Content.ReadAsStringAsync();
            return JsonConvert.DeserializeObject<ApiCreateResponse>(responseContent);
        }

        // DELETE
        public async Task<bool> DeleteUserAsync(int id)
        {
            var response = await _httpClient.DeleteAsync($"/api/users/{id}");
            return response.IsSuccessStatusCode;
        }

        #endregion

        #region Resources - GET

        public async Task<List<Resource>> GetAllResourcesAsync()
        {
            var response = await _httpClient.GetAsync("/api/unknown");
            if (!response.IsSuccessStatusCode) return new List<Resource>();

            var content = await response.Content.ReadAsStringAsync();
            var result = JsonConvert.DeserializeObject<ApiResponse<List<Resource>>>(content);
            return result?.Data ?? new List<Resource>();
        }

        public async Task<Resource?> GetResourceByIdAsync(int id)
        {
            var response = await _httpClient.GetAsync($"/api/unknown/{id}");
            if (!response.IsSuccessStatusCode) return null;

            var content = await response.Content.ReadAsStringAsync();
            var result = JsonConvert.DeserializeObject<SingleApiResponse<Resource>>(content);
            return result?.Data;
        }

        #endregion
    }
}