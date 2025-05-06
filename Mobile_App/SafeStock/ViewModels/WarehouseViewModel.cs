using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using SafeStock.Models;
using SafeStock.Services;
using SafeStock.Views;

namespace SafeStock.ViewModels
{
    //KAB Innovations 
    //Winter 2025
    //App Dev 3
    //Description: View model to show data of warehouse 
    public class WarehouseViewModel : INotifyPropertyChanged
    {
        private readonly FirebaseService _firebaseService;
        public ObservableCollection<Warehouse> Warehouses { get; } = new();
        public WarehouseViewModel(FirebaseService firebaseService)
        {
            _firebaseService = firebaseService;
            LoadAssets();
        }

        private async void LoadAssets()
        {
            var fromDb = await _firebaseService.GetWarehousesAsync();
            foreach (var warehouse in fromDb)
                Warehouses.Add(warehouse);

        }
        /// <summary>
        /// Initializes a new instance of the <see cref="WarehouseViewModel"/> class.
        /// </summary>
        /// <param name="warehouses">
        /// A list of <see cref="Warehouse"/> objects to initialize the view model with.
        /// </param>
        //public WarehouseViewModel(List<Warehouse> warehouses)
        //{
        //    if (warehouses != null)
        //    {
        //        foreach (var warehouse in warehouses)
        //        {
        //            Warehouses.Add(warehouse);
        //        }
        //    }
        //}

public event PropertyChangedEventHandler? PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string? propertyName = null)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}
