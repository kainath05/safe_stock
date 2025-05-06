using SafeStock.Repos;
using SafeStock.ViewModels;

namespace SafeStock.Views;

public partial class WarehousePage : ContentPage
{
    public WarehousePage(WarehouseViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }
}
