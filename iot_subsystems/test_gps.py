# test_gps.py
import time
from asset_subsystem.devices.gps_sensor import GPSSensor

sensor = GPSSensor()

while True:
    reading = sensor.read_sensor()
    print(f"Latitude,Longitude: {reading.value}")
    time.sleep(2)
