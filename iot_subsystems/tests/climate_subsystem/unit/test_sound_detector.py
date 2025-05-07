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

    # 1) ensure we always get a Reading instance
    assert isinstance(reading, Reading)

    # 2) value is *string* (see sensor implementation)
    assert isinstance(reading.value, str)

    # 3) measurement matches the sensor's own Measurement enum entry
    assert reading.measurement == sensor.measurement

    # 4) sanity-check that the numeric content is within ADC range
    numeric_value = int(reading.value)
    assert 0 <= numeric_value <= 1023
