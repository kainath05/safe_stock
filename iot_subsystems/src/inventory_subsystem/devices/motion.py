from typing import Optional
from grove.grove_mini_pir_motion_sensor import GroveMiniPIRMotionSensor
from common.devices.sensor import Sensor, Reading, Measurement

class MotionSensor(Sensor):
    def __init__(self, pin: int, device: Optional[GroveMiniPIRMotionSensor] = None):
        self.device = device or GroveMiniPIRMotionSensor(pin)
        self.measurement = Measurement.MOTION
        self.last_motion = False

        def on_motion():
            print("Motion detected.")
            self.last_motion = True

        self.device.on_detect = on_motion

    def read_sensor(self) -> Reading:
        val = self.last_motion
        self.last_motion = False 
        return Reading(value=str(val), measurement=self.measurement)

if __name__ == "__main__":
    sensor = MotionSensor(pin=5) 
    reading = sensor.read_sensor()
    print(f"Motion: {reading.value} {reading.measurement.unit}")
