// ============================================================
// FILE: Services/SupplyItemService.cs (UPDATED - With Reqres API)
// ============================================================
using System.Text;
using Newtonsoft.Json;
using ProjectApplication.Integration.Entities;

namespace ProjectApplication.webapi.Services
{
    public class SupplyItemService : ISupplyItemService
    {
        private readonly HttpClient _httpClient;
        private const string BaseUrl = "https://reqres.in";
        private const string ApiKey = "reqres-free-v1";

        // Static in-memory storage for supply items
        private static List<SupplyItem> _supplyItems = new List<SupplyItem>
        {
            new SupplyItem { Id = 1, Name = "Surgical Masks", Category = "PPE", Quantity = 500, ReorderLevel = 100, ExpirationDate = DateTime.Now.AddMonths(12), Supplier = "MedSupply Co." },
            new SupplyItem { Id = 2, Name = "Latex Gloves", Category = "PPE", Quantity = 1000, ReorderLevel = 200, ExpirationDate = DateTime.Now.AddMonths(24), Supplier = "SafeHands Inc." },
            new SupplyItem { Id = 3, Name = "Syringes 5ml", Category = "Injection", Quantity = 50, ReorderLevel = 100, ExpirationDate = DateTime.Now.AddMonths(6), Supplier = "MedSupply Co." },
            new SupplyItem { Id = 4, Name = "Bandages", Category = "Wound Care", Quantity = 300, ReorderLevel = 50, ExpirationDate = DateTime.Now.AddMonths(36), Supplier = "HealFast Ltd." },
            new SupplyItem { Id = 5, Name = "Antiseptic Solution", Category = "Wound Care", Quantity = 80, ReorderLevel = 30, ExpirationDate = DateTime.Now.AddDays(45), Supplier = "CleanMed Corp." },
            new SupplyItem { Id = 6, Name = "IV Fluid Bags", Category = "IV Supplies", Quantity = 150, ReorderLevel = 50, ExpirationDate = DateTime.Now.AddMonths(18), Supplier = "FluidCare Inc." }
        };
        private static int _nextId = 7;

        public SupplyItemService(HttpClient httpClient)
        {
            _httpClient = httpClient;
            _httpClient.BaseAddress = new Uri(BaseUrl);

            // Clear existing headers to avoid duplicates
            if (!_httpClient.DefaultRequestHeaders.Contains("x-api-key"))
            {
                _httpClient.DefaultRequestHeaders.Add("x-api-key", ApiKey);
            }
        }

        // GET - Fetch all supply items (from local storage)
        public Task<List<SupplyItem>> GetAllSupplyItemsAsync()
        {
            return Task.FromResult(_supplyItems.ToList());
        }

        // GET - Fetch single supply item by ID
        public Task<SupplyItem?> GetSupplyItemByIdAsync(int id)
        {
            var item = _supplyItems.FirstOrDefault(x => x.Id == id);
            return Task.FromResult(item);
        }

        // POST - Create supply item (calls Reqres API + stores locally)
        public async Task<SupplyItemApiResponse?> AddSupplyItemAsync(SupplyItem item)
        {
            try
            {
                // Call Reqres API to demonstrate POST
                var payload = new
                {
                    name = item.Name,
                    category = item.Category,
                    quantity = item.Quantity,
                    supplier = item.Supplier
                };
                var json = JsonConvert.SerializeObject(payload);
                var content = new StringContent(json, Encoding.UTF8, "application/json");

                var response = await _httpClient.PostAsync("/api/unknown", content);
                var responseContent = await response.Content.ReadAsStringAsync();

                // Store locally regardless of API response
                item.Id = _nextId++;
                _supplyItems.Add(item);

                // Parse API response
                var apiResponse = JsonConvert.DeserializeObject<SupplyItemApiResponse>(responseContent);

                return new SupplyItemApiResponse
                {
                    Id = item.Id.ToString(),
                    Name = item.Name,
                    Category = item.Category,
                    CreatedAt = apiResponse?.CreatedAt ?? DateTime.UtcNow.ToString("o"),
                    Method = "POST",
                    Message = "Supply item created via Reqres API and stored locally"
                };
            }
            catch (Exception)
            {
                // If API fails, still store locally
                item.Id = _nextId++;
                _supplyItems.Add(item);

                return new SupplyItemApiResponse
                {
                    Id = item.Id.ToString(),
                    Name = item.Name,
                    Category = item.Category,
                    CreatedAt = DateTime.UtcNow.ToString("o"),
                    Method = "POST",
                    Message = "Supply item stored locally (API call failed)"
                };
            }
        }

        // PUT - Full update supply item (calls Reqres API + updates locally)
        public async Task<SupplyItemApiResponse?> UpdateSupplyItemAsync(SupplyItem item)
        {
            try
            {
                // Call Reqres API to demonstrate PUT
                var payload = new
                {
                    name = item.Name,
                    category = item.Category,
                    quantity = item.Quantity,
                    supplier = item.Supplier
                };
                var json = JsonConvert.SerializeObject(payload);
                var content = new StringContent(json, Encoding.UTF8, "application/json");

                var response = await _httpClient.PutAsync($"/api/unknown/{item.Id}", content);
                var responseContent = await response.Content.ReadAsStringAsync();

                // Update locally
                var existing = _supplyItems.FirstOrDefault(x => x.Id == item.Id);
                if (existing != null)
                {
                    existing.Name = item.Name;
                    existing.Category = item.Category;
                    existing.Quantity = item.Quantity;
                    existing.ReorderLevel = item.ReorderLevel;
                    existing.ExpirationDate = item.ExpirationDate;
                    existing.Supplier = item.Supplier;
                }

                var apiResponse = JsonConvert.DeserializeObject<SupplyItemApiResponse>(responseContent);

                return new SupplyItemApiResponse
                {
                    Id = item.Id.ToString(),
                    Name = item.Name,
                    Category = item.Category,
                    UpdatedAt = apiResponse?.UpdatedAt ?? DateTime.UtcNow.ToString("o"),
                    Method = "PUT",
                    Message = "Supply item updated via Reqres API and locally"
                };
            }
            catch (Exception)
            {
                // If API fails, still update locally
                var existing = _supplyItems.FirstOrDefault(x => x.Id == item.Id);
                if (existing != null)
                {
                    existing.Name = item.Name;
                    existing.Category = item.Category;
                    existing.Quantity = item.Quantity;
                    existing.ReorderLevel = item.ReorderLevel;
                    existing.ExpirationDate = item.ExpirationDate;
                    existing.Supplier = item.Supplier;
                }

                return new SupplyItemApiResponse
                {
                    Id = item.Id.ToString(),
                    Name = item.Name,
                    UpdatedAt = DateTime.UtcNow.ToString("o"),
                    Method = "PUT",
                    Message = "Supply item updated locally (API call failed)"
                };
            }
        }

        // PATCH - Partial update (quantity only) - calls Reqres API + updates locally
        public async Task<SupplyItemApiResponse?> PatchSupplyItemAsync(int id, int quantity)
        {
            try
            {
                // Call Reqres API to demonstrate PATCH
                var payload = new { quantity };
                var json = JsonConvert.SerializeObject(payload);
                var content = new StringContent(json, Encoding.UTF8, "application/json");

                var request = new HttpRequestMessage(HttpMethod.Patch, $"/api/unknown/{id}")
                {
                    Content = content
                };
                var response = await _httpClient.SendAsync(request);
                var responseContent = await response.Content.ReadAsStringAsync();

                // Update locally
                var existing = _supplyItems.FirstOrDefault(x => x.Id == id);
                if (existing != null)
                {
                    existing.Quantity = quantity;
                }

                var apiResponse = JsonConvert.DeserializeObject<SupplyItemApiResponse>(responseContent);

                return new SupplyItemApiResponse
                {
                    Id = id.ToString(),
                    Name = existing?.Name,
                    Quantity = quantity,
                    UpdatedAt = apiResponse?.UpdatedAt ?? DateTime.UtcNow.ToString("o"),
                    Method = "PATCH",
                    Message = "Supply item quantity patched via Reqres API and locally"
                };
            }
            catch (Exception)
            {
                var existing = _supplyItems.FirstOrDefault(x => x.Id == id);
                if (existing != null)
                {
                    existing.Quantity = quantity;
                }

                return new SupplyItemApiResponse
                {
                    Id = id.ToString(),
                    Quantity = quantity,
                    UpdatedAt = DateTime.UtcNow.ToString("o"),
                    Method = "PATCH",
                    Message = "Supply item patched locally (API call failed)"
                };
            }
        }

        // DELETE - Remove supply item (calls Reqres API + removes locally)
        public async Task<bool> DeleteSupplyItemAsync(int id)
        {
            try
            {
                // Call Reqres API to demonstrate DELETE
                var response = await _httpClient.DeleteAsync($"/api/unknown/{id}");

                // Remove locally
                var item = _supplyItems.FirstOrDefault(x => x.Id == id);
                if (item != null)
                {
                    _supplyItems.Remove(item);
                    return true;
                }
                return false;
            }
            catch (Exception)
            {
                // If API fails, still remove locally
                var item = _supplyItems.FirstOrDefault(x => x.Id == id);
                if (item != null)
                {
                    _supplyItems.Remove(item);
                    return true;
                }
                return false;
            }
        }
    }
}