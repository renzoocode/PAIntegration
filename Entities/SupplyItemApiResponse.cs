// ============================================================
// FILE: Entities/SupplyItemApiResponse.cs (NEW)
// Add this to your Entities folder
// ============================================================
using Newtonsoft.Json;

namespace ProjectApplication.Integration.Entities
{
    public class SupplyItemApiResponse
    {
        [JsonProperty("id")]
        public string? Id { get; set; }

        [JsonProperty("name")]
        public string? Name { get; set; }

        [JsonProperty("category")]
        public string? Category { get; set; }

        [JsonProperty("quantity")]
        public int Quantity { get; set; }

        [JsonProperty("createdAt")]
        public string? CreatedAt { get; set; }

        [JsonProperty("updatedAt")]
        public string? UpdatedAt { get; set; }

        // Extra fields for our response
        public string? Method { get; set; }
        public string? Message { get; set; }
    }
}