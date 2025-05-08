# File: src/asset_subsystem/devices/gps_sensor.py

import logging
from common.devices.sensor import Sensor, Reading, Measurement
import random


import serial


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
            reading = Reading("GPS sensor unavailable", self.measurement)
            logger.info("GPS")
            logger.info("GPS %s", reading.value)
            return reading

        try:
            line = self.device.readline().decode(errors="ignore")
            if "$GPGGA" in line:
                data = line.split(",")
                lat = self._parse_latitude(data[2], data[3])
                lon = self._parse_longitude(data[4], data[5])
                reading = Reading(f"{lat:.6f},{lon:.6f}", self.measurement)
                logger.info("GPS")
                logger.info("GPS %s", reading.value)
                return reading
        except Exception as e:
            logger.warning(f"Failed to read GPS data: {e}")
        reading = Reading("No valid GPS data", self.measurement)
        logger.info("GPS")
        logger.info("GPS %s", reading.value) 
        return reading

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
