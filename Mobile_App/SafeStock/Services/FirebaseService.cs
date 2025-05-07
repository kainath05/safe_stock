using SafeStock.Config;
using SafeStock.Models;
using System.Net.Http.Json;

namespace SafeStock.Services
{
    public class FirebaseService
    {
        private readonly HttpClient _httpClient;
        private readonly string _dbUrl;

        /// <summary>
        /// Initializes the FirebaseService with configuration settings and prepares HttpClient for making requests to Firebase.
        /// </summary>
        /// <param name="settings">Configuration settings containing the Firebase Realtime Database URL.</param>
        public FirebaseService(Settings settings)
        {
            _httpClient = new HttpClient();
            _dbUrl = settings.FireBaseDbUrl.TrimEnd('/');
        }

        /// <summary>
        /// Retrieves the list of assets from the Firebase Realtime Database.
        /// </summary>
        /// <returns>A list of assets retrieved from Firebase.</returns>
        public async Task<List<Asset>> GetAssetsAsync()
        {
            var response = await _httpClient.GetAsync($"{_dbUrl}/assets.json");
            if (!response.IsSuccessStatusCode)
                return new List<Asset>();

            var data = await response.Content.ReadFromJsonAsync<Dictionary<string, Asset>>();
            return data?.Values.ToList() ?? new List<Asset>();
        }

        /// <summary>
        /// Adds or updates an asset in Firebase Realtime Database.
        /// It also updates the related warehouse's assets list in Firebase.
        /// </summary>
        /// <param name="asset">The asset to be added or updated.</param>
        /// <returns>An asynchronous task.</returns>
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

        /// <summary>
        /// Retrieves the list of warehouses from Firebase Realtime Database.
        /// </summary>
        /// <returns>A list of warehouses retrieved from Firebase.</returns>
        public async Task<List<Warehouse>> GetWarehousesAsync()
        {
            var response = await _httpClient.GetAsync($"{_dbUrl}/warehouses.json");
            if (!response.IsSuccessStatusCode)
                return new List<Warehouse>();

            var data = await response.Content.ReadFromJsonAsync<Dictionary<string, Warehouse>>();
            return data?.Values.ToList() ?? new List<Warehouse>();
        }

        /// <summary>
        /// Adds or updates a warehouse in Firebase Realtime Database.
        /// </summary>
        /// <param name="warehouse">The warehouse to be added or updated.</param>
        /// <returns>An asynchronous task.</returns>
        public async Task AddOrUpdateWarehouseAsync(Warehouse warehouse)
        {
            string key = $"warehouse_{warehouse.WarehouseId}";
            await _httpClient.PutAsJsonAsync($"{_dbUrl}/warehouses/{key}.json", warehouse);
        }

        /// <summary>
        /// Retrieves the role of a user from Firebase by their UID.
        /// </summary>
        /// <param name="uid">The unique identifier (UID) of the user.</param>
        /// <returns>The user's role if found, otherwise null.</returns>
        public async Task<string?> GetUserRoleAsync(string uid)
        {
            var response = await _httpClient.GetAsync($"{_dbUrl}/users/{uid}.json");
            if (!response.IsSuccessStatusCode)
                return null;

            var user = await response.Content.ReadFromJsonAsync<UserData>();
            return user?.Role;
        }

        /// <summary>
        /// Adds or updates the user's role in Firebase Realtime Database.
        /// </summary>
        /// <param name="uid">The unique identifier (UID) of the user.</param>
        /// <param name="email">The user's email address.</param>
        /// <param name="role">The role to be assigned to the user.</param>
        /// <returns>An asynchronous task.</returns>
        public async Task AddUserRoleAsync(string uid, string email, string role)
        {
            var userData = new UserData
            {
                Email = email,
                Role = role
            };

            await _httpClient.PutAsJsonAsync($"{_dbUrl}/users/{uid}.json", userData);
        }

        /// <summary>
        /// Represents the data of a user, including email and role.
        /// </summary>
        public class UserData
        {
            public string Email { get; set; }
            public string Role { get; set; }
        }
    }
}
