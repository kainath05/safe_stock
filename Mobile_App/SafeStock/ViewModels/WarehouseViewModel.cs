using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using SafeStock.Models;
using SafeStock.Repos;

namespace SafeStock.ViewModels
{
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
            //NavigateToAssetsCommand = new Command<Warehouse>(NavigateToAssets); TODO
        }
        //private async void NavigateToAssets(Warehouse warehouse) TODO
        //{
        //    if (warehouse != null)
        //    {
        //        await Shell.Current.GoToAsync($"{nameof(AssetsPage)}?warehouseId={warehouse.WarehouseId}");
        //    }
        //}

        public event PropertyChangedEventHandler? PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string? propertyName = null)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}
