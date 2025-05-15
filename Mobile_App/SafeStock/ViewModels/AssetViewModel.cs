using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using Plugin.LocalNotification;
using SafeStock.Models;
using SafeStock.Repos;
using SafeStock.Services;

namespace SafeStock.ViewModels
{
    //KAB Innovations 
    //Winter 2025
    //App Dev 3
    //Description: ViewModel for managing asset tracking data and UI bindings.

    /// <summary>
    /// ViewModel for displaying and updating asset tracking information.
    /// Binds asset data to the UI and handles selection and state changes.
    /// </summary>
    public class AssetViewModel : INotifyPropertyChanged
    {
        private readonly IoTHubService _iotHubService;
        private readonly AssetRepositoryService _assetRepositoryService;

        /// <summary>
        /// A collection of all available assets loaded from the repository.
        /// </summary>
        public ObservableCollection<Asset> Assets { get; set; } = new();

        public event EventHandler<string>? DataLoadFailed;
        public event EventHandler<string>? UnknownErrorOccurred;

        /// <summary>
        /// Initializes a new instance of the <see cref="AssetViewModel"/> class.
        /// This constructor sets up the necessary services for asset management and IoT hub communication.
        /// It also subscribes to the events for handling sensor and GPS updates from the IoT hub.
        /// </summary>
        /// <param name="assetRepositoryService">
        /// The service responsible for managing assets in the repository (e.g., Firebase). 
        /// This service is used for loading assets from and saving assets to the database.
        /// </param>
        /// <param name="iotHubService">
        /// The service responsible for handling IoT hub events, such as receiving sensor and GPS updates from devices.
        /// This service is used to monitor asset movement and location updates from IoT sensors.
        /// </param>
        public AssetViewModel(AssetRepositoryService assetRepositoryService, IoTHubService iotHubService)
        {
            _assetRepositoryService = assetRepositoryService;
            _iotHubService = iotHubService;

            _iotHubService.OnSensorUpdate += HandleSensorUpdate;
            _iotHubService.OnGpsUpdate += HandleGpsUpdate;

            LoadAssets();
            _iotHubService.StartListeningAsync(CancellationToken.None);


            if (_iotHubService == null)
            {
                StopIoTHubServiceAsync();
            }

        }

        /// <summary>
        /// Handles incoming sensor updates from IoT devices, such as movement detection.
        /// </summary>
        /// <param name="measurement">Type of measurement received (e.g., "MOVEMENT").</param>
        /// <param name="value">Boolean value representing the sensor state.</param>
        private async void HandleSensorUpdate(string measurement, bool value)
        {
            try
            {
                if (SelectedAsset == null) return;

                if (measurement == "MOVEMENT")
                {
                    SelectedAsset.MovementDetected = value;

                    if (SelectedAsset.MovementDetected)
                    {
                        await _iotHubService.InvokeDirectMethodAsync("asset", "control_actuator", new
                        {
                            action = "BUZZER-Toggle",
                            value = 1
                        });

                        var request = new NotificationRequest
                        {
                            NotificationId = 12345,
                            Title = $"{SelectedAsset.AssetName}: Movement Detected",
                            Description = "Asset is moving",
                            BadgeNumber = 10
                        };
                        LocalNotificationCenter.Current.Show(request);
                    }
                    else
                    {
                        await _iotHubService.InvokeDirectMethodAsync("asset", "control_actuator", new
                        {
                            action = "BUZZER-Toggle",
                            value = 0.0
                        });
                    }
                }

                SelectedAsset.LastTracked = DateTime.Now;

                OnPropertyChanged(nameof(SelectedAsset));
                OnPropertyChanged(nameof(SelectedAssetStatus));
            }
            catch (Exception ex)
            {
                UnknownErrorOccurred?.Invoke(this, $"Error handling movement update: {ex.Message}");
            }
        }

        /// <summary>
        /// Handles GPS updates for the selected asset, updating its location.
        /// </summary>
        /// <param name="latitude">Latitude of the asset's current location.</param>
        /// <param name="longitude">Longitude of the asset's current location.</param>
        private void HandleGpsUpdate(double latitude, double longitude)
        {
            try
            {
                if (SelectedAsset == null) return;

                MainThread.BeginInvokeOnMainThread(() =>
                {
                    try
                    {
                        SelectedAsset.Latitude = latitude;
                        SelectedAsset.Longitude = longitude;
                        SelectedAsset.LastTracked = DateTime.Now;

                        // Only update properties that need refreshing
                        OnPropertyChanged(nameof(SelectedAsset));
                        OnPropertyChanged(nameof(SelectedAssetStatus));
                    }
                    catch (Exception ex)
                    {
                        UnknownErrorOccurred?.Invoke(this, $"Error handling GPS update: {ex.Message}");
                    }
                });
            }
            catch (Exception ex)
            {
                UnknownErrorOccurred?.Invoke(this, $"Error handling GPS update: {ex.Message}");
            }
        }

        /// <summary>
        /// Loads assets asynchronously from Firebase and adds them to the Assets collection.
        /// Sets the first asset as the selected asset if assets are found.
        /// </summary>
        private async void LoadAssets()
        {
            try
            {
                var assetsFromDb = await _assetRepositoryService.GetAssetsAsync();
                foreach (var asset in assetsFromDb)
                    Assets.Add(asset);

                if (Assets.Count > 0)
                    SelectedAsset = Assets[0];
            }
            catch (Exception ex)
            {
                DataLoadFailed?.Invoke(this, "Failed to load asset data. Please check your connection.");
            }
        }

        public async Task StopIoTHubServiceAsync()
        {
            await _iotHubService.StopListeningAsync();
        }

        private Asset _selectedAsset;

        /// <summary>
        /// The currently selected asset shown in the UI.
        /// Updates the status display when changed.
        /// </summary>

        public Asset SelectedAsset
        {
            get => _selectedAsset;
            set
            {
                _selectedAsset = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(SelectedAssetStatus));
            }
        }

        /// <summary>
        /// Returns the current status of the selected asset (e.g., "Movement Detected").
        /// </summary>
        public string SelectedAssetStatus => SelectedAsset != null ? SelectedAsset.Status : "Select an asset";

        /// <summary>
        /// Adds a new asset to the Firebase and updates the Assets collection.
        /// Sets the newly added asset as the selected asset.
        /// </summary>
        /// <param name="newAsset">The new asset to be added.</param>
        /// <returns>A task representing the asynchronous operation.</returns>
        public async Task AddNewAssetAsync(Asset newAsset)
        {
            try
            {
                await _assetRepositoryService.AddOrUpdateAssetAsync(newAsset);
                Assets.Add(newAsset);
                SelectedAsset = newAsset;
            }
            catch (Exception ex)
            {
                UnknownErrorOccurred?.Invoke(this, "Could not add new asset. Please try again.");
            }
        }


        public event PropertyChangedEventHandler PropertyChanged;

        protected void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
