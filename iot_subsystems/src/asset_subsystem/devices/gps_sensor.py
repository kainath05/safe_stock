# File: src/asset_subsystem/devices/gps_sensor.py

import logging
import random

import serial
import time

from common.devices.sensor import Measurement, Reading, Sensor

logger = logging.getLogger(__name__)


class MockGPSSensor(Sensor):
    def __init__(self):
        self.measurement = Measurement.GPS
        self.device = None

    def read_sensor(self) -> Reading:
        # Return a random lat/lon for testing
        lat = random.uniform(-90, 90)
        lon = random.uniform(-180, 180)
        reading = Reading(value=(lat, lon), measurement=self.measurement)

        logger.info("GPS")
        logger.info("GPS %s", reading.value)
        return reading


# TO RUN SUBSYSTEM
# sudo PYTHONPATH=src $(which python) src/asset_subsystem


class GPSSensor(Sensor):
    """GPS sensor that reads latitude and longitude from Air530 module."""

    def __init__(self, port="/dev/ttyS0", baudrate=9600, timeout=1):
        self.measurement = Measurement.GPS
        self.last_read_time = 0
        self.min_interval = 3
        self.last_reading = Reading((0.0, 0.0), self.measurement)

        try:
            self.device = serial.Serial(port, baudrate=baudrate, timeout=timeout)
        except serial.SerialException as e:
            logger.error(f"Error opening GPS serial port: {e}")
            self.device = None

    def read_sensor(self) -> Reading:
        now = time.time()

        try:
            for _ in range(30):
                if not self.device.in_waiting:
                    continue

                line = self.device.readline().decode(errors="ignore").strip()
                if "$GNGGA" in line:
                    data = line.split(",")
                    if data[2] and data[3] and data[4] and data[5]:
                        lat = self._parse_latitude(data[2], data[3])
                        lon = self._parse_longitude(data[4], data[5])
                        self.last_reading = Reading((lat, lon), self.measurement)
                        self.last_read_time = now
                        logger.info("GPS %s", self.last_reading)
                        return self.last_reading
        except Exception as e:
            logger.warning(f"GPS read error: {e}")

        self.last_read_time = now
        logger.info("GPS %s", self.last_reading)
        return self.last_reading

    def _parse_latitude(self, raw, direction):
        degrees = float(raw[:2])
        minutes = float(raw[2:])
        lat = degrees + minutes / 60
        return lat if direction == "N" else -lat

    def _parse_longitude(self, raw, direction):
        degrees = float(raw[:3])
        minutes = float(raw[3:])
        lon = degrees + minutes / 60
        return lon if direction == "E" else -lon
