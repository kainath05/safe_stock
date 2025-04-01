using System.Collections.ObjectModel;
using System.Linq;
using SafeStock.Models;
using Microsoft.Maui.Controls;

namespace SafeStock.ViewModels
{
    public class DashboardViewModel : BindableObject
    {
        public ObservableCollection<WarehouseSummary> WarehouseSummaries { get; set; }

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
