# File: tests/asset_subsystem/unit/conftest.py
# Project: final-project-kab-innovations
# Creation date: 05 May 2025
# Author: braydenfournier
# -----
# This software is intended for educational use by students and teachers in the
# the Computer Science department at John Abbott College.
# See the license disclaimer below and the project LICENSE file for more information.
# -----
# Copyright (C) 2025 braydenfournier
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

import sys
from unittest.mock import MagicMock
from asset_subsystem.devices.accelerometer_sensor import MockAccelerometerSensor
from asset_subsystem.devices.buzzer import BuzzerActuator, MockBuzzer
from asset_subsystem.devices.gps_sensor import MockGPSSensor
from common.devices.actuator import Actuator
from common.devices.device_controller import DeviceController
from common.devices.sensor import Sensor
import pytest


# Mock GPIO-related modules
class MockGPIO:
    IN = 1
    OUT = 0


sys.modules["RPi"] = MagicMock()
sys.modules["RPi.GPIO"] = MockGPIO()
sys.modules["grove"] = MagicMock()
sys.modules["grove.gpio"] = MagicMock()
sys.modules["gpiozero"] = MagicMock()
sys.modules["gpiozero.pins.mock"] = MagicMock()


# Now safe to import device modules
from asset_subsystem.devices.accelerometer_sensor import MockAccelerometerSensor
from asset_subsystem.devices.buzzer import BuzzerActuator, MockBuzzer
from asset_subsystem.devices.gps_sensor import MockGPSSensor
from common.devices.actuator import Actuator
from common.devices.device_controller import DeviceController
from common.devices.sensor import Sensor


@pytest.fixture
def mock_accelerometer() -> Sensor:
    return MockAccelerometerSensor()


@pytest.fixture
def mock_gps() -> Sensor:
    return MockGPSSensor()


@pytest.fixture
def mock_buzzer() -> MockBuzzer:
    return MockBuzzer()


@pytest.fixture
def buzzer_actuator(mock_buzzer) -> BuzzerActuator:
    return BuzzerActuator(device=mock_buzzer)


@pytest.fixture
def all_test_sensors(mock_accelerometer, mock_gps) -> list[Sensor]:
    return [mock_accelerometer, mock_gps]


@pytest.fixture
def all_test_actuators(buzzer_actuator) -> list[Actuator]:
    return [buzzer_actuator]


@pytest.fixture
def device_controller(all_test_actuators, all_test_sensors) -> DeviceController:
    return DeviceController(actuators=all_test_actuators, sensors=all_test_sensors)
