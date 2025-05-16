# File: src/security_subsystem/iot/azure_device_client.py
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

import json
import logging
from dotenv import dotenv_values
from azure.iot.device.aio import IoTHubDeviceClient
from azure.iot.device import Message

from common.devices.sensor import Reading
from common.iot import IOTDeviceClient
from azure.iot.device import MethodRequest, MethodResponse

logger = logging.getLogger(__name__)


class AzureDeviceClient(IOTDeviceClient):
    """IOT integrations with Azure Iot Hub."""

    def __init__(self) -> None:
        self.connection_string = dotenv_values(".env")["IOTHUB_DEVICE_CONNECTION_STRING"]
        self.client: IoTHubDeviceClient | None = None
        self.telemetry_interval = 5
        self.on_telemetry_interval_updated = None
        self.control_actuator_callback = None

    async def connect(self) -> None:
        self.client = IoTHubDeviceClient.create_from_connection_string(self.connection_string)
        await self.client.connect()
        await self.handle_methods()
        await self.sync_telemetry_interval()
        self.client.on_twin_desired_properties_patch_received = self.handle_desired_property_patch
        logger.info("Connected to Azure IoT Hub")

    async def handle_methods(self) -> None:
        async def method_handler(method_request: MethodRequest):
            if method_request.name == "is_online":
                logger.info("Received direct method: is_online")
                payload = None
                status = 200

            elif method_request.name == "control_actuator":
                try:
                    body = method_request.payload
                    action = body.get("action")
                    value = body.get("value")

                    if action in ["LED-Toggle", "BUZZER-Toggle"] and isinstance(value, (int, float)):
                        logger.info(f"Actuator Command Received - Action: {action}, Value: {value}")
                        if self.control_actuator_callback:
                            from common.devices.actuator import Action, Command

                            cmd_action = Action.LED_TOGGLE if action == "LED-Toggle" else Action.BUZZER_TOGGLE
                            command = Command(cmd_action, value)
                            result = self.control_actuator_callback(command)

                            if result:
                                payload = {"result": "executed"}
                                status = 200
                            else:
                                payload = {"result": "no state change"}
                                status = 201
                    else:
                        logger.warning(f"Invalid actuator command or missing value: action={action}, value={value}")
                        payload = {"error": "Invalid command format"}
                        status = 400

                except Exception as e:
                    logger.error(f"Exception in control_actuator method: {e}")
                    payload = {"error": "Exception occurred", "details": str(e)}
                    status = 500
            else:
                logger.warning(f"Unknown direct method: {method_request.name}")
                payload = {"details": "method name unknown"}
                status = 400

            method_response = MethodResponse.create_from_method_request(method_request, status, payload)
            await self.client.send_method_response(method_response)

        self.client.on_method_request_received = method_handler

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

    async def sync_telemetry_interval(self) -> None:
        twin = await self.client.get_twin()
        desired_props = twin.get("desired", {})
        await self.update_telemetry_interval(desired_props)

    async def handle_desired_property_patch(self, patch: dict) -> None:
        await self.update_telemetry_interval(patch)

    async def update_telemetry_interval(self, props: dict) -> None:
        if "telemetryInterval" in props:
            try:
                interval = int(props["telemetryInterval"])
                if interval > 0:
                    self.telemetry_interval = interval
                    logger.info(f"Telemetry interval updated to: {interval} seconds")

                    if self.on_telemetry_interval_updated:
                        await self.on_telemetry_interval_updated(interval)
                else:
                    logger.warning("telemetryInterval must be a positive integer.")
            except (ValueError, TypeError):
                logger.error("Invalid telemetryInterval format received.")
