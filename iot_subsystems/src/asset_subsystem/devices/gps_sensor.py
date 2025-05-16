# File: src/asset_subsystem/devices/gps_sensor.py

import logging
import random

import serial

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


class GPSSensor(Sensor):
    """GPS sensor that reads latitude and longitude from Air530 module."""

    def __init__(self, port="/dev/ttyS0", baudrate=9600, timeout=1):
        self.measurement = Measurement.GPS
        try:
            self.device = serial.Serial(port, baudrate=baudrate, timeout=timeout)
        except serial.SerialException as e:
            logger.error(f"Error opening GPS serial port: {e}")
            self.device = None

    def read_sensor(self) -> Reading:
        if not self.device:
            return Reading("GPS sensor unavailable", self.measurement)

        try:
            for _ in range(20):  # Try reading multiple lines
                line = self.device.readline()
                if not line:
                    continue  # Skip if nothing was read
                line = line.decode(errors="ignore")
                if "$GNGGA" in line:
                    data = line.split(",")
                    if data[2] and data[4]:  # Ensure lat/lon fields are populated
                        lat = self._parse_latitude(data[2], data[3])
                        lon = self._parse_longitude(data[4], data[5])
                        return Reading(f"{lat:.6f},{lon:.6f}", self.measurement)
        except Exception as e:
            logger.warning(f"Failed to read GPS data: {e}")

        return Reading("No valid GPS data", self.measurement)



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
