# File: src/asset_subsystem/iot/azure_device_client.py
# Project: final-project-kab-innovations
# Creation date: 6 May 2025
# Author: Micheal Haaf
# Modified By: Brayden Fournier


import json
import logging
from dotenv import dotenv_values
from azure.iot.device.aio import IoTHubDeviceClient
from azure.iot.device import Message

from common.devices.sensor import Reading
from common.iot import IOTDeviceClient

logger = logging.getLogger(__name__)


class AzureDeviceClient(IOTDeviceClient):
    """IOT integrations with Azure Iot Hub."""

    def __init__(self) -> None:
        self.connection_string = dotenv_values(".env")["IOTHUB_DEVICE_CONNECTION_STRING"]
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
        await self.client.send_message(msg)
        logger.info(reading)

    async def send_readings(self, readings: list[Reading]) -> None:
        for reading in readings:
            await self.send_reading(reading)
