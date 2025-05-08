import asyncio
import logging

from common.devices.actuator import Command
from common.devices.device_controller import DeviceController
from common.interfaces import Interface
from common.iot import IOTDeviceClient

logger = logging.getLogger(__name__)


class System:
    """Defines the connected IoT system for the asset subsystem."""

    def __init__(
        self,
        device_controller: DeviceController,
        interface: Interface,
        iot_device_client: IOTDeviceClient,
    ) -> None:
        self.device_controller = device_controller
        self.interface = interface
        self.iot_device_client = iot_device_client
        self.is_collecting_readings = True
        self.telemetry_interval = 5
        self.loop_stop = asyncio.Event()

    def process_command(self, command: Command) -> bool:
        return self.device_controller.control_actuator(command)

    def end_loop(self) -> None:
        self.loop_stop.set()

    async def keep_loop_alive_until_cancelled(self) -> None:
        await self.loop_stop.wait()
        raise asyncio.CancelledError

    async def collect_readings(self) -> None:
        while self.is_collecting_readings:
            readings = self.device_controller.read_sensors()
            await self.iot_device_client.send_readings(readings)
            await asyncio.sleep(self.telemetry_interval)

    async def loop(self) -> None:
        self.interface.register_callback("control_actuator", self.process_command)
        self.interface.register_callback("end_event_loop", self.end_loop)
        try:
            async with asyncio.TaskGroup() as tg:
                tg.create_task(self.collect_readings())
                tg.create_task(self.interface.event_loop())
                await self.keep_loop_alive_until_cancelled()
        except asyncio.CancelledError:
            logger.info("Asset subsystem exiting.")
