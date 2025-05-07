# Amaan Afzal's Climate Subsystem

## IoT Device Name

**IOT DEVICE:**`lab6-device`

---

### Devices Used

| Device | Connection Type | GPIO Pin / Interface | Description                        |
|--------|-----------------|----------------------|------------------------------------|
| Fan    | PWM (Digital)   | GPIO12               | Controls whether fan is on or off. |

### Device Implementation Status

| Device | Status         | Issue Tracker Link |
|--------|----------------|---------------------|
| Fan    | ✅ Implemented | N/A                 |


----



## AHT20 IoT Device

**IOT DEVICE:** `aht20-device`

### Devices Used

| Device | Connection Type | GPIO Pin / Interface | Description                                                            |
|--------|-----------------|----------------------|------------------------------------------------------------------------|
| AHT20  | I2C             | I2C Bus 1            | Measures temperature and humidity levels for climate monitoring.       |

### Device Implementation Status

| Device         | Status         | Issue Tracker Link |
|----------------|----------------|---------------------|
| AHT20 Sensor   | ✅ Implemented | N/A                 |


----



## Sound Detector IoT Device

**IOT DEVICE:** `sound-detector-device`

### Devices Used

| Device                | Connection Type | GPIO Pin / Interface | Description                                          |
|-----------------------|-----------------|----------------------|------------------------------------------------------|
| Sound Detector Sensor | Digital (ADC)   | GPIO14               | Detects ambient sound levels using ADC measurements. |

### Device Implementation Status

| Device            | Status         | Issue Tracker Link |
|-------------------|----------------|---------------------|
| Sound Detector    | ✅ Implemented | N/A                 |