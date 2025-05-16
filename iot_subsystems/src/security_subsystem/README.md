# Kainath Ahmed's Security Subsystem

## IoT Device Name

**IOT DEVICE:** `lab6-device`

---

## Devices Used

| Device                 | Connection Type | GPIO Pin / Interface | Description |
|------------------------|-----------------|-----------------------|-------------|
| PIR Motion Sensor      | Digital         | GPIO16                | Detects movement in the area, used to detect unauthorized presence. |
| Magnetic Door Sensor   | Digital         | GPIO5                | Monitors if the door is open or closed. Triggered when a door is opened without authorization. |
| LED Actuator           | PWM (Digital)   | GPIO12                | Controls a PWM LED for status indication. |
| Buzzer Actuator        | I2C             | I2C Bus 1             | Used to sound an alarm when a security breach is detected. |

---

## Device Implementation Status

| Device                 | Status         | Issue Tracker Link |
|------------------------|----------------|---------------------|
| PIR Motion Sensor      | ✅ Implemented | https://github.com/420-6A6-6P3-W25/final-project-kab-innovations/issues/42                |
| Magnetic Door Sensor   | ✅ Implemented | https://github.com/420-6A6-6P3-W25/final-project-kab-innovations/issues/43                 |
| LED Actuator           | ✅ Implemented | https://github.com/420-6A6-6P3-W25/final-project-kab-innovations/issues/44                 |
| Buzzer Actuator        | ✅ Implemented | https://github.com/420-6A6-6P3-W25/final-project-kab-innovations/issues/45                |
| Iot Hub                | ✅ Implemented | https://github.com/420-6A6-6P3-W25/final-project-kab-innovations/issues/47, https://github.com/420-6A6-6P3-W25/final-project-safestock/issues/67, https://github.com/420-6A6-6P3-W25/final-project-safestock/issues/68, https://github.com/420-6A6-6P3-W25/final-project-safestock/issues/69, https://github.com/420-6A6-6P3-W25/final-project-safestock/issues/70         |

---