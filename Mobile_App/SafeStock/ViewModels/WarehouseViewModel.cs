using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using SafeStock.Models;
using SafeStock.Repos;

namespace SafeStock.ViewModels
{
    public class WarehouseViewModel : INotifyPropertyChanged
    {
        private readonly Warehouse _warehouse;

        public int WarehouseId => _warehouse.WarehouseId;

        public bool DoorSensorStatus
        {
            get => _warehouse.DoorSensorStatus;
            set
            {
                if (_warehouse.DoorSensorStatus != value)
                {
                    _warehouse.UpdateSecurityStatus(value, MotionSensorStatus);
                    UpdateDependentProperties();
                }
            }
        }

        public bool MotionSensorStatus
        {
            get => _warehouse.MotionSensorStatus;
            set
            {
                if (_warehouse.MotionSensorStatus != value)
                {
                    _warehouse.UpdateSecurityStatus(DoorSensorStatus, value);
                    UpdateDependentProperties();
                }
            }
        }

        public string SecurityStatus => _warehouse.SecurityStatus;
        public bool SecurityAlert => _warehouse.SecurityAlert;
        public DateTime LastUpdated => _warehouse.LastUpdated;

        public ObservableCollection<Asset> Assets { get; }
            = new ObservableCollection<Asset>();

        public WarehouseViewModel()
        {
            _warehouse = WarehouseRepository.GetInventoryItems().First();
            LoadAssets();
        }

        private void LoadAssets()
        {
            Assets.Clear();
            foreach (var asset in _warehouse.Assets)
            {
                Assets.Add(asset);
            }
        }

        private void UpdateDependentProperties()
        {
            OnPropertyChanged(nameof(DoorSensorStatus));
            OnPropertyChanged(nameof(MotionSensorStatus));
            OnPropertyChanged(nameof(SecurityStatus));
            OnPropertyChanged(nameof(SecurityAlert));
            OnPropertyChanged(nameof(LastUpdated));
        }

        public event PropertyChangedEventHandler? PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string? propertyName = null)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}
