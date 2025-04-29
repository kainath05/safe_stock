from gpiozero import Button
from common.devices.sensor import Sensor, Reading, Measurement

class MagneticDoorSensor(Sensor):
    def __init__(self, pin: int):
        """Initialize the magnetic door sensor using a GPIO pin.

        Args:
            pin (int): GPIO pin connected to one side of the reed switch.
        """
        self.device = Button(pin, pull_up=True)  # Reed switches usually connect to ground when closed
        self.measurement = Measurement.DOOR

    def read_sensor(self) -> Reading:
        """Read the door sensor state.

        Returns:
            Reading: True if door is open (magnet moved away), False if closed (magnet in place).
        """
        is_open = not self.device.is_pressed  # When pressed, the switch is closed (magnet nearby)
        return Reading(value=str(is_open), measurement=self.measurement)


if __name__ == "__main__":
    import time

    sensor = MagneticDoorSensor(pin=17) 

    while True:
        reading = sensor.read_sensor()
        print(f"Door Open: {reading.value} {reading.measurement.unit}")
        time.sleep(1)
