# Brayden Fournier’s **Asset Subsystem**

## IoT Device Name  
**IOT DEVICE:** `lab6-device`

---

## Devices Used

| Device | Connection Type | GPIO Pin / Interface | Description |
|--------|-----------------|----------------------|-------------|
| **GPS Sensor (Air530)** | UART (serial) | `/dev/ttyS0` | Provides latitude & longitude of the vehicle for live tracking. |
| **Accelerometer (LIS3DHTR)** | I²C | I²C bus 1 | Detects movement/vibration to flag towing or break-ins. |
| **Buzzer Actuator** | PWM (digital) | `GPIO18` | Sounds an audible alarm when unauthorized movement is detected. |

---

## Device Implementation Status

| Device | Status | Issue-tracker Link |
|--------|--------|--------------------|
| GPS Sensor | ⚠️ Mock only / not production | [#101](https://github.com/your-org/your-repo/issues/101) |
| Accelerometer | ⚠️ Mock only / not production | [#102](https://github.com/your-org/your-repo/issues/102) |
| Buzzer Actuator | ✅ Implemented | [#103](https://github.com/your-org/your-repo/issues/103) |
| **Azure IoT Hub integration** | ✅ Implemented | [#104](https://github.com/your-org/your-repo/issues/104) |



---

### Quick Start (Development)

```bash
git clone https://github.com/your-org/final-project-kab-innovations.git
cd iot_subsystems
python -m venv .venv && source .venv/bin/activate
pip install -e ".[dev]"

export ENVIRONMENT=DEVELOPMENT   # uses keyboard + mock devices
python -m asset_subsystem        # or: python src/asset_subsystem/runner.py
