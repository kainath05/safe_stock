using SafeStock.Repos;
using SafeStock.ViewModels;

namespace SafeStock.Views;

public partial class DashboardPage : ContentPage
{
    public DashboardPage()
    {
        InitializeComponent();

        var warehouses = WarehouseRepository.GetWarehouses();

        BindingContext = new DashboardViewModel(warehouses);
    }

    private async void OnNavigateToWarehousePageClicked(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new WarehousePage());
    }
}
