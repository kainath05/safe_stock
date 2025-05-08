# File: tests/security_subsystem/integration/test_system.py
# Project: final-project-upstream
# Creation date: 29 Apr 2025
# Author: michaelhaaf <michael.haaf@gmail.com>
# Modified By: Kainath Ahmed
# Changes made: Kainath Ahmed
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

# File: tests/asset_subsystem/integration/test_system.py

import asyncio
import pytest
from asyncmock import AsyncMock
from logot import Logot, logged
from common.devices.device_controller import DeviceController
from common.interfaces import Interface

from asset_subsystem.system import System
from asset_subsystem.devices.buzzer import BuzzerActuator
from asset_subsystem.devices.gps_sensor import GPSSensor
from asset_subsystem.devices.AccelerometerSensor import AccelerometerSensor
from asset_subsystem.interfaces.system_interface import SystemInterface
from asset_subsystem.iot.azure_device_client import AzureDeviceClient

from .conftest import MockInterface, MockIOTDeviceClient


# ──────────────────────────────── fixtures ──────────────────────────────── #

@pytest.fixture
def mock_interface() -> SystemInterface:
    return MockInterface()


@pytest.fixture
def mock_iot_device_client() -> AzureDeviceClient:
    return MockIOTDeviceClient()


@pytest.fixture
def system(
    device_controller: DeviceController,
    mock_interface: Interface,
    mock_iot_device_client: AzureDeviceClient,
) -> System:
    return System(device_controller, mock_interface, mock_iot_device_client)


# ───────────────────────── sensor-logging checks ───────────────────────── #

@pytest.mark.asyncio
async def test_gps_reading_logged(system: System, logot: Logot):
    """GPS sensor should emit a log message that contains the string “GPS”."""
    system.telemetry_interval = 0.1
    async with asyncio.TaskGroup() as tg:
        task = tg.create_task(system.loop())
        await logot.await_for(logged.info("GPS"), timeout=1.0)
        task.cancel()


@pytest.mark.asyncio
async def test_movement_reading_logged(system: System, logot: Logot):
    """Accelerometer sensor should emit a log message that contains “MOVEMENT”."""
    system.telemetry_interval = 0.1
    async with asyncio.TaskGroup() as tg:
        task = tg.create_task(system.loop())
        await logot.await_for(logged.info("MOVEMENT"), timeout=1.0)
        task.cancel()


# ──────────────────────────── buzzer controls ──────────────────────────── #

@pytest.mark.asyncio
async def test_f1_press_turns_buzzer_on(
    mocker,
    system: System,
    buzzer_actuator: BuzzerActuator,
    logot: Logot,
):
    mocker.patch.object(
        MockInterface,
        "mock_event",
        AsyncMock(return_value={"value": 1, "key": "F1"}),
    )
    buzzer_actuator.device.off()  # ensure starting state

    async with asyncio.TaskGroup() as tg:
        task = tg.create_task(system.loop())
        await logot.await_for(
            logged.info("BUZZER_TOGGLE: TURNING DEVICE ON"), timeout=1.0
        )
        task.cancel()

    assert buzzer_actuator.device.value == 1


@pytest.mark.asyncio
async def test_s_release_turns_buzzer_off(
    mocker,
    system: System,
    buzzer_actuator: BuzzerActuator,
    logot: Logot,
):
    mocker.patch.object(
        MockInterface,
        "mock_event",
        AsyncMock(return_value={"value": 0, "key": "F1"}),
    )
    buzzer_actuator.device.on()  # ensure starting state

    async with asyncio.TaskGroup() as tg:
        task = tg.create_task(system.loop())
        await logot.await_for(
            logged.info("BUZZER_TOGGLE: TURNING DEVICE OFF"), timeout=1.0
        )
        task.cancel()

    assert buzzer_actuator.device.value == 0
