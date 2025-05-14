using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using Firebase.Database;
using SafeStock.Models;
using SafeStock.Repos;
using SafeStock.Services;

namespace SafeStock.ViewModels
{
    //KAB Innovations 
    //Winter 2025
    //App Dev 3
    //Description: View model to show data of warehouse 
    public class WarehouseViewModel : INotifyPropertyChanged
    {
        private readonly WarehouseRepositoryService _warehouseRepositoryService;
        public ObservableCollection<Warehouse> Warehouses { get; } = new();

        public event EventHandler<string>? DataLoadFailed;
        public event EventHandler<string>? UnknownErrorOccurred;
        private IoTHubService _service;

        /// <summary>
        /// Constructor for WarehouseViewModel.
        /// Initializes the view model with the necessary services and loads the initial data.
        /// </summary>
        /// <param name="warehouseRepositoryService">Service responsible for interacting with Firebase for data retrieval.</param>
        /// <param name="iotHubService">Service responsible for receiving sensor updates from IoT Hub.</param>
        public WarehouseViewModel(WarehouseRepositoryService warehouseRepositoryService, IoTHubService iotHubService)
        {
            _warehouseRepositoryService = warehouseRepositoryService;
            _service = iotHubService;
            LoadAssets();
            iotHubService.OnSensorUpdate += HandleSensorUpdate;
            iotHubService.OnClimateUpdate += HandleClimateUpdate;
            iotHubService.StartListeningAsync(CancellationToken.None);

             if (iotHubService == null)
            {
                StopIoTHubServiceAsync();
            }
        }

        /// <summary>
        /// Handles climate update events, updating temperature to show in dashboard.
        /// </summary>
        /// <param name="measurement">String that holds measurement.</param>
        /// <param name="value">Double that holds value of which measurement.</param>
        private void HandleClimateUpdate(string measurement, double value)
        {
            try
            {
                if (measurement == "TEMPERATURE")
                {
                    var warehouse = Warehouses.FirstOrDefault();
                    if (warehouse?.ClimateData != null)
                    {
                        warehouse.ClimateData.Temperature = value;
                        OnPropertyChanged(nameof(Warehouses));
                    }
                }
            }
            catch (Exception ex)
            {
                UnknownErrorOccurred?.Invoke(this, $"Error handling climate update: {ex.Message}");
            }
        }

        /// <summary>
        /// Handles sensor updates from the IoT Hub.
        /// Updates the relevant warehouse based on sensor type and new value.
        /// </summary>
        /// <param name="sensorType">Type of sensor</param>
        /// <param name="value">The new value of the sensor</param>
        private async void HandleSensorUpdate(string sensorType, bool value)
        {
            try
            {
                var warehouse = Warehouses.FirstOrDefault();
                if (warehouse != null)
                {
                    if (sensorType == "MOTION")
                    {
                        warehouse.MotionSensorStatus = value;

                        if (warehouse.MotionSensorStatus == true)
                        {
                            await _service.InvokeDirectMethodAsync("lab6-device", "control_actuator", new
                            {
                                action = "LED-Toggle",
                                value = 1.0
                            });

                            //await _service.InvokeDirectMethodAsync("lab6-device", "control_actuator", new
                            //{
                            //    action = "BUZZER-Toggle",
                            //    value = 1
                            //});
                        }
                        else
                        {
                            await _service.InvokeDirectMethodAsync("lab6-device", "control_actuator", new
                            {
                                action = "LED-Toggle",
                                value = 0.0
                            });
                        }

                    }
                    else if (sensorType == "DOOR")
                    {
                        warehouse.DoorSensorStatus = value;

                        if (warehouse.DoorSensorStatus == true)
                        {
                            await _service.InvokeDirectMethodAsync("lab6-device", "control_actuator", new
                            {
                                action = "BUZZER-Toggle",
                                value = 1
                            });
                        }
                        else
                        {
                            await _service.InvokeDirectMethodAsync("lab6-device", "control_actuator", new
                            {
                                action = "BUZZER-Toggle",
                                value = 0.0
                            });
                        }
                    }

                    warehouse.UpdateSecurityStatus(warehouse.DoorSensorStatus, warehouse.MotionSensorStatus);
                    OnPropertyChanged(nameof(Warehouses));
                }
            }
            catch (Exception ex)
            {
                UnknownErrorOccurred?.Invoke(this, $"An unknown error occurred: {ex.Message}");
            }
        }

        public async Task StopIoTHubServiceAsync()
        {
            await _service.StopListeningAsync();
        }


        /// <summary>
        /// Loads the list of warehouses from Firebase asynchronously.
        /// Adds each warehouse to the ObservableCollection for the UI to display.
        /// </summary>
        private async Task LoadAssets()
        {
            try
            {
                var fromDb = await _warehouseRepositoryService.GetWarehousesAsync();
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
