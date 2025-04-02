```mermaid
classDiagram
    class Asset {
        +int AssetId
        +string AssetName
        +double Latitude
        +double Longitude
        +bool IsWithinGeofence
        +bool MovementDetected
        +DateTime LastTracked
        +string Status
        +int WarehouseId
        +void UpdateLocation(double latitude, double longitude, bool movementDetected, bool isWithinGeofence)
    }

    class ClimateData {
        +int DataId
        +double Temperature
        +double Humidity
        +bool FanStatus
        +bool NoiseDetected
        +DateTime RecordedAt
        +double TemperatureThreshold
        +int WarehouseId
        +void UpdateClimateData(double temperature, double humidity, bool noiseDetected)
    }

    class Warehouse {
        +int WarehouseId
        +bool DoorSensorStatus
        +bool MotionSensorStatus
        +bool SecurityAlert
        +DateTime LastUpdated
        +List~Asset~ Assets
        +void UpdateSecurityStatus(bool doorStatus, bool motionStatus)
    }

    class ClimateViewModel {
        -ClimateData _climateData
        +double Temperature
        +double Humidity
        +bool FanStatus
        +double TemperatureThreshold
        +bool NoiseDetected
        +ICommand ShowNoiseAlertCommand
        +ClimateViewModel(ClimateData climateData)
        -void ShowNoiseAlert()
        +event PropertyChangedEventHandler? PropertyChanged
        -void OnPropertyChanged(string? propertyName)
    }

    class DashboardViewModel {
        +ObservableCollection~WarehouseSummary~ WarehouseSummaries
        +ICommand NavigateToWarehouseCommand
        +DashboardViewModel(List~Warehouse~ warehouses, List~ClimateData~ climateData)
    }

    class WarehouseSummary {
        +int WarehouseId
        +int AssetCount
        +double Temperature
        +string SecurityStatus
    }

    class WarehouseViewModel {
        +ObservableCollection~Warehouse~ Warehouses
        +ICommand NavigateToAssetsCommand
        +WarehouseViewModel(List~Warehouse~ warehouses)
        +event PropertyChangedEventHandler? PropertyChanged
        -void OnPropertyChanged(string? propertyName)
    }

    class SettingsPageViewModel {
        +List~string~ Roles
        +string UserRole
        +bool IsDarkMode
        +bool PushNotifications
        +SettingsPageViewModel()
        -void LoadSettings()
        -void SaveSettings()
        +event PropertyChangedEventHandler? PropertyChanged
        -void OnPropertyChanged(string propertyName)
    }

    class AssetViewModel {
        +ObservableCollection~Asset~ Assets
        +Asset SelectedAsset
        +string SelectedAssetStatus
        +double GeoFenceRadius
        +AssetViewModel()
        +event PropertyChangedEventHandler PropertyChanged
        -void OnPropertyChanged([CallerMemberName] string propertyName = null)
    }

    class LoginViewModel {
        +string Username
        +string Password
        +bool IsAuthenticated
        +ICommand LoginCommand
        +LoginViewModel()
        -void OnLoginButtonClicked()
        -bool AuthenticateUser(string username, string password)
        +event PropertyChangedEventHandler PropertyChanged
        -void OnPropertyChanged(string propertyName)
    }

    Warehouse "1" --> "0..*" Asset : contains
    ClimateData "1" --> "1" Warehouse : monitors

    ClimateViewModel "1" --> "1" ClimateData : manages
    DashboardViewModel "1" --> "0..*" WarehouseSummary : aggregates
    WarehouseViewModel "1" --> "0..*" Warehouse : manages
    AssetViewModel "1" --> "0..*" Asset : manages
    SettingsPageViewModel 
    LoginViewModel "1" --> "1" Application : starts

    DashboardViewModel "1" --> "0..*" Warehouse : takes in warehouse
