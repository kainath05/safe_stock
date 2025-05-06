using SafeStock.Services;
using SafeStock.ViewModels;

namespace SafeStock.Views;

public partial class DashboardPage : ContentPage
{
    private readonly FirebaseService _warehouseService;

    public DashboardPage(FirebaseService warehouseService)
    {
        InitializeComponent();
        _warehouseService = warehouseService;

        LoadDataAsync();
    }

    private async void LoadDataAsync()
    {
        var warehouses = await _warehouseService.GetWarehousesAsync();

        if (warehouses == null || warehouses.Count == 0)
        {
            await DisplayAlert("Notice", "No warehouses found in the database.", "OK");
            warehouses = new List<Models.Warehouse>();
        }

        BindingContext = new DashboardViewModel(warehouses);
    }
}
