# File: tests/climate_subsystem/unit/test_sound_detector.py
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

from climate_subsystem.devices.sound_detector import (
    MockGroveADC,
    SoundDetectorSensor,
)
from common.devices.sensor import Reading


def test_read_sensor_returns_string_value_and_correct_measurement():
    """read_sensor() should return a Reading whose value is *str*."""
    adc = MockGroveADC()
    sensor = SoundDetectorSensor(device=adc, channel=0)

    reading: Reading = sensor.read_sensor()

    assert isinstance(reading, Reading)

    assert isinstance(reading.value, str)

    assert reading.measurement == sensor.measurement

    numeric_value = int(reading.value)
    assert 0 <= numeric_value <= 1023
