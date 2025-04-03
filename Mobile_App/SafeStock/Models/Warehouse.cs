using System.ComponentModel.DataAnnotations;

namespace SafeStock.Models
{
    //KAB Innovations 
    //Winter 2025
    //App Dev 3
    //Description: Model for warehouse data

    /// <summary>
    /// Represents a warehouse containing assets and security monitoring.
    /// </summary>
    public class Warehouse
    {
        [Key]
        public int WarehouseId { get; set; }

        public bool DoorSensorStatus { get; set; } 
        public bool MotionSensorStatus { get; set; }

        public bool SecurityAlert { get; set; } 
        public DateTime LastUpdated { get; set; }

        public List<Asset> Assets { get; set; } = new List<Asset>();
        public List<ClimateData> ClimateData { get; set; } = new List<ClimateData>();

        /// <summary>
        /// Updates the security status based on door and motion sensor inputs
        /// </summary>
        /// <param name="doorStatus">Indicates if the door sensor is activated (open)</param>
        /// <param name="motionStatus">Indicates if the motion sensor detects movement</param>
        public void UpdateSecurityStatus(bool doorStatus, bool motionStatus)
        {
            DoorSensorStatus = doorStatus;
            MotionSensorStatus = motionStatus;
            SecurityAlert = doorStatus || motionStatus;
            LastUpdated = DateTime.Now;
        }
    }
}
