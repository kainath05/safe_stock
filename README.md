# SafeStock: Smart Warehouse & Inventory Management System

---

## **Team Information**

**Team Name:** SafeStock


**Team Members:**

| Name            | ID     |
| --------------- | ------ |
| Kainath Ahmed   | 2268774 |
| Amaan Afzal    | 2258069 |
| Brayden Andre Fournier | 6194481 |

---

## **Project Description**

SafeStock is a smart IoT-based warehouse and inventory management system designed to enhance real-time monitoring, optimize storage conditions, and improve asset security. The project leverages a combination of hardware sensors and a cross-platform mobile app built with .NET MAUI to provide automated tracking, environment control, and alerting mechanisms.

### **Used Hardware**

* **Sensors:** PIR Motion Sensor, Magnetic Door Sensor, AHT20 Temp & Humidity Sensor, Noise Detector, GPS Module, Accelerometer.
* **Actuators:** Cooling Fan, Red LED Stick, reTerminal Buzzer.
* **Controller:** Seeed reTerminal (Raspberry Pi CM4).

### **Developed App**

The SafeStock .NET MAUI mobile app serves as the interface for real-time monitoring and control. It displays warehouse status, sensor data, and allows actuator control. Integrated with Azure IoT Hub, it supports live telemetry, direct method calls, and secure role-based access for managers and security personnel.

---

## **Contributions**

| Team Member     | Contribution                                                                |
| --------------- | --------------------------------------------------------------------------- |
| Amaan Afzal   | Developed the climate control subsystem, app UI design                 |
| Brayden Andre Fournier     | Implemented asset tracking, handled Firebase Authentication setup.                 |
| Kainath Ahmed | Developed the security subsystem, Azure IoT Hub communication |

---

## **Connected Objects Section**

### **Subsystem 1: Inventory Tracking & Security**

* Monitors doors and motion.
* Triggers buzzer or LED on intrusion.

### **Subsystem 2: Climate Control**

* Monitors temperature/humidity.
* Activates fan automatically or via app.
* Monitors noise.

### **Subsystem 3: Asset Tracking & Geofencing**

* Tracks GPS and accelerometer data.
* Triggers buzzer on movement detection.

---

## **Mobile App**

### **App Overview**

The SafeStock app is a cross-platform .NET MAUI mobile application that provides real-time insights and controls over connected IoT devices within a warehouse environment. Designed for both warehouse managers and security officers, the app enables users to monitor environmental data, control actuators, and receive alerts for security violations. The app features role-based login and seamlessly integrates with Azure IoT Hub for bi-directional device communication.

### **Features**

* 🔐 Role-based login (Manager/Security)
* 🧊 Real-time temperature and humidity monitoring
* 🚪 Door and motion intrusion detection
* 📍 GPS-based asset tracking
* 📢 Actuator control (Fan, Buzzer, LEDs)
* ⚠️ Instant alerts and visual indicators
* ☁️ Integrated with Azure IoT Hub

### **Snapshots**

![Dashboard Screenshot](./pictures/dashboard.png)
![Warehouse Screenshot](./pictures/warehouse.png)
![Asset Screenshot](./pictures/asset.png)
![Login Screenshot](./pictures/login.png)
![Climate Screenshot](./pictures/climate.png)
![Settings Screenshot](./pictures/settings.png)

### **UML Diagram**

```mermaid
classDiagram

%% Models
class Asset {
    int AssetId
    string AssetName
    double Latitude
    double Longitude
    bool MovementDetected
    DateTime LastTracked
    int WarehouseId
    string Status
    +OnPropertyChanged()
}
class ClimateData {
    double Temperature
    double Humidity
    bool FanStatus
    bool NoiseDetected
    DateTime RecordedAt
    double TemperatureThreshold
    int WarehouseId
    +UpdateClimateData()
}
class Warehouse {
    int WarehouseId
    bool DoorSensorStatus
    bool MotionSensorStatus
    bool SecurityAlert
    DateTime LastUpdated
    List~Asset~ Assets
    ClimateData ClimateData
    +UpdateSecurityStatus()
    +OnPropertyChanged()
}

%% Services
class IoTHubService {
    +StartListeningAsync()
    +StopListeningAsync()
    +InvokeDirectMethodAsync()
    +GetDeviceTwinAsync()
    +UpdateDeviceTwinAsync()
    -InitializeSensorHandlers()
    -ProcessEventHandler()
    -ProcessErrorHandler()
    <<service>>
}
class AuthService {
    Settings _settings
    FirebaseAuthClient Client
    UserCredential UserCredential
    <<service>>
}
class FirebaseService {
    UserData? CurrentUser
    +GetAssetsAsync()
    +AddOrUpdateAssetAsync()
    +GetWarehousesAsync()
    +GetUserRoleAsync()
    <<service>>
}
class FirebaseService.UserData {
    string Email
    string Role
}

%% Repositories
class AssetRepositoryService {
    +GetAssetsAsync()
    +AddOrUpdateAssetAsync()
    -FirebaseService _firebaseService
    <<repository>>
}
class WarehouseRepositoryService {
    +GetWarehousesAsync()
    -FirebaseService _firebaseService
    <<repository>>
}

%% ViewModels
class AssetViewModel {
    ObservableCollection~Asset~ Assets
    Asset SelectedAsset
    string SelectedAssetStatus
    +AddNewAssetAsync()
    -AssetRepositoryService _assetRepositoryService
    -IoTHubService _iotHubService
    <<viewmodel>>
}
class ClimateViewModel {
    double Temperature
    double Humidity
    bool FanStatus
    bool NoiseDetected
    double TemperatureThreshold
    -IoTHubService _service
    -ClimateData _climateData
    <<viewmodel>>
}
class WarehouseViewModel {
    ObservableCollection~Warehouse~ Warehouses
    -WarehouseRepositoryService _warehouseRepositoryService
    -IoTHubService _service
    +StopIoTHubServiceAsync()
    <<viewmodel>>
}
class DashboardViewModel {
    WarehouseSummary WarehouseSummary
    -WarehouseViewModel _warehouseViewModel
    <<viewmodel>>
}
class WarehouseSummary {
    int WarehouseId
    int AssetCount
    double Temperature
    string SecurityStatus
}
class LoginViewModel {
    AuthService _authService
    FirebaseService FirebaseService
    string Username
    string Password
    bool IsAuthenticated
    <<viewmodel>>
}
class SettingsPageViewModel {
    bool IsDarkMode
    <<viewmodel>>
}

%% Relationships
Warehouse "1" o-- "*" Asset : contains
Warehouse "1" o-- "1" ClimateData : has
AssetViewModel "1" o-- "*" Asset : manages
WarehouseViewModel "1" o-- "*" Warehouse : manages
DashboardViewModel "1" o-- "1" WarehouseSummary : summarizes
ClimateViewModel "1" o-- "1" ClimateData : uses
AssetViewModel "1" o-- "1" IoTHubService : uses
WarehouseViewModel "1" o-- "1" IoTHubService : uses
ClimateViewModel "1" o-- "1" IoTHubService : uses
AssetViewModel "1" o-- "1" AssetRepositoryService : uses
WarehouseViewModel "1" o-- "1" WarehouseRepositoryService : uses
AssetRepositoryService "1" o-- "1" FirebaseService : uses
WarehouseRepositoryService "1" o-- "1" FirebaseService : uses
LoginViewModel "1" o-- "1" AuthService : uses
LoginViewModel "1" o-- "1" FirebaseService : uses
FirebaseService "1" o-- "*" Asset : manages
FirebaseService "1" o-- "*" Warehouse : manages
FirebaseService "1" o-- "1" FirebaseService.UserData : uses
```


---

## **App Setup**

### **Requirements**

* Visual Studio 2022+
* .NET 8 SDK
* Android/iOS emulator or device
* Azure account
* Firebase project with Realtime Database and Authentication enabled

### **Steps**

1. **Clone the repo**

   ```bash
   git clone https://github.com/420-6A6-6P3-W25/final-project-safestock.git
   ```

2. **Configure Firebase**

   * Configure Firebase Authentication with email/password and a Realtime Database node like:

     ```json
     users/
       manager@gmail/
         role: manager
       security@gmail/
         role: security
     ```

4. **Configure Azure IoT Hub**

   * Create a Hub and register device(s).
   * Add connection strings to `appsettings.json`.

5. **Run the App**

   * Launch in Visual Studio and test with login:

     ```
     security@gmail.com / security
     manager@gmail.com / manager
     ```

---

## **IoT Hub Integration**

* Uses Azure.Messaging.EventHubs.Processor for live telemetry.
* Supports Direct Methods: `control_actuator`, `is_online`.
* Twin Properties used for config updates (e.g., temperature thresholds).

---

## **Authentication**

* Firebase Authentication: Role-based login using email/password.
* User roles dictate accessible features (e.g., security vs manager views).

---

## **Database**

* Firebase Realtime Database stores user roles, warehouse data and asset data.

---

## **Future Work**

* Allowing user to turn off/on notifications in settings.
* Sends alerts if an asset leaves a geofenced area.
  
---

## **Bonus Features**

* Auto-fan activation via threshold-based rules (ALREADY IMPLEMENTED)
* Camera for intrusion detection (security cameras).
