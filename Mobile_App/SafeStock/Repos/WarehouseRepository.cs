using SafeStock.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SafeStock.Repos
{
    public static class WarehouseRepository
    {
        public static List<Warehouse> GetInventoryItems()
        {
            return new List<Warehouse>
        {
            new Warehouse { WarehouseId = 1, DoorSensorStatus = false, MotionSensorStatus = true, SecurityAlert = false, SecurityStatus = "Secure", LastUpdated = DateTime.Now, },
            new Warehouse { WarehouseId = 2, DoorSensorStatus = true, MotionSensorStatus = false, SecurityAlert = true, SecurityStatus = "Secure", LastUpdated = DateTime.Today }
        };
        }
    }
}
