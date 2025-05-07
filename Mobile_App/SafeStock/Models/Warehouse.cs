using System.ComponentModel;
using System.Runtime.CompilerServices;
using System;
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
    public class Warehouse : INotifyPropertyChanged
    {
        private bool _doorSensorStatus;
        private bool _motionSensorStatus;
        private bool _securityAlert;
        private DateTime _lastUpdated;

        [Key]
        public int WarehouseId { get; set; }

        public bool DoorSensorStatus
        {
            get => _doorSensorStatus;
            set
            {
                if (_doorSensorStatus != value)
                {
                    _doorSensorStatus = value;
                    OnPropertyChanged();
                }
            }
        }

        public bool MotionSensorStatus
        {
            get => _motionSensorStatus;
            set
            {
                if (_motionSensorStatus != value)
                {
                    _motionSensorStatus = value;
                    OnPropertyChanged();
                }
            }
        }

        public bool SecurityAlert
        {
            get => _securityAlert;
            set
            {
                if (_securityAlert != value)
                {
                    _securityAlert = value;
                    OnPropertyChanged();
                }
            }
        }

        public DateTime LastUpdated
        {
            get => _lastUpdated;
            set
            {
                if (_lastUpdated != value)
                {
                    _lastUpdated = value;
                    OnPropertyChanged();
                }
            }
        }

        public List<Asset> Assets { get; set; } = new List<Asset>();
        public ClimateData ClimateData { get; set; } = new ClimateData();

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

        public event PropertyChangedEventHandler PropertyChanged;

        protected virtual void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
