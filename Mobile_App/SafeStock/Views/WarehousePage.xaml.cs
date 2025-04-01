using SafeStock.Repos;
using SafeStock.ViewModels;

namespace SafeStock.Views;

public partial class WarehousePage : ContentPage
{
    public WarehousePage()
    {
        InitializeComponent();

        var warehouses = WarehouseRepository.GetInventoryItems();
        BindingContext = new WarehouseViewModel(warehouses);
    }
}
