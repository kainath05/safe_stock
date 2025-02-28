# Project Brainstorming

Once you are finished brainstorming your project ideas, fill in each of the sections below. You can continually update this project up to the morning of March 10th (the deadline).

**NOTE:** you should delete the initial sentences provided for each section (only include your own writing).

## Purpose

**Smart Warehouse & Inventory Management System**

Warehouses need an efficient way to track inventory levels, monitor environmental conditions, and enhance security. Traditional manual tracking can lead to misplaced goods, theft, or poor storage conditions that damage inventory. This smart IoT solution will provide real-time monitoring, security alerts, and automated tracking of assets using cloud-based data and a mobile app.

User Profiles:

Warehouse Manager: Monitors inventory levels and environmental conditions.
Security Officer: Detects unauthorized access.

## Subsystems

### Subsystem 1
 
**Inventory Tracking & Security**

Ensures inventory security and prevent unauthorized access using buzzers and magnetic door sensors. Alerts when inventory doors are opened without authorization. 

⚙️ How It Works:
✅ If the magnetic door sensor detects unauthorized access, the buzzer sounds and a notification is sent via the mobile app.
✅ The motion sensor detects unexpected movement in storage areas and alerts security.
✅ The RGB LED Stick turns red if security is breached and green if everything is normal.
✅ The mobile app provides real-time logs of all security events.

#### Devices

Sensors: 
- Magnetic door sensor reed switch: Digital, https://www.electroniclinic.com/reed-switch-with-raspberry-pi-interfacing-and-python-programming/
- PIR Motion Sensor: Digital, [Link](https://wiki.seeedstudio.com/Grove-Adjustable_PIR_Motion_Sensor/#play-with-arduino)
  
Actuators: 
- reTerminal’s built-in buzzer: I2C (I/O expander), https://github.com/Seeed-Studio/Seeed_Python_RPi#buzzer-test
- RGB LED Stick (Alerts): PWM, https://learn.adafruit.com/neopixels-on-raspberry-pi/overview 

### Subsystem 2

Write 2-3 sentences outlining the purpose of your subsystem, and how it fits in to the overall project.

#### Devices

List, or put in a table, the devices your subsystem will use. 

For each device, include the Component name, Interface type, and link to any documentation you can find about that device.

### Subsystem 3

Write 2-3 sentences outlining the purpose of your subsystem, and how it fits in to the overall project.

#### Devices

List, or put in a table, the devices your subsystem will use. 

For each device, include the Component name, Interface type, and link to any documentation you can find about that device.
