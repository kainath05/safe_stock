import asyncio
import contextlib
import logging
from pathlib import Path

from dotenv import dotenv_values

from asset_subsystem.devices.accelerometer_sensor import MockAccelerometerSensor, AccelerometerSensor
from asset_subsystem.devices.buzzer import BuzzerActuator, MockBuzzer, ReterminalBuzzer
from asset_subsystem.devices.gps_sensor import MockGPSSensor, GPSSensor
from asset_subsystem.interfaces.system_interface import (
    SystemKeyboardInterface,
    SystemReterminalInterface,
)
from asset_subsystem.iot.azure_device_client import AzureDeviceClient
from asset_subsystem.system import System
from common.devices.device_controller import DeviceController

logging.basicConfig(
    level=logging.DEBUG,
    format="%(asctime)s - %(levelname)s - %(message)s",
    handlers=[
        logging.StreamHandler(),
        logging.FileHandler("asset_subsystem.log"),
    ],
)

logger = logging.getLogger(__name__)


def main() -> None:
    env_path = Path(__file__).resolve().parents[1] / ".env"
    runtime_environment = dotenv_values(env_path).get("ENVIRONMENT", "DEVELOPMENT")

    if runtime_environment == "DEVELOPMENT":
        interface = SystemKeyboardInterface()
        gps = MockGPSSensor()
        accelerometer = MockAccelerometerSensor()
        buzzer = MockBuzzer()
    elif runtime_environment == "PRODUCTION":
        interface = SystemReterminalInterface()
        # Replace mocks with real hardware sensors when ready
        gps = GPSSensor()
        accelerometer = AccelerometerSensor()
        buzzer = ReterminalBuzzer()
    else:
        raise ValueError("ENVIRONMENT must be DEVELOPMENT or PRODUCTION.")

    sensors = [gps, accelerometer]
    actuators = [BuzzerActuator(device=buzzer)]

    device_controller = DeviceController(sensors=sensors, actuators=actuators)
    system = System(
        device_controller=device_controller,
        interface=interface,
        iot_device_client=AzureDeviceClient(),
    )

    try:
        print("Starting Asset Subsystem...")
        asyncio.run(system.loop())
    except StopAsyncIteration as e:
        logger.error(e)


if __name__ == "__main__":
    with contextlib.suppress(KeyboardInterrupt):
        main()
