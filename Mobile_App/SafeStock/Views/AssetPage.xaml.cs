using SafeStock.Models;
using SafeStock.ViewModels;
using System.Diagnostics;
using System.Web;

namespace SafeStock.Views
{
    public partial class AssetPage : ContentPage
    {
        private AssetViewModel _viewModel;

        public AssetPage(AssetViewModel viewModel)
        {
            InitializeComponent();
            BindingContext = viewModel;
            _viewModel = viewModel;

            viewModel.DataLoadFailed += OnDataLoadFailed;
            viewModel.UnknownErrorOccurred += OnUnknownErrorOccurred;

            this.Appearing += (s, e) => UpdateMap();

            //update map when selected asset changes
            _viewModel.PropertyChanged += (s, e) =>
            {
                if (e.PropertyName == nameof(AssetViewModel.SelectedAsset))
                    UpdateMap();
            };
        }

        /// <summary>
        /// Updates the embedded map WebView with the current asset's location information.
        /// This method:
        /// - Validates the selected asset exists
        /// - Generates a Leaflet.js map with the asset's coordinates
        /// - Safely updates the WebView on the UI thread
        /// - Handles any errors gracefully by falling back to an empty map state
        /// </summary>
        private void UpdateMap()
        {
            try
            {
                if (_viewModel?.SelectedAsset == null)
                {
                    LoadEmptyMap();
                    return;
                }

                var asset = _viewModel.SelectedAsset;

                var html = $@"
<!DOCTYPE html>
<html>
<head>
    <meta charset='utf-8'>
    <meta name='viewport' content='width=device-width, initial-scale=1.0'>
    <link rel='stylesheet' href='https://unpkg.com/leaflet@1.9.4/dist/leaflet.css'/>
    <style>
        body {{ margin: 0; padding: 0; }}
        #map {{ height: 100vh; width: 100vw; }}
    </style>
</head>
<body>
    <div id='map'></div>
    <script src='https://unpkg.com/leaflet@1.9.4/dist/leaflet.js'></script>
    <script>
        // Check if map container exists
        if (document.getElementById('map')) {{
            var map = L.map('map').setView([{asset.Latitude}, {asset.Longitude}], 15);
            L.tileLayer('https://tile.openstreetmap.org/{{z}}/{{x}}/{{y}}.png').addTo(map);
            
            var marker = L.marker([{asset.Latitude}, {asset.Longitude}]).addTo(map);
            marker.bindPopup('<b>{HttpUtility.JavaScriptStringEncode(asset?.AssetName ?? "Unknown")}</b>');
        }}
    </script>
</body>
</html>";

                // Ensure UI thread execution
                MainThread.BeginInvokeOnMainThread(() =>
                {
                    try
                    {
                        if (mapWebView != null)
                        {
                            mapWebView.Source = new HtmlWebViewSource { Html = html };
                        }
                    }
                    catch (Exception ex)
                    {
                        Debug.WriteLine($"WebView update failed: {ex.Message}");
                    }
                });
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Map update error: {ex.Message}");
                LoadEmptyMap();
            }
        }

        /// <summary>
        /// Displays an empty state in the map WebView when:
        /// - No asset is selected
        /// - Location data is unavailable
        /// - Errors occur during map updates
        /// </summary>
        private void LoadEmptyMap()
        {
            var html = @"
<!DOCTYPE html>
<html>
<head>
    <style>
        body { 
            margin: 0; 
            padding: 0; 
            display: flex; 
            justify-content: center; 
            align-items: center; 
            height: 100vh; 
            background: #45462A; 
            color: white;
            font-family: sans-serif;
        }
        .error {
            padding: 20px;
            text-align: center;
        }
    </style>
</head>
<body>
    <div class='error'>
        <div>Map Unavailable</div>
        <div style='font-size: 0.8em; margin-top: 10px;'>
            Please check your internet connection
        </div>
    </div>
</body>
</html>";

            MainThread.BeginInvokeOnMainThread(() =>
            {
                try
                {
                    mapWebView.Source = new HtmlWebViewSource { Html = html };
                }
                catch (Exception ex)
                {
                    Debug.WriteLine($"Failed to load empty map: {ex.Message}");
                }
            });
        }

        private async void OnDataLoadFailed(object? sender, string message)
        {
            await DisplayAlert("Data Load Error", message, "OK");
        }

        private async void OnUnknownErrorOccurred(object? sender, string message)
        {
            await DisplayAlert("Error", message, "OK");
        }

        private async void OnAddAssetClicked(object sender, EventArgs e)
        {
            AddAssetForm.IsVisible = !AddAssetForm.IsVisible;
        }

        /// <summary>
        /// Handles the save asset button click event.
        /// Validates the input and adds a new asset to the database.
        /// </summary>
        /// <param name="sender">The object that triggered the event.</param>
        /// <param name="e">Event arguments associated with the event.</param>
        private async void OnSaveAssetClicked(object sender, EventArgs e)
        {
            if (BindingContext is AssetViewModel viewModel)
            {
                if (int.TryParse(WarehouseId.Text, out int assetId))
                {
                    var newAsset = new Asset
                    {
                        AssetId = (int)DateTimeOffset.UtcNow.ToUnixTimeMilliseconds(), 
                        AssetName = AssetNameEntry.Text,
                        WarehouseId = assetId
                    };

                    await viewModel.AddNewAssetAsync(newAsset);

                    WarehouseId.Text = "";
                    AssetNameEntry.Text = "";
                    AddAssetForm.IsVisible = false;
                }
                else
                {
                    await DisplayAlert("Invalid Input", "Asset ID must be a number.", "OK");
                }
            }
        }
    }
}
