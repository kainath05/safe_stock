using System;
using System.Collections.Generic;
using SafeStock.Models;

namespace SafeStock.Repos
{
    //KAB Innovations 
    //Winter 2025
    //App Dev 3
    //Description: Dummy data for assets
    public static class AssetRepository
    {
        public static List<Asset> GetAssets()
        {
            return new List<Asset>
            {
                new Asset { AssetId = 1, AssetName = "Asset X", Latitude = 37.7749, Longitude = -122.4194, IsWithinGeofence = true, MovementDetected = false, LastTracked = DateTime.Now, WarehouseId = 1 },
                new Asset { AssetId = 2, AssetName = "Asset Y", Latitude = 40.7128, Longitude = -74.0060, IsWithinGeofence = false, MovementDetected = true, LastTracked = DateTime.Now, WarehouseId = 1 }
            };
        }
    }
}
