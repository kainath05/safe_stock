using SafeStock.Repos;
using SafeStock.ViewModels;

namespace SafeStock.Views;

public partial class WarehousePage : ContentPage
{
	public WarehousePage()
	{
		InitializeComponent();
        var warehouse = WarehouseRepository.GetInventoryItems().FirstOrDefault();
        BindingContext = new WarehouseViewModel();
    }
}