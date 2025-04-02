using SafeStock.Models;
using SafeStock.Repos;

public static class WarehouseRepository
{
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

        return warehouses;
    }
}
