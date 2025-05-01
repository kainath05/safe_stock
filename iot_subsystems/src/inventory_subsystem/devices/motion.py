import contextlib
import logging
from random import choice, random
from time import sleep

from grove.grove_mini_pir_motion_sensor import GroveMiniPIRMotionSensor
from common.devices.sensor import Sensor, Reading, Measurement

logger = logging.getLogger(__name__)


class MockGroveMiniPIRMotionSensor:
    def __init__(self, pin: int = 17) -> None:
        self.pin = pin
        self.on_detect = None
        self._motion_triggered = False

    def simulate_motion(self) -> None:
        """Simulate motion detection event."""
        self._motion_triggered = True
        if self.on_detect:
            self.on_detect()

    def clear_motion(self) -> None:
        """Clear any pending motion detection."""
        self._motion_triggered = False

    def simulate_random_motion(self) -> None:
        """Randomly simulate motion with 50% chance."""
        if choice([True, False]):
            self.simulate_motion()


class MotionSensor(Sensor):
    def __init__(self, device: GroveMiniPIRMotionSensor) -> None:
        self.device = device
        self.measurement = Measurement.MOTION
        self.last_motion = False

        def on_motion():
            logger.info("Motion detected.")
            self.last_motion = True

        self.device.on_detect = on_motion

    def read_sensor(self) -> Reading:
        if hasattr(self.device, "simulate_random_motion"):
            self.device.simulate_random_motion()
        val = self.last_motion
        self.last_motion = False
        reading = Reading(value=str(val), measurement=self.measurement)
        logger.info(reading)
        return reading


def main() -> None:
    """Standalone test loop for motion sensor.

    Usage:
        $ PYTHONPATH=src:${PYTHONPATH} python src/example_system/devices/motion.py
    """
    mock_device = MockGroveMiniPIRMotionSensor(pin=17)
    sensor = MotionSensor(device=mock_device)

    while True:
        if random() < 0.33:
            mock_device.simulate_motion()
        logger.info(sensor.read_sensor())
        sleep(1)


if __name__ == "__main__":
    with contextlib.suppress(KeyboardInterrupt):
        logging.basicConfig(level=logging.INFO)
        main()
