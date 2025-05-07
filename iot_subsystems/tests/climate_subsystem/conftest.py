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

# SPDX-License-Identifier: GPL-3.0-or-later
"""
Shared fixtures and lightweight mocks for the climate_subsystem test-suite.
"""

from __future__ import annotations

import asyncio
from typing import Any

import pytest
from gpiozero import OutputDevice
from gpiozero.pins.mock import MockFactory

from common.devices.device_controller import DeviceController
from common.devices.sensor import Measurement, Sensor
from common.interfaces import Interface
from common.iot import IOTDeviceClient

# ---------------------------------------------------------------------------
# Sensor & actuator imports
# ---------------------------------------------------------------------------
from climate_subsystem.devices.aht20 import (  # type: ignore
    MockGroveTemperatureHumidityAHT20,
    TemperatureSensor,
    HumiditySensor,
)
from climate_subsystem.devices.sound_detector import (
    MockGroveADC,
    SoundDetectorSensor,
)
from climate_subsystem.devices.fan import FanActuator

# ---------------------------------------------------------------------------
# Light-weight interface mock
# ---------------------------------------------------------------------------


class MockInterface(Interface):
    """
    Minimal asynchronous interface that can be patched to provide events.

    The production Interface is callback-driven; we mimic just enough to keep
    System.loop() running in tests.
    """

    def __init__(self) -> None:
        self._callbacks: dict[str, Any] = {}

    # ----- Interface API -----
    def register_callback(self, name: str, func):  # noqa: D401, ANN001
        self._callbacks[name] = func

    async def event_loop(self):  # noqa: D401
        """
        Forever loop that waits for self.mock_event() and forwards the result to
        the registered 'control_actuator' callback.  In tests self.mock_event()
        is monkey-patched to deterministic AsyncMock objects.
        """
        while True:
            event = await self.mock_event()  # type: ignore[attr-defined]
            if "control_actuator" in self._callbacks:
                self._callbacks["control_actuator"](event)

    # ----- to be monkey-patched inside tests -----
    async def mock_event(self):  # pragma: no cover
        """Will get replaced with AsyncMock in individual tests."""
        await asyncio.sleep(0.1)
        return {}


class MockIOTDeviceClient(IOTDeviceClient):
    """Dummy IoT client that simply ignores telemetry."""

    async def send_readings(self, readings):  # noqa: D401, ANN001
        return


# ---------------------------------------------------------------------------
# Actuator fixture
# ---------------------------------------------------------------------------


@pytest.fixture
def fan_actuator() -> FanActuator:
    """FanActuator that uses gpiozero’s MockFactory."""
    return FanActuator(OutputDevice(pin=16, pin_factory=MockFactory()))


# ---------------------------------------------------------------------------
# AHT20 sensor fixtures
# ---------------------------------------------------------------------------


@pytest.fixture
def mock_aht20_device() -> MockGroveTemperatureHumidityAHT20:
    return MockGroveTemperatureHumidityAHT20()


@pytest.fixture
def temperature_sensor(
    mock_aht20_device: MockGroveTemperatureHumidityAHT20,
) -> TemperatureSensor:
    return TemperatureSensor(device=mock_aht20_device)


@pytest.fixture
def humidity_sensor(
    mock_aht20_device: MockGroveTemperatureHumidityAHT20,
) -> HumiditySensor:
    return HumiditySensor(device=mock_aht20_device)


# ---------------------------------------------------------------------------
# Sound detector fixtures
# ---------------------------------------------------------------------------


@pytest.fixture
def mock_adc() -> MockGroveADC:
    return MockGroveADC()


@pytest.fixture
def sound_detector_sensor(mock_adc: MockGroveADC) -> SoundDetectorSensor:
    return SoundDetectorSensor(device=mock_adc, channel=0)


# ---------------------------------------------------------------------------
# Aggregate fixtures
# ---------------------------------------------------------------------------


@pytest.fixture
def all_sensors(
    temperature_sensor: TemperatureSensor,
    humidity_sensor: HumiditySensor,
    sound_detector_sensor: SoundDetectorSensor,
) -> list[Sensor]:
    """Return the full list of sensors used by the device controller."""
    return [temperature_sensor, humidity_sensor, sound_detector_sensor]


@pytest.fixture
def device_controller(
    all_sensors: list[Sensor], fan_actuator: FanActuator
) -> DeviceController:
    """DeviceController containing every sensor and the single fan actuator."""
    return DeviceController(sensors=all_sensors, actuators=[fan_actuator])
