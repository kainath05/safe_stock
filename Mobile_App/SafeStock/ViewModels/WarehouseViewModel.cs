using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using Firebase.Database;
using SafeStock.Models;
using SafeStock.Services;

namespace SafeStock.ViewModels
{
    //KAB Innovations 
    //Winter 2025
    //App Dev 3
    //Description: View model to show data of warehouse 
    public class WarehouseViewModel : INotifyPropertyChanged
    {
        private readonly FirebaseService _firebaseService;
        public ObservableCollection<Warehouse> Warehouses { get; } = new();

        public event EventHandler<string>? DataLoadFailed;
        public event EventHandler<string>? UnknownErrorOccurred;

        /// <summary>
        /// Constructor for WarehouseViewModel.
        /// Initializes the view model with the necessary services and loads the initial data.
        /// </summary>
        /// <param name="firebaseService">Service responsible for interacting with Firebase for data retrieval.</param>
        /// <param name="iotHubService">Service responsible for receiving sensor updates from IoT Hub.</param>
        public WarehouseViewModel(FirebaseService firebaseService, IoTHubService iotHubService)
        {
            _firebaseService = firebaseService;
            LoadAssets();

            iotHubService.OnSensorUpdate += HandleSensorUpdate;

            iotHubService.StartListeningAsync(CancellationToken.None);
        }

        /// <summary>
        /// Handles sensor updates from the IoT Hub.
        /// Updates the relevant warehouse based on sensor type and new value.
        /// </summary>
        /// <param name="sensorType">Type of sensor</param>
        /// <param name="value">The new value of the sensor</param>
        private void HandleSensorUpdate(string sensorType, bool value)
        {
            var warehouse = Warehouses.FirstOrDefault();
            if (warehouse != null)
            {
                if (sensorType == "MOTION")
                    warehouse.MotionSensorStatus = value;
                else if (sensorType == "DOOR")
                    warehouse.DoorSensorStatus = value;

                warehouse.UpdateSecurityStatus(warehouse.DoorSensorStatus, warehouse.MotionSensorStatus);
                OnPropertyChanged(nameof(Warehouses));
            }
        }

        /// <summary>
        /// Loads the list of warehouses from Firebase asynchronously.
        /// Adds each warehouse to the ObservableCollection for the UI to display.
        /// </summary>
        private async void LoadAssets()
        {
            try
            {
                var fromDb = await _firebaseService.GetWarehousesAsync();
                foreach (var warehouse in fromDb)
                {
                    Warehouses.Add(warehouse);
                }
            }
            catch (FirebaseException ex)
            {
                DataLoadFailed?.Invoke(this, $"Error loading warehouse data: {ex.Message}");
            }
            catch (Exception ex)
            {
                UnknownErrorOccurred?.Invoke(this, $"An unknown error occurred: {ex.Message}");
            }
        }

        public event PropertyChangedEventHandler? PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string? propertyName = null)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}
