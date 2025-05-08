# File: src/climate_subsystem/interfaces/system_interface.py
# Project: final-project-upstream
# Creation date: 29 Apr 2025
# Author: michaelhaaf <michael.haaf@gmail.com>
# Modified By: Amaan Afzal
# Changes made: Amaan Azal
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

import logging

from common.devices.actuator import Action, Command
from common.interfaces import Interface
from common.interfaces.keyboard import KeyboardInterface
from common.interfaces.reterminal import ReterminalInterface

logger = logging.getLogger(__name__)


class SystemInterface(Interface):
    """Common logic for all example_system interfaces."""

    def key_press(self, key: str) -> None:
        """Processes a key press event and dispatches the appropriate command or log."""
        if key.upper() == "F1":
            # For F1, send a FAN_TOGGLE command to turn the fan ON.
            command = Command(Action.FAN_TOGGLE, 1)
            if "control_actuator" in self.callbacks:
                self.callbacks["control_actuator"](command)
            else:
                logger.error("No callback registered for control_actuator")
        elif key.upper() == "F2":
            # For F2, log a debug message so the sensor event is logged.
            logger.debug("F2 pressed")
        elif key.upper() == "O":
            logger.info("'O' pressed, script will exit when released")
        else:
            logger.debug(f"{key} pressed")

    def key_release(self, key: str) -> None:
        """Processes a key release event and dispatches the appropriate command or log."""
        if key.upper() == "F1":
            # For F1, send a FAN_TOGGLE command to turn the fan OFF.
            command = Command(Action.FAN_TOGGLE, 0)
            if "control_actuator" in self.callbacks:
                self.callbacks["control_actuator"](command)
            else:
                logger.error("No callback registered for control_actuator")
        elif key.upper() == "F2":
            # For F2, log a debug message so the sensor event is logged.
            logger.debug("F2 released")
        elif key.upper() == "O":
            logger.info("'O' released, script exiting.")
            if "end_event_loop" in self.callbacks:
                self.callbacks["end_event_loop"]()
            else:
                logger.error("No callback registered for end_event_loop")
        else:
            logger.debug(f"{key} released")


class SystemReterminalInterface(SystemInterface, ReterminalInterface):
    """Reterminal button-listener interface for the example_system reterminal."""


class SystemKeyboardInterface(SystemInterface, KeyboardInterface):
    """Keyboard button-listener interface for the example_system in development."""
