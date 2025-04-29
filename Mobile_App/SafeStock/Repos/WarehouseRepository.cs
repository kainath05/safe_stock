using SafeStock.Models;
using SafeStock.Repos;

//KAB Innovations 
//Winter 2025
//App Dev 3
//Description: Dummy data for warehouse data

/// <summary>
/// Repository for retrieving test warehouse data.
/// Used for simulating tracking during development.
/// </summary>
public static class WarehouseRepository
{
    /// <summary>
    /// Returns a list of test warehouse data
    /// </summary>
    /// <returns>List of hard coded warehouse data</returns>
    public static List<Warehouse> GetWarehouses()
    {
        var warehouses = new List<Warehouse>
        {
            new Warehouse { WarehouseId = 1, DoorSensorStatus = false, MotionSensorStatus = false, SecurityAlert = false, LastUpdated = DateTime.Now },
        };

        var assets = AssetRepository.GetAssets();
        foreach (var warehouse in warehouses)
        {
            warehouse.Assets = assets.Where(a => a.WarehouseId == warehouse.WarehouseId).ToList();
        }
        var climate = ClimateRepository.GetClimateData();
        foreach(var warehouse in warehouses)
        {
            warehouse.ClimateData = climate.Where(a => a.WarehouseId == warehouse.WarehouseId).ToList();
        }

        return warehouses;
    }
}
