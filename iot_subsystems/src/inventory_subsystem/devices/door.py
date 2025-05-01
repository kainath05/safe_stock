import random
from gpiozero import Button
from common.devices.sensor import Sensor, Reading, Measurement
import logging

logger = logging.getLogger(__name__)


class MockMagneticDoorSensor(Sensor):
    def __init__(self) -> None:
        self.measurement = Measurement.DOOR

    def read_sensor(self) -> Reading:
        try:
            is_closed = random.choice([True, False])
            reading = Reading(value=str(is_closed), measurement=self.measurement)
            logger.info(f"Door {'CLOSED' if is_closed else 'OPEN'}")
            return reading
        except Exception as e:
            logger.error(f"Error reading mock door sensor: {str(e)}")
            return None


class MagneticDoorSensor(Sensor):
    def __init__(self, device: Button) -> None:
        self.device = device
        self.measurement = Measurement.DOOR

    def read_sensor(self) -> Reading:
        try:
            # For a pull-up button:
            # - pin LOW (False) means pressed (closed)
            # - pin HIGH (True) means not pressed (open)
            is_closed = self.device.is_pressed
            reading = Reading(value=str(is_closed), measurement=self.measurement)
            logger.info(f"Door {'CLOSED' if is_closed else 'OPEN'}")
            return reading
        except Exception as e:
            logger.error(f"Error reading door sensor: {str(e)}")
            return None


if __name__ == "__main__":
    logging.basicConfig(
        level=logging.INFO,
        format="%(asctime)s - %(name)s - %(levelname)s - %(message)s",
    )

    import time

    try:
        sensor = MagneticDoorSensor(pin=17)

        while True:
            reading = sensor.read_sensor()
            print(f"Door Open: {reading.value} {reading.measurement.unit}")
            time.sleep(1)
    except KeyboardInterrupt:
        logger.info("Door sensor test stopped by user")
    except Exception:
        pass
