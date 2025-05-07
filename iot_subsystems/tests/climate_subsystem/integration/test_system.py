# File: tests/climate_subsystem/integration/test_system.py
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



from __future__ import annotations

import asyncio

import pytest
from asyncmock import AsyncMock
from logot import Logot, logged

from common.devices.device_controller import DeviceController
from common.interfaces import Interface
from common.iot import IOTDeviceClient
from climate_subsystem.devices.fan import FanActuator
from climate_subsystem.system import System

# Mocks & fixtures defined in the local conftest.py
from .conftest import MockInterface, MockIOTDeviceClient


# ---------------------------------------------------------------------------
# Fixtures
# ---------------------------------------------------------------------------

@pytest.fixture
def mock_interface() -> Interface:
    return MockInterface()


@pytest.fixture
def mock_iot_device_client() -> IOTDeviceClient:
    return MockIOTDeviceClient()


@pytest.fixture
def system(
    device_controller: DeviceController,
    mock_interface: Interface,
    mock_iot_device_client: IOTDeviceClient,
) -> System:
    """Return a fully wired System instance."""
    return System(device_controller, mock_interface, mock_iot_device_client)


# ---------------------------------------------------------------------------
# Tests
# ---------------------------------------------------------------------------

@pytest.mark.asyncio
async def test_loop_all_sensor_readings_logged_with_correct_units(
    system: System, logot: Logot
):
    """
    The system should log both humidity (RH) and temperature (°C) readings
    within two telemetry intervals.
    """
    system.telemetry_interval = 0.1
    async with asyncio.TaskGroup() as tasks:
        running = tasks.create_task(system.loop())

        await logot.await_for(logged.info("%s%f%sRH%s"), timeout=0.2)
        await logot.await_for(logged.info("%s%f%s°C%s"), timeout=0.2)

        running.cancel()


@pytest.mark.asyncio
async def test_loop_f1_press_turns_fan_on(
    mocker, system: System, fan_actuator: FanActuator, logot: Logot
):
    mock_key_press = {"value": 1, "key": "F1"}  # Interface event payload

    mocker.patch.object(
        MockInterface, "mock_event", AsyncMock(return_value=mock_key_press)
    )

    fan_actuator.device.value = 0  # Ensure fan is initially off
    async with asyncio.TaskGroup() as tasks:
        running = tasks.create_task(system.loop())
        await logot.await_for(logged.info("%sFAN_TOGGLE%sON%s"))
        running.cancel()

    assert fan_actuator.device.value == 1


@pytest.mark.asyncio
async def test_loop_f1_release_turns_fan_off(
    mocker, system: System, fan_actuator: FanActuator, logot: Logot
):
    mock_key_release = {"value": 0, "key": "F1"}

    mocker.patch.object(
        MockInterface, "mock_event", AsyncMock(return_value=mock_key_release)
    )

    fan_actuator.device.value = 1  # Fan starts ON
    async with asyncio.TaskGroup() as tasks:
        running = tasks.create_task(system.loop())
        await logot.await_for(logged.info("%sFAN_TOGGLE%sOFF%s"))
        running.cancel()

    assert fan_actuator.device.value == 0


@pytest.mark.asyncio
async def test_loop_f2_press_gets_logged(mocker, system: System, logot: Logot):
    mock_key_press = {"value": 1, "key": "F2"}

    mocker.patch.object(
        MockInterface, "mock_event", AsyncMock(return_value=mock_key_press)
    )

    async with asyncio.TaskGroup() as tasks:
        running = tasks.create_task(system.loop())
        await logot.await_for(logged.debug("F2 pressed"))
        running.cancel()


@pytest.mark.asyncio
async def test_loop_f2_release_gets_logged(mocker, system: System, logot: Logot):
    mock_key_release = {"value": 0, "key": "F2"}

    mocker.patch.object(
        MockInterface, "mock_event", AsyncMock(return_value=mock_key_release)
    )

    async with asyncio.TaskGroup() as tasks:
        running = tasks.create_task(system.loop())
        await logot.await_for(logged.debug("F2 released"))
        running.cancel()
