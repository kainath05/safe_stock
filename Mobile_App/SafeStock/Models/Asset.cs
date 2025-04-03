using System.ComponentModel.DataAnnotations;

namespace SafeStock.Models
{
    //KAB Innovations 
    //Winter 2025
    //App Dev 3
    //Description: Model for individual assets and its tracking status



    /// <summary>
    /// Represents a physical asset being tracked in the warehouse.
    /// Contains geolocation, movement, and geofence data.
    /// </summary>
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


        /// <summary>
        /// Indicates whether the asset is currently within the defined geofence.
        /// </summary>
        public bool IsWithinGeofence { get; set; }

        /// <summary>
        /// Indicates whether the asset has had any recent movement.
        /// </summary>
        public bool MovementDetected { get; set; }

        /// <summary>
        /// The last time the asset's data was updated.
        /// </summary>
        public DateTime LastTracked { get; set; }


        /// <summary>
        /// Foreign key linking the asset to its corresponding warehouse.
        /// </summary>
        public int WarehouseId { get; set; }

        /// <summary>
        /// The radius (in meters) of the geofenced area assigned to this asset.
        /// </summary>
        public double GeoFenceRadius { get; set; } = 50.0;


        /// <summary>
        /// Returns a human-readable status based on geofence and movement detection.
        /// </summary>
        public string Status
        {
            get
            {
                if (!IsWithinGeofence) return "Out of Geofenced area";
                if (MovementDetected) return "Movement Detected";
                return "Secure within the Geofenced area";
            }
        }



        /// <summary>
        /// Initializes the asset with the current timestamp for tracking.
        /// </summary>
        public Asset()
        {
            LastTracked = DateTime.Now;
        }


        /// <summary>
        /// Updates the asset's GPS location, movement status, and geofence status.
        /// Also updates the LastTracked timestamp.
        /// </summary>
        /// <param name="latitude">Latitude coordinate</param>
        /// <param name="longitude">Longitude coordinate</param>
        /// <param name="movementDetected">Whether movement was detected</param>
        /// <param name="isWithinGeofence">Whether the asset is within geofence</param>
        /// <exception cref="ArgumentException">Thrown when coordinates are invalid</exception>
        public void UpdateLocation(double latitude, double longitude, bool movementDetected, bool isWithinGeofence)
        {
            if (latitude < -90 || latitude > 90 || longitude < -180 || longitude > 180)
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
