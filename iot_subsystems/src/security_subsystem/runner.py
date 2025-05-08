# File: src/security_subsystem/runner.py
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

import sys
from unittest.mock import MagicMock, patch
from security_subsystem.devices.door import MagneticDoorSensor
from security_subsystem.iot.azure_device_client import AzureDeviceClient


class MockGPIO:
    IN = 1
    OUT = 0


sys.modules["RPi"] = MagicMock()
sys.modules["RPi.GPIO"] = MockGPIO()
with patch("grove.gpio.GPIO", new=MockGPIO):
    import asyncio
    import contextlib
    import logging

    from dotenv import dotenv_values
    from gpiozero.pins.mock import MockFactory, MockPWMPin
    from common.devices.device_controller import DeviceController
    from security_subsystem.devices.motion import (
        MockGroveMiniPIRMotionSensor,
        MotionSensor,
    )
    from gpiozero import PWMLED, Button

    from security_subsystem.interfaces.system_interface import (
        SystemKeyboardInterface,
        SystemReterminalInterface,
    )
    from security_subsystem.system import System
    from security_subsystem.devices.door import MockMagneticDoorSensor
    from security_subsystem.devices.led import LedActuator
    from common.devices.actuator import Action
    from security_subsystem.devices.buzzer import (
        MockBuzzer,
        ReterminalBuzzer,
        BuzzerActuator,
    )

logging.basicConfig(
    level=logging.DEBUG,
    format="%(asctime)s - %(levelname)s - %(message)s",
    handlers=[
        logging.StreamHandler(),
        logging.FileHandler("security_system.log"),
    ],
)
logger = logging.getLogger(__name__)

# https://www.gnu.org/licenses/gpl-3.0.html#howto
LICENSE_NOTICE = """
example_system: Copyright (C) 2025 michaelhaaf
This program comes with ABSOLUTELY NO WARRANTY.
This is free software, and you are welcome to redistribute it
under certain conditions; for details see LICENSE packaged with source code.
"""


def main() -> None:
    """Routine for running system from cli."""
    runtime_environment = dotenv_values(".env")["ENVIRONMENT"]
    if runtime_environment == "DEVELOPMENT":
        interface = SystemKeyboardInterface()
        motion = MotionSensor(device=MockGroveMiniPIRMotionSensor(pin=17))
        door = MockMagneticDoorSensor()
        led = PWMLED(pin=12, pin_factory=MockFactory(pin_class=MockPWMPin))
        buzzer = MockBuzzer()
    elif runtime_environment == "PRODUCTION":
        interface = SystemReterminalInterface()
        buzzer = ReterminalBuzzer()  # for buzzer do this sudo chmod 666 /sys/class/leds/usr_buzzer/brightness
        led = PWMLED(pin=12)
        # motion = MotionSensor(device=GroveMiniPIRMotionSensor(pin=17))
        motion = MotionSensor(device=MockGroveMiniPIRMotionSensor(pin=17))
        door = MagneticDoorSensor(device=Button(5))
    else:
        raise ValueError

    sensors = [motion, door]
    actuators = [
        LedActuator(device=led, action=Action.LED_TOGGLE),
        BuzzerActuator(device=buzzer),
    ]

    device_controller = DeviceController(sensors=sensors, actuators=actuators)
    system = System(
        device_controller=device_controller,
        interface=interface,
        iot_device_client=AzureDeviceClient(),
    )

    try:
        print(LICENSE_NOTICE)
        asyncio.run(system.loop())
    except StopAsyncIteration as e:
        logger.error(e)  # noqa: TRY400


if __name__ == "__main__":
    with contextlib.suppress(KeyboardInterrupt):
        main()
