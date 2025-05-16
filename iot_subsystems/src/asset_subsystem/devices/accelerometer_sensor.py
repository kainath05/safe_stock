# File: src/asset_subsystem/devices/accelerometer.py
# Project: final-project-kab-innovations
# Creation date: 05 May 2025
# Author: braydenfournier
# -----
# Accelerometer sensor for detecting motion from built-in LIS3DHTR on reTerminal.

import logging
import random

from common.devices.sensor import Measurement, Reading, Sensor

logger = logging.getLogger(__name__)


class MockAccelerometerSensor(Sensor):
    """Mock version of the reTerminal accelerometer for testing."""

    def __init__(self):
        self.device = None
        self.measurement = Measurement.MOVEMENT

    def read_sensor(self) -> Reading:
        # Randomly simulate motion detection
        movement_detected = random.choice([True, False])
        reading = Reading(movement_detected, self.measurement)
        logger.info("MOVEMENT")
        logger.info("MOVEMENT %s", reading.value)
        return reading


class AccelerometerSensor(Sensor):
    """Sensor for the LIS3DHTR accelerometer built into the reTerminal.

    Returns True if movement is detected above a threshold.
    """

    def __init__(self, threshold: float = 1):
        self.measurement = Measurement.MOVEMENT
        self.threshold = threshold
        try:
            import seeed_python_reterminal.core as rt

            self.rt = rt
        except ImportError as e:
            logger.error(f"Accelerometer module import failed: {e}")
            self.rt = None

    def read_sensor(self) -> Reading:
        if not self.rt:
            reading = Reading("False", self.measurement)
            logger.info("MOVEMENT")
            logger.info("MOVEMENT %s", reading.value)
            return reading
        try:
            x, y, z = self.rt.get_accelerometer_data()
            logger.debug(f"Accel: x={x}, y={y}, z={z}")
            movement_detected = any(abs(v) > self.threshold for v in (x, y, z))
            reading = Reading(str(movement_detected), self.measurement)
            logger.info("MOVEMENT")
            logger.info("MOVEMENT %s", reading.value)
            return reading
        except Exception as e:
            logger.warning(f"Failed to read accelerometer data: {e}")
            reading = Reading("False", self.measurement)
            logger.info("MOVEMENT")
            logger.info("MOVEMENT %s", reading.value)
            return reading
