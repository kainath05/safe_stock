# File: src/asset_subsystem/iot/azure_device_client.py
# Project: final-project-kab-innovations
# Creation date: 6 May 2025
# Author: Brayden Fournier
# Modified By: N/A
# Changes made: Initial implementation
# -----
# This software is intended for educational use by students and teachers in the
# the Computer Science department at John Abbott College.
# See the license disclaimer below and the project LICENSE file for more information.
# -----
# Copyright (C) 2025 Brayden Fournier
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

import json
import logging
from pathlib import Path

from azure.iot.device import Message
from azure.iot.device.aio import IoTHubDeviceClient
from dotenv import dotenv_values

from common.devices.sensor import Reading
from common.iot import IOTDeviceClient

logger = logging.getLogger(__name__)


class AzureDeviceClient(IOTDeviceClient):
    """Azure IoT Hub client for the asset subsystem."""

    def __init__(self) -> None:
        # print(dotenv_values(".env"))
        self.connection_string = dotenv_values(Path(__file__).parents[3] / ".env")["IOTHUB_DEVICE_CONNECTION_STRING"]

        self.client: IoTHubDeviceClient | None = None

    async def connect(self) -> None:
        self.client = IoTHubDeviceClient.create_from_connection_string(self.connection_string)
        await self.client.connect()
        logger.info("Connected to Azure IoT Hub")

    async def send_reading(self, reading: Reading) -> None:
        if self.client is None:
            await self.connect()
        msg = Message(json.dumps(reading.__dict__))
        msg.custom_properties["measurement"] = reading.measurement.name
        logger.info(f"{reading.measurement.name}: {reading.value}")
        await self.client.send_message(msg)

    async def send_readings(self, readings: list[Reading]) -> None:
        for reading in readings:
            await self.send_reading(reading)
