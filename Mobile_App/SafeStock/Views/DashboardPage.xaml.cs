using SafeStock.Repos;
using SafeStock.ViewModels;

namespace SafeStock.Views;

public partial class DashboardPage : ContentPage
{
    public DashboardPage()
    {
        InitializeComponent();

        var warehouses = WarehouseRepository.GetInventoryItems();
        var climateData = ClimateRepository.GetClimateData();

        BindingContext = new DashboardViewModel(warehouses, climateData);
    }

    private async void OnNavigateToWarehousePageClicked(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new WarehousePage());
    }
}
