# File: test_accel.py

import logging
from time import sleep
from asset_subsystem.devices.accelerometer_sensor import AccelerometerSensor

# Set logging level to see debug/info outputs
logging.basicConfig(level=logging.INFO)

sensor = AccelerometerSensor(threshold=0.2)  # Use lower threshold for easier triggering

while True:
    reading = sensor.read_sensor()
    print(f"Movement Detected? {reading.value}")
    sleep(1)
