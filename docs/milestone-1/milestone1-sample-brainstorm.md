# Project Brainstorming

## Purpose

**Smart Warehouse & Inventory Management System**

Warehouses need an efficient way to track inventory levels, monitor environmental conditions, and enhance security. Traditional manual tracking can lead to misplaced goods, theft, or poor storage conditions that damage inventory. This smart IoT solution will provide real-time monitoring, security alerts, and automated tracking of assets using cloud-based data and a mobile app.

**User Profiles:**

- Warehouse Manager: Monitors inventory levels and environmental conditions.
- Security Officer: Detects unauthorized access.

## Subsystems

### Subsystem 1
 
**Inventory Tracking & Security**

Ensures inventory security and prevent unauthorized access using buzzers and magnetic door sensors. Alerts when inventory doors are opened without authorization. 

**How It Works:**
- If the magnetic door sensor detects unauthorized access, the buzzer sounds and a notification is sent via the mobile app.
- The motion sensor detects unexpected movement in storage areas and alerts security.
- The RGB LED Stick turns red if security is breached and green if everything is normal.
- The mobile app provides real-time logs of all security events.

#### Devices

Sensors: 
- Magnetic door sensor reed switch: Digital, [Material](https://abra-electronics.com/electromechanical/switches/magnetic-reed-switches/sec-100-magnetic-door-sensor-no.html), [Example](https://www.electroniclinic.com/reed-switch-with-raspberry-pi-interfacing-and-python-programming/)
- PIR Motion Sensor: Digital, [Material](https://wiki.seeedstudio.com/Grove-Adjustable_PIR_Motion_Sensor/), [Example](https://wiki.seeedstudio.com/Grove-Adjustable_PIR_Motion_Sensor/#play-with-arduino)
  
Actuators: 
- reTerminal’s built-in buzzer: I2C (I/O expander), [Material](https://wiki.seeedstudio.com/reTerminal-hardware-interfaces-usage/#buzzer), [Example](https://github.com/Seeed-Studio/Seeed_Python_RPi#buzzer-test)
- RGB LED Stick (Alerts): PWM, [Material](https://wiki.seeedstudio.com/Grove-RGB_LED_Stick-10-WS2813_Mini/#docusaurus_skipToContent_fallback), [Example](https://learn.adafruit.com/neopixels-on-raspberry-pi/overview)

### Subsystem 2

**Climate Control & Storage Conditions**

Monitors warehouse conditions and triggers climate control.

**How It Works:**
- The AHT20 sensor constantly monitors temperature and humidity.
- If the temperature exceeds a set threshold (e.g., above 30°C), the cooling fan activates automatically.
- If the noise detector picks up unusual sounds (e.g., loud machinery, potential break-in), an alert is sent to the mobile app.
- The mobile app allows manual fan control and displays temperature trends.

#### Devices

Sensors: 
- AHT20 (Temp & Humidity): I2C, [Material](https://wiki.seeedstudio.com/Grove-AHT20-I2C-Industrial-Grade-Temperature%26Humidity-Sensor/), [Example](https://docs.google.com/document/d/1M3LKarz0A299S5vM3ysqtHiEnGWiEEBzVWy4iCj3lYc/edit?usp=sharing)
- Noise Detector: Analog, [Material](https://wiki.seeedstudio.com/Grove-Loudness_Sensor/), [Example](https://docs.google.com/document/d/1-H11p5e-HsdLQ4isPcim3jEzQ005bsckOcPwPpzzdTI/edit?usp=sharing)

Actuators: 
- Cooling Fan: Digital, [Material](https://abra-electronics.com/thermal-management/fans/dc-fans-5v/5v-cooling-fan-40mm-x-10mm.html), [Example](https://docs.google.com/document/d/1M3LKarz0A299S5vM3ysqtHiEnGWiEEBzVWy4iCj3lYc/edit?usp=sharing)

### Subsystem 3

**Asset Tracking & Geofencing**

Track valuable assets and prevent unauthorized movement.

**How It Works:**
- The GPS module tracks high-value inventory (e.g., machinery, electronic equipment) and updates location in real-time.
- The reTerminal accelerometer detects movement of stored goods. If an item is moved without authorization, the buzzer sounds.
- The mobile app shows real-time asset locations and alerts the warehouse manager if an item leaves the geofenced area.
 
#### Devices

Sensors: 
- GPS Module (Air530): Serial, [Material](https://wiki.seeedstudio.com/Grove-GPS-Air530/), [Example](https://github.com/microsoft/IoT-For-Beginners/tree/main/3-transport/lessons/1-location-tracking)
- reTerminal Accelerometer: I2C, [Material](https://wiki.seeedstudio.com/reTerminal-hardware-interfaces-usage/#accelerometer), [Example](https://github.com/Seeed-Studio/Seeed_Python_ReTerminal#accelerometer-test)
  
Actuators: 
- Buzzer for misplaced asset alerts: I2C (I/O expander), [Material](https://wiki.seeedstudio.com/reTerminal-hardware-interfaces-usage/#buzzer), [Example](https://github.com/Seeed-Studio/Seeed_Python_ReTerminal#buzzer-test)
