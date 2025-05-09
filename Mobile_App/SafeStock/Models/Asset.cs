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
        /// Returns a human-readable status based on geofence and movement detection.
        /// </summary>
        public string Status =>
           MovementDetected ? "Movement Detected" :
           "Secure within the area";

        /// <summary>
        /// Initializes the asset with the current timestamp for tracking.
        /// </summary>
        public Asset()
        {
            LastTracked = DateTime.Now;
        }

        public event PropertyChangedEventHandler? PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string? name = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
        }
    }
}
