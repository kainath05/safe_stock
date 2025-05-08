import contextlib
import logging
from random import choice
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
        self._motion_triggered = True
        if self.on_detect:
            self.on_detect()

    def clear_motion(self) -> None:
        self._motion_triggered = False

    def simulate_random_motion(self) -> None:
        if choice([True, False]):
            self.simulate_motion()


class MotionSensor(Sensor):
    def __init__(self, device: GroveMiniPIRMotionSensor) -> None:
        self.device = device
        self.measurement = Measurement.MOTION
        self.last_motion = False

        def on_motion():
            self.last_motion = True

        self.device.on_detect = on_motion

    def read_sensor(self) -> Reading:
        if hasattr(self.device, "simulate_random_motion"):
            self.device.simulate_random_motion()

        val = self.last_motion
        self.last_motion = False

        status = "Motion detected" if val else "No motion detected"
        logger.info(status)

        reading = Reading(value=str(val), measurement=self.measurement)
        return reading


def main() -> None:
    """Standalone test loop for motion sensor.

    Usage:
        $ PYTHONPATH=src:${PYTHONPATH} python src/security_subsystem/devices/motion.py
    """
    # mock_device = MockGroveMiniPIRMotionSensor(pin=17)
    # sensor = MotionSensor(device=GroveMiniPIRMotionSensor(pin=23))

    # while True:
    #     # if random() < 0.33:
    #     sensor.read_sensor()
    #     #     mock_device.simulate_motion()
    #     # logger.info(sensor.read_sensor())
    #     sleep(1)

    pir = GroveMiniPIRMotionSensor(16)

    def callback():
        print("Motion detected.")

    pir.on_detect = callback

    while True:
        sleep(1)


if __name__ == "__main__":
    with contextlib.suppress(KeyboardInterrupt):
        main()
