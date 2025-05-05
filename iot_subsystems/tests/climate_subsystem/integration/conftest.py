# File: tests/example_system/integration/conftest.py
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

import pytest
from common.devices.sensor import Measurement, Sensor
from iot_subsystems.src.climate_subsystem.devices.sound_detector import MockGroveADC, SoundDetectorSensor
from iot_subsystems.src.climate_subsystem.devices.aht20 import TemperatureSensor, HumiditySensor # Example



# Fixture for the Mock ADC specific to the Sound Detector
@pytest.fixture
def mock_adc() -> MockGroveADC:
    """Provides a mock ADC device instance (MockGroveADC)."""
    return MockGroveADC()

# Fixture for the Sound Detector Sensor using the Mock ADC
@pytest.fixture
def sound_detector_sensor(mock_adc: MockGroveADC) -> SoundDetectorSensor:
    """Provides a SoundDetectorSensor instance using the mock ADC on channel 0."""
    # Assuming channel 0 is standard for our tests
    return SoundDetectorSensor(device=mock_adc, channel=0)


@pytest.fixture
def all_sensors(

    sound_detector_sensor: SoundDetectorSensor, 
) -> list[Sensor]:
    """A list of all available sensor fixtures for the climate subsystem."""
    # Add sound_detector_sensor to the list returned by your existing fixture
    return [
        # temperature_sensor,
        # humidity_sensor,
        sound_detector_sensor
        ]