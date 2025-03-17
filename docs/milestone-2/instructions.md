# Milestone 2: Project Proposal

## **Project Title:**

**Smart Warehouse & Inventory Management System**

## **Context**

Warehouses face significant challenges in tracking inventory, maintaining optimal storage conditions, and ensuring security. Traditional manual tracking is prone to errors, leading to misplaced goods, theft, or damage due to poor environmental conditions. A smart IoT-based solution can enhance efficiency by providing real-time monitoring, automated tracking, and security alerts through a cloud-connected mobile app.

## **User Needs**

### **User Profiles**

- **Warehouse Manager:** Requires real-time monitoring of inventory levels, environmental conditions, and asset tracking.
- **Security Officer:** Needs alerts on unauthorized access or movement within restricted areas.
- **Maintenance Staff:** Requires notifications on temperature, humidity, and noise levels to maintain storage conditions.

## **Proposed Solution**

The Smart Warehouse & Inventory Management System is an IoT-based solution that integrates various sensors and actuators to monitor inventory, security, and climate conditions. The system will consist of three main subsystems:

1. **Inventory Tracking & Security** - Prevents unauthorized access using magnetic door sensors and motion detectors.
2. **Climate Control & Storage Conditions** - Maintains optimal temperature and humidity levels.
3. **Asset Tracking & Geofencing** - Tracks high-value items using GPS and accelerometers.

The system will be managed via a **Maui C# mobile app**, providing real-time alerts and control options.

---

## **Functional Overview**

### **Subsystem 1: Inventory Tracking & Security**

#### **Functionality**

- Monitors warehouse entry points using magnetic door sensors.
- Detects unauthorized movement via PIR motion sensors.
- Alerts security via a buzzer and mobile notifications.
- Uses an RGB LED stick to indicate security status (Green: Secure, Red: Breach).

#### **Devices**

- **Sensors:**
  - Magnetic Door Sensor (Digital)
  - PIR Motion Sensor (Digital)
- **Actuators:**
  - reTerminal’s Built-in Buzzer (I2C)
  - RGB LED Stick (PWM)

---

### **Subsystem 2: Climate Control & Storage Conditions**

#### **Functionality**

- Monitors temperature and humidity with an AHT20 sensor.
- Activates cooling fans when the temperature exceeds a threshold.
- Detects unusual noise levels and alerts the maintenance team.
- Allows manual fan control via the mobile app.

#### **Devices**

- **Sensors:**
  - AHT20 Temperature & Humidity Sensor (I2C)
  - Noise Detector (Analog)
- **Actuators:**
  - Cooling Fan (Digital)

---

### **Subsystem 3: Asset Tracking & Geofencing**

#### **Functionality**

- Tracks asset locations using GPS.
- Detects unauthorized movement with an accelerometer.
- Sends alerts if an asset leaves a geofenced area.
- Triggers a buzzer if unauthorized movement is detected.

#### **Devices**

- **Sensors:**
  - GPS Module (Air530 - Serial)
  - reTerminal Accelerometer (I2C)
- **Actuators:**
  - reTerminal Buzzer (I2C)

---

## **App Development (Maui C#)**

### **Screen Design**

#### **Wireframe Overview**

The app will have multiple screens to provide real-time insights and control options:

1. **Dashboard:** Displays overall warehouse status with alerts.
2. **Inventory Monitoring:** Lists all tracked inventory with security statuses.
3. **Climate Control:** Shows temperature/humidity levels with fan control.
4. **Asset Tracking:** Displays asset locations and geofencing alerts.
5. **Settings & Notifications:** Allows customization of alerts and security preferences.

**Wireframe Tools:**

- Figma
- Justinmind
- Balsamiq

Navigation will be facilitated using a bottom navigation bar, with arrows and notes explaining transitions between screens.

---

## **Epic User Stories**

1. **As a warehouse manager, I want to monitor the inventory status in real-time so that I can prevent stock misplacement and theft.**
2. **As a security officer, I want to receive alerts when unauthorized access occurs so that I can take immediate action.**
3. **As a maintenance staff member, I want to monitor temperature and humidity levels so that I can ensure proper storage conditions.**
4. **As an operations manager, I want to track asset movements so that I can prevent losses and unauthorized movement of high-value items.**

Each of these user stories will be documented as GitHub Issues within the project repository.

---

## **Conclusion**

This IoT-powered Smart Warehouse & Inventory Management System will provide an efficient and automated solution for inventory tracking, security, and climate control. Using **Maui C#**, the mobile app will offer a seamless interface for real-time monitoring, alerting, and control. By implementing this solution, warehouses can significantly improve their operational efficiency and security.

WareGuard – Combines "Warehouse" and "Guard" for security and monitoring.
InvenSync – A smart name emphasizing synchronized inventory tracking.
StockSentinel – Highlights real-time inventory and security monitoring.
SmartVault – Suggests a secure, tech-powered warehouse system.
TrackHub – Emphasizes asset tracking and warehouse management.
OptiWare – Short for "Optimized Warehouse Management."
GuardianWare – A security-focused name for warehouse protection.
IoTventory – A play on "IoT" and "Inventory" for a high-tech feel.
LogiTrack – Combines "Logistics" and "Tracking" for efficiency.
SafeStock – Highlights security and inventory management.
