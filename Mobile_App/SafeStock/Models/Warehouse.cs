using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SafeStock.Models
{
    public class Warehouse
    {
        [Key]
        public int WarehouseId { get; set; }

        public bool DoorSensorStatus { get; set; } 
        public bool MotionSensorStatus { get; set; }

        public bool SecurityAlert { get; set; } 
        public DateTime LastUpdated { get; set; }

        // Navigation Properties
        public List<Asset> Assets { get; set; } = new List<Asset>();
        public ClimateData Climates { get; set; } = new ClimateData();

        /// <summary>
        /// 
        /// </summary>
        /// <param name="doorStatus"></param>
        /// <param name="motionStatus"></param>
        public void UpdateSecurityStatus(bool doorStatus, bool motionStatus)
        {
            DoorSensorStatus = doorStatus;
            MotionSensorStatus = motionStatus;
            SecurityAlert = doorStatus || motionStatus;
            LastUpdated = DateTime.Now;
        }
    }
}
