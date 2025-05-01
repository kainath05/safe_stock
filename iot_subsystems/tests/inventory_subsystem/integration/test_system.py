# File: tests/example_system/integration/test_system.py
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

import asyncio

from common.interfaces import Interface
from inventory_subsystem.interfaces.system_interface import SystemInterface
from inventory_subsystem.iot.azure_device_client import AzureDeviceClient
from inventory_subsystem.system import System
from inventory_subsystem.devices.buzzer import BuzzerActuator
from inventory_subsystem.devices.led import LedActuator
from common.devices.device_controller import DeviceController
import pytest
from asyncmock import AsyncMock
from logot import Logot, logged

from .conftest import MockInterface, MockIOTDeviceClient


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


@pytest.mark.asyncio
async def test_door_and_motion_sensor_logs(system: System, logot: Logot):
    system.telemetry_interval = 0.1

    async with asyncio.TaskGroup() as tg:
        system_task = tg.create_task(system.loop())
        await logot.await_for(
            logged.info("Door OPEN") | logged.info("Door CLOSED"), timeout=1.0
        )
        await logot.await_for(
            logged.info("No motion detected") | logged.info("Motion detected"),
            timeout=1.0,
        )

        system_task.cancel()


@pytest.mark.asyncio
async def test_loop_1_press_turns_led_on(
    mocker, system: System, led_toggle_actuator: LedActuator, logot: Logot
):
    mock_key_press = {"value": 1, "key": "1"}
    mocker.patch.object(
        MockInterface, "mock_event", AsyncMock(return_value=mock_key_press)
    )
    led_toggle_actuator.device.value = 0
    async with asyncio.TaskGroup() as tasks:
        test_task = tasks.create_task(system.loop())
        await logot.await_for(logged.info("Turning LED ON"), timeout=1.0)
        test_task.cancel()
    assert led_toggle_actuator.device.value == 1


@pytest.mark.asyncio
async def test_loop_1_release_turns_led_off(
    mocker, system: System, led_toggle_actuator: LedActuator, logot: Logot
):
    mock_key_release = {"value": 0, "key": "1"}
    mocker.patch.object(
        MockInterface, "mock_event", AsyncMock(return_value=mock_key_release)
    )
    led_toggle_actuator.device.value = 1
    async with asyncio.TaskGroup() as tasks:
        test_task = tasks.create_task(system.loop())
        await logot.await_for(logged.info("Turning LED OFF"), timeout=1.0)
        test_task.cancel()
    assert led_toggle_actuator.device.value == 0


@pytest.mark.asyncio
async def test_loop_2_press_turns_buzzer_on(
    mocker, system: System, buzzer_actuator: BuzzerActuator, logot: Logot
):
    mock_key_press = {"value": 1, "key": "2"}
    mocker.patch.object(
        MockInterface, "mock_event", AsyncMock(return_value=mock_key_press)
    )

    buzzer_actuator.device.off()

    async with asyncio.TaskGroup() as tasks:
        test_task = tasks.create_task(system.loop())
        await logot.await_for(
            logged.info("BUZZER_TOGGLE: TURNING DEVICE ON"), timeout=1.0
        )
        test_task.cancel()

    assert buzzer_actuator.device.value == 1


@pytest.mark.asyncio
async def test_loop_2_release_turns_buzzer_off(
    mocker, system: System, buzzer_actuator: BuzzerActuator, logot: Logot
):
    mock_key_release = {"value": 0, "key": "2"}
    mocker.patch.object(
        MockInterface, "mock_event", AsyncMock(return_value=mock_key_release)
    )
    buzzer_actuator.device.on()

    async with asyncio.TaskGroup() as tasks:
        test_task = tasks.create_task(system.loop())
        await logot.await_for(
            logged.info("BUZZER_TOGGLE: TURNING DEVICE OFF"), timeout=1.0
        )
        test_task.cancel()

    assert buzzer_actuator.device.value == 0


@pytest.mark.asyncio
async def test_loop_f2_press_gets_logged(mocker, system: System, logot: Logot):
    mock_key_press = {"value": 1, "key": "F2"}
    mocker.patch.object(
        MockInterface, "mock_event", AsyncMock(return_value=mock_key_press)
    )
    async with asyncio.TaskGroup() as tasks:
        test_task = tasks.create_task(system.loop())
        await logot.await_for(logged.debug("F2 pressed"))
        test_task.cancel()


@pytest.mark.asyncio
async def test_loop_f2_release_gets_logged(mocker, system: System, logot: Logot):
    mock_key_release = {"value": 0, "key": "F2"}
    mocker.patch.object(
        MockInterface, "mock_event", AsyncMock(return_value=mock_key_release)
    )
    async with asyncio.TaskGroup() as tasks:
        test_task = tasks.create_task(system.loop())
        await logot.await_for(logged.debug("F2 released"))
        test_task.cancel()
