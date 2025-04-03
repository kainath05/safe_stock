using System.Collections.ObjectModel;
using System.Windows.Input;
using SafeStock.Models;

namespace SafeStock.ViewModels
{
    //KAB Innovations 
    //Winter 2025
    //App Dev 3
    //Description: Dashboard view model to show summary of everything

    /// <summary>
    /// ViewModel for displaying and updating dashboard information.
    /// Binds asset data to the UI and handles selection and state changes.
    /// </summary>
    public class DashboardViewModel : BindableObject
    {
        public ObservableCollection<WarehouseSummary> WarehouseSummaries { get; set; }

        public ICommand NavigateToWarehouseCommand { get; }

        /// <summary>
        /// Initializes a new instance of the <see cref="DashboardViewModel"/> class.
        /// </summary>
        /// <param name="warehouses">
        /// A list of <see cref="Warehouse"/> objects representing the warehouses.
        /// </param>
        /// <param name="climateData">
        /// A list of <see cref="ClimateData"/> objects containing temperature information for each warehouse.
        /// </param>
        public DashboardViewModel(List<Warehouse> warehouses)
        {
            WarehouseSummaries = new ObservableCollection<WarehouseSummary>(
                warehouses.Select(w => new WarehouseSummary
                {
                    WarehouseId = w.WarehouseId,
                    AssetCount = w.Assets?.Count ?? 0,
                    Temperature = w.ClimateData.FirstOrDefault(c => c.WarehouseId == w.WarehouseId)?.Temperature ?? 0,
                    SecurityStatus = w.SecurityAlert ? "Breach" : "Secure"
                })
            );
        }

    }

    /// <summary>
    /// Class for the dashboard to take in warehouse summary without all of the warehouses properties
    /// </summary>
    public class WarehouseSummary
    {
        public int WarehouseId { get; set; }
        public int AssetCount { get; set; }
        public double Temperature { get; set; }
        public string SecurityStatus { get; set; }
    }
}
