using SafeStock.Models;
using SafeStock.Services;

namespace SafeStock.Repos
{
    public class AssetRepositoryService
    {
        private readonly FirebaseService _firebaseService;

        public AssetRepositoryService(FirebaseService firebaseService)
        {
            _firebaseService = firebaseService;
        }

        /// <summary>
        /// Loads assets asynchronously from Firebase.
        /// </summary>
        public async Task<IEnumerable<Asset>> GetAssetsAsync()
        {
            try
            {
                var assets = await _firebaseService.GetAssetsAsync();
                return assets;
            }
            catch (Exception ex)
            {
                throw new Exception("Error loading assets from Firebase", ex);
            }
        }

        /// <summary>
        /// Adds a new asset to Firebase.
        /// </summary>
        public async Task AddOrUpdateAssetAsync(Asset asset)
        {
            try
            {
                await _firebaseService.AddOrUpdateAssetAsync(asset);
            }
            catch (Exception ex)
            {
                throw new Exception("Error adding/updating asset to Firebase", ex);
            }
        }
    }
}
