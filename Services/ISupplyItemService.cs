using ProjectApplication.Integration.Entities;

namespace ProjectApplication.webapi.Services
{
    public interface ISupplyItemService
    {
        Task<List<SupplyItem>> GetAllSupplyItemsAsync();
        Task<SupplyItem?> GetSupplyItemByIdAsync(int id);
        Task<SupplyItemApiResponse?> AddSupplyItemAsync(SupplyItem item);
        Task<SupplyItemApiResponse?> UpdateSupplyItemAsync(SupplyItem item);        // PUT
        Task<SupplyItemApiResponse?> PatchSupplyItemAsync(int id, int quantity);    // PATCH
        Task<bool> DeleteSupplyItemAsync(int id);
    }
}