using SafeStock.Repos;
using SafeStock.Services;
using SafeStock.ViewModels;

namespace SafeStock.Views;

public partial class DashboardPage : ContentPage
{
    private readonly WarehouseViewModel _warehouseViewModel;
    private readonly DashboardViewModel _dashboardViewModel;

    public DashboardPage(WarehouseViewModel warehouseViewModel)
    {
        InitializeComponent();

        //this will listen to IoT sensor updates
        _dashboardViewModel = new DashboardViewModel(warehouseViewModel);
        BindingContext = _dashboardViewModel;
        _dashboardViewModel.UnknownErrorOccurred += OnUnknownErrorOccurred;
    }

    private async void OnUnknownErrorOccurred(object? sender, string message)
    {
        await DisplayAlert("Error", message, "OK");
    }
}
