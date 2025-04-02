using SafeStock.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SafeStock.Repos
{
    //KAB Innovations 
    //Winter 2025
    //App Dev 3
    //Description: Dummy data for climate data
    public static class ClimateRepository
    {
        public static List<ClimateData> GetClimateData()
        {
            return new List<ClimateData>
        {
            new ClimateData { DataId = 1, Temperature = 22.5, Humidity = 60, FanStatus = false, NoiseDetected = false, RecordedAt = DateTime.Now, WarehouseId = 1 },
        };
        }
    }
}
