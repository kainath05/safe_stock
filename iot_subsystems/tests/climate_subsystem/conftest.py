# File: tests/climate_subsystem/conftest.py
# Project: final-project-upstream
# Creation date: 29 Apr 2025
# Author: michaelhaaf <michael.haaf@gmail.com>
# Modified By: N/A
# Changes made: N/A
# -----
# This software is intended for educational use by students and teachers in the
# the Computer Science department at John Abbott College.
# See the license disclaimer below and the project LICENSE file for more information.
# -----
# Copyright (C) 2025 michaelhaaf
#
# This program is free software: you can redistribute it and/or modify
# it under the terms of the GNU General Public License as published by
# the Free Software Foundation, either version 3 of the License, or
# (at your option) any later version.
#
# This program is distributed in the hope that it will be useful,
# but WITHOUT ANY WARRANTY; without even the implied warranty of
# MERCHANTABILITY or FITNESS FOR A PARTICULAR PURPOSE. See the
# GNU General Public License for more details.
#
# You should have received a copy of the GNU General Public License
# along with this program. If not, see <https://www.gnu.org/licenses/>.

#import pytest
from gpiozero import OutputDevice
from gpiozero.pins.mock import MockFactory
from common.devices.actuator import Actuator
from common.devices.device_controller import DeviceController
# File: iot_subsystems/tests/climate_subsystem/conftest.py
# ... (keep existing comments and license) ...

import pytest

# --- Common device classes ---
from common.devices.sensor import Measurement, Sensor # Assuming Sensor base class is used

# --- Imports from your climate_subsystem.devices ---
# Import the MOCK and the SENSOR classes for AHT20
from climate_subsystem.devices.aht20 import (
    MockGroveTemperatureHumidityAHT20, # Your mock from aht20.py
    TemperatureSensor,
    HumiditySensor
)
# Import for Sound Detector
from climate_subsystem.devices.sound_detector import (
    MockGroveADC,
    SoundDetectorSensor
)
# Import for Fan (if you have fixtures for it here)
# from iot_subsystems.src.climate_subsystem.devices.fan import FanActuator, MockOutputDevice

# --- Fixture for the AHT20 Mock Device ---
@pytest.fixture
def mock_aht20_device() -> MockGroveTemperatureHumidityAHT20:
    """Provides a mock AHT20 device instance."""
    return MockGroveTemperatureHumidityAHT20()

# --- Fixtures for AHT20 Sensors using the Mock Device ---
@pytest.fixture
def temperature_sensor(mock_aht20_device: MockGroveTemperatureHumidityAHT20) -> TemperatureSensor:
    """Provides a TemperatureSensor instance using the mock AHT20 device."""
    return TemperatureSensor(device=mock_aht20_device)

@pytest.fixture
def humidity_sensor(mock_aht20_device: MockGroveTemperatureHumidityAHT20) -> HumiditySensor:
    """Provides a HumiditySensor instance using the mock AHT20 device."""
    return HumiditySensor(device=mock_aht20_device)

# --- Fixtures for Sound Detector (as previously defined) ---
@pytest.fixture
def mock_adc() -> MockGroveADC:
    """Provides a mock ADC device instance (MockGroveADC)."""
    return MockGroveADC()

@pytest.fixture
def sound_detector_sensor(mock_adc: MockGroveADC) -> SoundDetectorSensor:
    """Provides a SoundDetectorSensor instance using the mock ADC on channel 0."""
    return SoundDetectorSensor(device=mock_adc, channel=0)

# --- Optional: Fixture for FanActuator (example) ---
# @pytest.fixture
# def mock_output_pin() -> MockOutputDevice: # Assuming MockOutputDevice exists
#     return MockOutputDevice()

# @pytest.fixture
# def fan_actuator(mock_output_pin: MockOutputDevice) -> FanActuator:
#     return FanActuator(device=mock_output_pin)


# --- Optional: all_sensors fixture (if you use it) ---
@pytest.fixture
def all_sensors(
    temperature_sensor: TemperatureSensor,
    humidity_sensor: HumiditySensor,
    sound_detector_sensor: SoundDetectorSensor,
) -> list[Sensor]: # Ensure Sensor is the correct base class
    """A list of all available sensor fixtures for the climate subsystem."""
    return [temperature_sensor, humidity_sensor, sound_detector_sensor]

# --- REMOVE this problematic import if it's still here ---
# from grove.grove_temperature_humidity_aht20 import GroveTemperatureHumidityAHT20 # DELETE THIS
