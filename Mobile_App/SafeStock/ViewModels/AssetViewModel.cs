using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Diagnostics;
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
        private readonly string _userRole;

        /// <summary>
        /// A collection of all available assets loaded from the repository.
        /// </summary>
        public ObservableCollection<Asset> Assets { get; set; } = new();

        public event EventHandler<string>? DataLoadFailed;
        public event EventHandler<string>? UnknownErrorOccurred;

        /// <summary>
        /// constructor to use the firebase for assets and loads the assets from the database.
        /// </summary>
        /// <param name="firebaseService">Uses firebase service to do CRUD operations.</param>
        public AssetViewModel(FirebaseService firebaseService)
        {
            _firebaseService = firebaseService;
            _userRole = _firebaseService.CurrentUser?.Role ?? "unknown";
            LoadAssets();
        }

        /// <summary>
        /// Loads assets asynchronously from Firebase and adds them to the Assets collection.
        /// Sets the first asset as the selected asset if assets are found.
        /// </summary>
        private async void LoadAssets()
        {
            try
            {
                var assetsFromDb = await _firebaseService.GetAssetsAsync();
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

        ///// <summary>
        ///// Saves the selected asset asynchronously to Firebase. 
        ///// If the selected asset is not null, it is added or updated in Firebase.
        ///// </summary>
        ///// <returns>A task representing the asynchronous operation.</returns>
        //public async Task SaveSelectedAssetAsync()
        //{
        //    if (SelectedAsset != null)
        //        await _firebaseService.AddOrUpdateAssetAsync(SelectedAsset);
        //}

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
        /// Adds a new asset to the Firebase and updates the Assets collection.
        /// Sets the newly added asset as the selected asset.
        /// </summary>
        /// <param name="newAsset">The new asset to be added.</param>
        /// <returns>A task representing the asynchronous operation.</returns>
        public async Task AddNewAssetAsync(Asset newAsset)
        {
            if (_userRole != "manager")
            {
                UnknownErrorOccurred?.Invoke(this, "You do not have permission to add assets.");
                return;
            }


            try
            {
                await _firebaseService.AddOrUpdateAssetAsync(newAsset);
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
