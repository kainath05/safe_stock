using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SafeStock.Models
{
    public class Asset
    {
        [Key]
        public int AssetId { get; set; }
        [Required]
        public required string AssetName { get; set; }
        [Required]
        public double Latitude { get; set; }
        [Required]
        public double Longitude { get; set; }

        public bool IsWithinGeofence { get; set; }

        public bool MovementDetected { get; set; }

        public DateTime LastTracked { get; set; }

        public int WarehouseId { get; set; }

        public double GeoFenceRadius { get; set; } = 50.0;

        public string Status
        {
            get
            {
                if (!IsWithinGeofence)
                {
                    return "Out of Geofenced area";
                }
                else if (MovementDetected)
                {
                    return "Movement Detected";
                }
                return "Secure within the Geofenced area";
            }
        }



        public Asset()
        {
            //Default is MinValue if not set
            LastTracked = DateTime.Now;
        }



        /// <summary>
        /// 
        /// </summary>
        /// <param name="latitude"></param>
        /// <param name="longitude"></param>
        /// <param name="movementDetected"></param>
        /// <param name="isWithinGeofence"></param>
        public void UpdateLocation(double latitude, double longitude, bool movementDetected, bool isWithinGeofence)
        {

            if(latitude < -90 || latitude > 90 || longitude < -180 || longitude > 180)
            {
                throw new ArgumentException("Invalid GPS coordinates.");
            }

            Latitude = latitude;
            Longitude = longitude;
            MovementDetected = movementDetected;
            IsWithinGeofence = isWithinGeofence;
            LastTracked = DateTime.Now;
        }
    }
}
