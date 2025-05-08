using SafeStock.Repos;
using SafeStock.ViewModels;

namespace SafeStock.Views;

public partial class WarehousePage : ContentPage
{
    public WarehousePage(WarehouseViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;

        viewModel.DataLoadFailed += OnDataLoadFailed;
        viewModel.UnknownErrorOccurred += OnUnknownErrorOccurred;
    }

    private void OnDataLoadFailed(object sender, string message)
    {
        DisplayAlert("Error", message, "OK");
    }

    private void OnUnknownErrorOccurred(object sender, string message)
    {
        DisplayAlert("Unknown Error", message, "OK");
    }
}
