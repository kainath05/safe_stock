using Firebase.Database;
using Firebase.Database.Query;
using SafeStock.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace SafeStock.Services
{
    public class FirebaseService
    {
        private readonly FirebaseClient _firebaseClient;

        public FirebaseService(string databaseUrl, string authToken)
        {
            _firebaseClient = new FirebaseClient(
                databaseUrl,
                new FirebaseOptions
                {
                    AuthTokenAsyncFactory = () => Task.FromResult(authToken)
                });
        }

        public async Task<List<Asset>> GetAssetsAsync()
        {
            var assets = await _firebaseClient
                .Child("assets")
                .OnceAsync<Asset>();

            return assets.Select(a => a.Object).ToList();
        }

        public async Task AddOrUpdateAssetAsync(Asset asset)
        {
            await _firebaseClient
                .Child("assets")
                .Child(asset.AssetId.ToString())
                .PutAsync(asset);
        }

    }
}
