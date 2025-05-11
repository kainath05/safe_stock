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
        public event EventHandler<string>? UnknownErrorOccurred;
        private readonly WarehouseViewModel _warehouseViewModel;
        private WarehouseSummary _warehouseSummary;

        public WarehouseSummary WarehouseSummary
        {
            get => _warehouseSummary;
            set
            {
                _warehouseSummary = value;
                OnPropertyChanged();
            }
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="DashboardViewModel"/> class.
        /// </summary>
        /// <param name="warehouseViewModel">The WarehouseViewModel to observe.</param>
        public DashboardViewModel(WarehouseViewModel warehouseViewModel)
        {
            _warehouseViewModel = warehouseViewModel;
            _warehouseViewModel.PropertyChanged += WarehouseViewModel_PropertyChanged;
            _ = LoadDashboardData();
        }

        /// <summary>
        /// Loads dashboard data initially and whenever Warehouse data is updated.
        /// </summary>
        private async Task LoadDashboardData()
        {
            try
            {
                await Task.Delay(500);
                var warehouse = _warehouseViewModel.Warehouses.FirstOrDefault();
                if (warehouse != null)
                {
                    WarehouseSummary = new WarehouseSummary
                    {
                        WarehouseId = warehouse.WarehouseId,
                        AssetCount = warehouse.Assets?.Count ?? 0,
                        Temperature = warehouse.ClimateData?.Temperature ?? 0,
                        SecurityStatus = warehouse.SecurityAlert ? "Breach" : "Secure"
                    };
                }
                else
                {
                    WarehouseSummary = new WarehouseSummary
                    {
                        WarehouseId = 0,
                        AssetCount = 0,
                        Temperature = 0,
                        SecurityStatus = "No Data"
                    };
                }
            }
            catch (Exception ex)
            {
                UnknownErrorOccurred?.Invoke(this, $"{ex.Message}");
            }
        }

        /// <summary>
        /// Handles warehouse data updates and refreshes the dashboard.
        /// </summary>
        private void WarehouseViewModel_PropertyChanged(object sender, System.ComponentModel.PropertyChangedEventArgs e)
        {
            if (e.PropertyName == nameof(_warehouseViewModel.Warehouses))
            {
                _ = LoadDashboardData();
            }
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
