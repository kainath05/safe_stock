using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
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
        private readonly FirebaseService _firebaseService;
        /// <summary>
        /// A collection of all available assets loaded from the repository.
        /// </summary>
        public ObservableCollection<Asset> Assets { get; set; } = new();
        public AssetViewModel(FirebaseService firebaseService)
        {
            _firebaseService = firebaseService;
            LoadAssets();
        }

        private async void LoadAssets()
        {
            var assetsFromDb = await _firebaseService.GetAssetsAsync();
            foreach (var asset in assetsFromDb)
                Assets.Add(asset);

            if (Assets.Count > 0)
                SelectedAsset = Assets[0];
        }

        public async Task SaveSelectedAssetAsync()
        {
            if (SelectedAsset != null)
                await _firebaseService.AddOrUpdateAssetAsync(SelectedAsset);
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
        /// Gets or sets the geofence radius of the selected asset.
        /// Updates dynamically when changed in the UI.
        /// </summary>
        public double GeoFenceRadius
        {
            get => SelectedAsset?.GeoFenceRadius ?? 50.0;
            set
            {
                if (SelectedAsset != null)
                {
                    SelectedAsset.GeoFenceRadius = value;
                    OnPropertyChanged();
                }
            }
        }

        /// <summary>
        /// Initializes the ViewModel with mock asset data.
        /// Selects the first asset by default.
        /// </summary>
        public AssetViewModel()
        {
            Assets = new ObservableCollection<Asset>(AssetRepository.GetAssets());
            if (Assets.Count > 0)
            {
                SelectedAsset = Assets[0];
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;

        protected void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
