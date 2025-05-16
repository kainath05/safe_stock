# File: src/asset_subsystem/devices/accelerometer.py
# Project: final-project-kab-innovations
# Creation date: 05 May 2025
# Author: braydenfournier
# -----
# Accelerometer sensor for detecting motion from built-in LIS3DHTR on reTerminal.

import logging
import time
import random
from smbus2 import SMBus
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


class LIS3DHTRAccelerometer(Sensor):
    I2C_ADDR = 0x19
    CTRL_REG1 = 0x20
    OUT_X_L = 0x28 | 0x80

    def __init__(self, i2c_bus=1, movement_threshold=0.02):
        self.measurement = Measurement.MOVEMENT
        self.movement_threshold = movement_threshold
        self.last_values = (0.0, 0.0, 0.0)

        try:
            self.bus = SMBus(i2c_bus)
            self.bus.write_byte_data(self.I2C_ADDR, self.CTRL_REG1, 0x27)
            time.sleep(0.1)
            data = self.bus.read_i2c_block_data(self.I2C_ADDR, self.OUT_X_L, 6)
            x = self._convert_data(data[0], data[1])
            y = self._convert_data(data[2], data[3])
            z = self._convert_data(data[4], data[5])
            self.last_values = (x, y, z)
            logger.debug(f"x: {x:.4f}, y: {y:.4f}, z: {z:.4f}")
            logger.info("LIS3DHTR accelerometer initialized")
        except Exception as e:
            logger.error(f"LIS3DHTR init failed: {e}")
            self.bus = None

    def read_sensor(self) -> Reading:
        if self.bus is None:
            logger.warning("Accelerometer not available")
            return Reading(value=False, measurement=self.measurement)

        try:
            data = self.bus.read_i2c_block_data(self.I2C_ADDR, self.OUT_X_L, 6)
            x = self._convert_data(data[0], data[1])
            y = self._convert_data(data[2], data[3])
            z = self._convert_data(data[4], data[5])

            dx = abs(x - self.last_values[0])
            dy = abs(y - self.last_values[1])
            dz = abs(z - self.last_values[2])

            movement = dx > self.movement_threshold or dy > self.movement_threshold or dz > self.movement_threshold

            self.last_values = (x, y, z)

            reading = Reading(value=movement, measurement=self.measurement)
            logger.info(f"Movement detected: {movement}")
            return reading

        except Exception as e:
            logger.warning(f"LIS3DHTR read error: {e}")
            return Reading(value=False, measurement=self.measurement)

    def _convert_data(self, lsb, msb):
        raw = (msb << 8) | lsb
        if raw > 32767:
            raw -= 65536
        return raw / 16384.0
