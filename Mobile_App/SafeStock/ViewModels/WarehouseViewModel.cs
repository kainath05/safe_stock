using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using SafeStock.Models;
using SafeStock.Repos;
using SafeStock.Views;

namespace SafeStock.ViewModels
{
    //KAB Innovations 
    //Winter 2025
    //App Dev 3
    //Description: View model to show data of warehouse 
    public class WarehouseViewModel : INotifyPropertyChanged
    {
        public ObservableCollection<Warehouse> Warehouses { get; } = new();

        public ICommand NavigateToAssetsCommand { get; }

        /// <summary>
        /// Initializes a new instance of the <see cref="WarehouseViewModel"/> class.
        /// </summary>
        /// <param name="warehouses">
        /// A list of <see cref="Warehouse"/> objects to initialize the view model with.
        /// </param>
        public WarehouseViewModel(List<Warehouse> warehouses)
        {
            if (warehouses != null)
            {
                foreach (var warehouse in warehouses)
                {
                    Warehouses.Add(warehouse);
                }
            }
            NavigateToAssetsCommand = new Command<Warehouse>(NavigateToAssets); 
        }
        private async void NavigateToAssets(Warehouse warehouse) 
        {
            if (warehouse != null)
            {
                await Shell.Current.GoToAsync($"{nameof(AssetPage)}?warehouseId={warehouse.WarehouseId}");
    }
}

public event PropertyChangedEventHandler? PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string? propertyName = null)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}
