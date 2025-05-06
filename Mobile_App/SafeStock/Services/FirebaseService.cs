using SafeStock.Config;
using SafeStock.Models;
using System.Net.Http.Json;

namespace SafeStock.Services
{
    public class FirebaseService
    {
        private readonly HttpClient _httpClient;
        private readonly string _dbUrl;

        public FirebaseService(Settings settings)
        {
            _httpClient = new HttpClient();
            _dbUrl = settings.FireBaseDbUrl.TrimEnd('/');
        }

        public async Task<List<Asset>> GetAssetsAsync()
        {
            var response = await _httpClient.GetAsync($"{_dbUrl}/assets.json");
            if (!response.IsSuccessStatusCode)
                return new List<Asset>();

            var data = await response.Content.ReadFromJsonAsync<Dictionary<string, Asset>>();
            return data?.Values.ToList() ?? new List<Asset>();
        }

        public async Task AddOrUpdateAssetAsync(Asset asset)
        {
            string assetKey = $"asset_{asset.AssetId}";
            await _httpClient.PutAsJsonAsync($"{_dbUrl}/assets/{assetKey}.json", asset);

            var warehouseKey = $"warehouse_{asset.WarehouseId}";
            var warehouseResponse = await _httpClient.GetAsync($"{_dbUrl}/warehouses/{warehouseKey}.json");

            if (!warehouseResponse.IsSuccessStatusCode)
                return;

            var warehouse = await warehouseResponse.Content.ReadFromJsonAsync<Warehouse>();

            if (warehouse == null)
                return;

            if (warehouse.Assets == null)
                warehouse.Assets = new List<Asset>();

            //avoid duplicate entries
            var existingAsset = warehouse.Assets.FirstOrDefault(a => a.AssetId == asset.AssetId);
            if (existingAsset != null)
            {
                warehouse.Assets.Remove(existingAsset);
            }

            warehouse.Assets.Add(asset);
            await _httpClient.PutAsJsonAsync($"{_dbUrl}/warehouses/{warehouseKey}.json", warehouse);
        }


        public async Task<List<Warehouse>> GetWarehousesAsync()
        {
            var response = await _httpClient.GetAsync($"{_dbUrl}/warehouses.json");
            if (!response.IsSuccessStatusCode)
                return new List<Warehouse>();

            var data = await response.Content.ReadFromJsonAsync<Dictionary<string, Warehouse>>();
            return data?.Values.ToList() ?? new List<Warehouse>();
        }

        public async Task AddOrUpdateWarehouseAsync(Warehouse warehouse)
        {
            string key = $"warehouse_{warehouse.WarehouseId}";
            await _httpClient.PutAsJsonAsync($"{_dbUrl}/warehouses/{key}.json", warehouse);
        }

        public async Task<string?> GetUserRoleAsync(string uid)
        {
            var response = await _httpClient.GetAsync($"{_dbUrl}/users/{uid}.json");
            if (!response.IsSuccessStatusCode)
                return null;

            var user = await response.Content.ReadFromJsonAsync<UserData>();
            return user?.Role;
        }

        public async Task AddUserRoleAsync(string uid, string email, string role)
        {
            var userData = new UserData
            {
                Email = email,
                Role = role
            };

            await _httpClient.PutAsJsonAsync($"{_dbUrl}/users/{uid}.json", userData);
        }


        public class UserData
        {
            public string Email { get; set; }
            public string Role { get; set; }
        }



    }
}
