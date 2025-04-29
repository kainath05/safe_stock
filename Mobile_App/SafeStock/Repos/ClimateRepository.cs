using SafeStock.Models;

namespace SafeStock.Repos
{
    //KAB Innovations 
    //Winter 2025
    //App Dev 3
    //Description: Dummy data for climate data

    /// <summary>
    /// Repository for retrieving test climate data.
    /// Used for simulating tracking during development.
    /// </summary>
    public static class ClimateRepository
    {
        /// <summary>
        /// Returns a list of test climate data
        /// </summary>
        /// <returns>List of hard coded climate data</returns>
        public static List<ClimateData> GetClimateData()
        {
            return new List<ClimateData>
        {
            new ClimateData { DataId = 1, Temperature = 22.5, Humidity = 60, FanStatus = false, NoiseDetected = false, RecordedAt = DateTime.Now, WarehouseId = 1 },
        };
        }
    }
}
