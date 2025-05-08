using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Runtime.CompilerServices;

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
    public class Asset : INotifyPropertyChanged
    {
        [Key]
        public int AssetId { get; set; }

        [Required]
        public required string AssetName { get; set; }
        private double _latitude;
        public double Latitude
        {
            get => _latitude;
            set { _latitude = value; OnPropertyChanged(); }
        }

        private double _longitude;
        public double Longitude
        {
            get => _longitude;
            set { _longitude = value; OnPropertyChanged(); }
        }



        /// <summary>
        /// Indicates whether the asset is currently within the defined geofence.
        /// </summary>
        private bool _isWithinGeofence;
        public bool IsWithinGeofence
        {
            get => _isWithinGeofence;
            set { _isWithinGeofence = value; OnPropertyChanged(); OnPropertyChanged(nameof(Status)); }
        }

        /// <summary>
        /// Indicates whether the asset has had any recent movement.
        /// </summary>
        private bool _movementDetected;
        public bool MovementDetected
        {
            get => _movementDetected;
            set { _movementDetected = value; OnPropertyChanged(); OnPropertyChanged(nameof(Status)); }
        }

        /// <summary>
        /// The last time the asset's data was updated.
        /// </summary>
        private DateTime _lastTracked;
        public DateTime LastTracked
        {
            get => _lastTracked;
            set { _lastTracked = value; OnPropertyChanged(); }
        }


        /// <summary>
        /// Foreign key linking the asset to its corresponding warehouse.
        /// </summary>
        public int WarehouseId { get; set; }

        /// <summary>
        /// The radius (in meters) of the geofenced area assigned to this asset.
        /// </summary>
        private double _geoFenceRadius = 50.0;
        public double GeoFenceRadius
        {
            get => _geoFenceRadius;
            set { _geoFenceRadius = value; OnPropertyChanged(); }
        }


        /// <summary>
        /// Returns a human-readable status based on geofence and movement detection.
        /// </summary>
        public string Status =>
           !IsWithinGeofence ? "Out of Geofenced area" :
           MovementDetected ? "Movement Detected" :
           "Secure within the Geofenced area";

        public string? DeviceId { get; set; } // Match with Azure IoT Hub device ID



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

        public event PropertyChangedEventHandler? PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string? name = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
        }
    }
}
