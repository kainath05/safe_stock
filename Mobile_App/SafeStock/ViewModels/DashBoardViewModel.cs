using System.Collections.ObjectModel;
using System.Windows.Input;
using Microsoft.Maui.Controls;
using SafeStock.Models;
using SafeStock.Views;

namespace SafeStock.ViewModels
{
    //KAB Innovations 
    //Winter 2025
    //App Dev 3
    //Description: Dashboard view model to show summary of everything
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
        public DashboardViewModel(List<Warehouse> warehouses, List<ClimateData> climateData)
        {
            WarehouseSummaries = new ObservableCollection<WarehouseSummary>(
                warehouses.Select(w => new WarehouseSummary
                {
                    WarehouseId = w.WarehouseId,
                    AssetCount = w.Assets?.Count ?? 0,
                    Temperature = climateData.FirstOrDefault(c => c.WarehouseId == w.WarehouseId)?.Temperature ?? 0,
                    SecurityStatus = w.SecurityAlert ? "Breach" : "Secure"
                })
            );
        }

    }

    public class WarehouseSummary
    {
        public int WarehouseId { get; set; }
        public int AssetCount { get; set; }
        public double Temperature { get; set; }
        public string SecurityStatus { get; set; }
    }
}
