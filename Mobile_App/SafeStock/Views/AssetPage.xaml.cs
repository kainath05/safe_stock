using SafeStock.Models;
using SafeStock.ViewModels;

namespace SafeStock.Views
{
    public partial class AssetPage : ContentPage
    {
        public AssetPage(AssetViewModel viewModel)
        {
            InitializeComponent();
            BindingContext = viewModel;

            viewModel.DataLoadFailed += OnDataLoadFailed;
            viewModel.UnknownErrorOccurred += OnUnknownErrorOccurred;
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
