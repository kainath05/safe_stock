# SafeStock — Cloud-Connected IoT Warehouse Management System

![C#](https://img.shields.io/badge/C%23-512BD4?style=for-the-badge&logo=dotnet&logoColor=white)
![.NET](https://img.shields.io/badge/.NET_MAUI-512BD4?style=for-the-badge&logo=dotnet&logoColor=white)
![Azure](https://img.shields.io/badge/Azure_IoT_Hub-0078D4?style=for-the-badge&logo=microsoftazure&logoColor=white)
![Firebase](https://img.shields.io/badge/Firebase-FFCA28?style=for-the-badge&logo=firebase&logoColor=black)
![Raspberry Pi](https://img.shields.io/badge/Raspberry_Pi-A22846?style=for-the-badge&logo=raspberrypi&logoColor=white)

## Overview

SafeStock is a cloud-connected Internet of Things (IoT)
warehouse management system designed to improve asset
security, environmental monitoring, and operational
efficiency.

The platform integrates physical sensors, cloud
infrastructure, and a cross-platform mobile application
to provide real-time visibility and remote control of
warehouse operations.

Built using Microsoft Azure IoT Hub, .NET MAUI,
Firebase, and Raspberry Pi-based hardware, SafeStock
demonstrates the integration of cloud computing,
distributed systems, IoT security, and mobile
application development.

## Key Features

### Security and Intrusion Detection

- Real-time motion and door monitoring.
- Automated intrusion detection.
- Audible and visual security alerts.
- Remote monitoring through the mobile application.
- Role-based access for managers and security personnel.

### Cloud and IoT Integration

- Bidirectional communication using Azure IoT Hub.
- Real-time sensor telemetry processing.
- Remote actuator control using Azure Direct Methods.
- Device configuration through Azure Device Twins.
- Event-driven communication between connected devices
  and the mobile application.

### Environmental Monitoring

- Real-time temperature and humidity monitoring.
- Configurable temperature thresholds.
- Automatic and manual cooling fan control.
- Environmental noise detection.

### Asset Tracking

- GPS-based asset location monitoring.
- Accelerometer-based movement detection.
- Alerts triggered by detected asset movement.
- Centralized warehouse and asset information.

### Mobile Application

- Cross-platform application built with .NET MAUI.
- Real-time warehouse dashboard.
- Firebase email and password authentication.
- Manager and security personnel interfaces.
- Remote control of connected IoT devices.

## System Architecture

```mermaid
flowchart TD

    subgraph Hardware["IoT Hardware"]
        Motion["Motion Sensor"]
        Door["Door Sensor"]
        Climate["Temperature and Humidity"]
        GPS["GPS and Accelerometer"]
        Controller["Seeed reTerminal / Raspberry Pi"]
        Actuators["Fan, Buzzer and LEDs"]

        Motion --> Controller
        Door --> Controller
        Climate --> Controller
        GPS --> Controller
        Controller --> Actuators
    end

    subgraph Cloud["Cloud Infrastructure"]
        Azure["Microsoft Azure IoT Hub"]
        Events["Azure Event Hubs"]
        Auth["Firebase Authentication"]
        Database["Firebase Realtime Database"]

        Azure --> Events
    end

    subgraph Application["Mobile Application"]
        App[".NET MAUI Application"]
        Manager["Manager Interface"]
        Security["Security Interface"]

        App --> Manager
        App --> Security
    end

    Controller -->|Sensor Telemetry| Azure
    Azure -->|Device Commands| Controller
    Events -->|Live Telemetry| App
    App -->|Direct Methods| Azure
    App <-->|Authentication| Auth
    App <-->|Warehouse and Asset Data| Database
```

## Technology Stack

| Category | Technologies |
| --- | --- |
| Programming | C#, .NET |
| Mobile Development | .NET MAUI |
| Cloud Infrastructure | Microsoft Azure IoT Hub |
| Event Processing | Azure Event Hubs |
| Authentication | Firebase Authentication |
| Database | Firebase Realtime Database |
| IoT Hardware | Raspberry Pi CM4, Seeed reTerminal |
| Sensors | PIR, GPS, AHT20, Accelerometer |
| Architecture | MVVM, Event-Driven Communication |
| Version Control | Git, GitHub |

## Azure IoT Hub Integration

Azure IoT Hub serves as the communication layer
between the physical warehouse devices and the
mobile application.

### Telemetry Processing

Connected devices transmit sensor readings and
warehouse status information to Azure IoT Hub.

The mobile application processes incoming events
using Azure.Messaging.EventHubs.Processor, allowing
users to monitor warehouse conditions in real time.

### Direct Methods

Azure IoT Hub Direct Methods enable remote
interaction with connected devices.

Supported methods include:

- `control_actuator` — Controls connected actuators.
- `is_online` — Checks device availability.

### Device Twins

Azure Device Twins are used to manage device
configuration, including temperature thresholds
and other configurable settings.

## Security and Authentication

SafeStock integrates Firebase Authentication
to manage user authentication and application roles.

| Role | Responsibilities |
| --- | --- |
| Manager | Warehouse operations, asset and environmental monitoring |
| Security | Security monitoring and intrusion detection |

The physical security subsystem uses motion and
door sensors to identify potential intrusions and
activate local alarms and visual indicators.

This project is an academic prototype and has not
undergone a formal production security assessment.

## Hardware Components

| Component | Purpose |
| --- | --- |
| Seeed reTerminal | Main IoT controller |
| Raspberry Pi CM4 | Embedded computing platform |
| PIR Motion Sensor | Movement detection |
| Magnetic Door Sensor | Door status monitoring |
| AHT20 Sensor | Temperature and humidity |
| Noise Detector | Environmental noise monitoring |
| GPS Module | Asset location tracking |
| Accelerometer | Asset movement detection |
| Cooling Fan | Environmental control |
| Buzzer | Audible security alerts |
| LED Stick | Visual status indicators |

## Repository Structure

```text
safe_stock/
├── Mobile_App/
│   └── SafeStock/          # .NET MAUI application
├── iot_subsystems/         # Connected IoT subsystems
├── docs/                   # Project documentation
├── pictures/               # Project images
├── .vscode/                # Development configuration
└── README.md
```

## Getting Started

### Prerequisites

- Visual Studio with .NET MAUI development support
- .NET 8 SDK
- Android or iOS emulator, or compatible device
- Microsoft Azure account
- Azure IoT Hub instance
- Firebase project
- Compatible IoT hardware for physical testing

### 1. Clone the Repository

```bash
git clone https://github.com/kainath05/safe_stock.git
cd safe_stock
```

### 2. Configure Azure IoT Hub

- Create an Azure IoT Hub instance.
- Register the required IoT devices.
- Configure device authentication.
- Configure the application to communicate with
  your Azure resources.

Use your own development credentials and avoid
committing connection strings or secrets to
version control.

### 3. Configure Firebase

- Create a Firebase project.
- Enable email and password authentication.
- Enable Firebase Realtime Database.
- Configure the manager and security user roles.
- Create development accounts for testing.

### 4. Launch the Application

- Open the .NET MAUI solution in Visual Studio.
- Restore project dependencies.
- Configure the required cloud services.
- Select a compatible target device or emulator.
- Build and launch the application.

## Development Team

SafeStock was developed as a collaborative Computer
Science academic project at John Abbott College.

### Kainath Ahmed

**IoT Security and Cloud Integration**

- Developed the IoT security subsystem.
- Integrated motion and door sensors for intrusion
  detection.
- Developed Azure IoT Hub communication.
- Contributed to cloud-connected monitoring and
  device communication.

[GitHub Profile](https://github.com/kainath05)

### Amaan Afzal

**Climate Control and User Interface**

- Developed the environmental monitoring and
  climate control subsystem.
- Contributed to mobile application UI design.

### Brayden Andre Fournier

**Asset Tracking and Authentication**

- Developed asset tracking functionality.
- Configured Firebase Authentication.
- Contributed to user authentication and role
  management.

## Engineering Concepts

This project demonstrates practical experience in:

- Cloud-connected application development.
- Internet of Things and embedded systems.
- Event-driven software architecture.
- Distributed system communication.
- Real-time telemetry processing.
- Authentication and role-based access.
- Hardware and software integration.
- Object-oriented programming.
- Model-View-ViewModel (MVVM) architecture.
- Collaborative software development.

## Future Improvements

The following are proposed enhancements and are not
currently claimed as implemented features:

- [ ] Configurable notification preferences.
- [ ] Automated geofence violation alerts.
- [ ] Camera-based intrusion detection.
- [ ] Automated unit and integration testing.
- [ ] CI/CD pipelines using GitHub Actions.
- [ ] Automated cloud security configuration checks.
- [ ] Infrastructure provisioning using Terraform.
- [ ] Centralized application logging and monitoring.
- [ ] Improved cloud credential and secret management.
- [ ] Formal security and reliability assessment.

## Project Status

Completed academic prototype demonstrating cloud
computing, IoT security, distributed communication,
and cross-platform software engineering.

---

Developed as a Computer Science project at
John Abbott College.
