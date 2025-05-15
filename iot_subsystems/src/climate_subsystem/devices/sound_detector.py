# File: src/climate_subsystem/devices/toggle_actuator.py
# Project: final-project-upstream
# Creation date: 29 Apr 2025
# Author: michaelhaaf <michael.haaf@gmail.com>
# Modified By: Amaan afzal
# Changes made: Implemented a sound detector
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

"""
Sound-Detector sensor driver for Grove Loudness Sensor.

• Works with either the real `grove.adc.ADC` object or the built-in
  `MockGroveADC` when hardware is absent.
• `read_sensor()` always returns a `Reading` whose `value` is *str*
  (0-1023) and whose `measurement` is `Measurement.LOUDNESS`.
"""

from __future__ import annotations

import contextlib
import logging
import random
from time import sleep
from typing import Optional

# --------------------------------------------------------------------------- #
# Attempt to import the real Grove ADC.  Fall back to a shim if unavailable.  #
# --------------------------------------------------------------------------- #
try:
    from grove.adc import ADC  # type: ignore
except ImportError:  # pragma: no cover
    print("Warning: 'grove.adc' not found.  Using dummy ADC base-class.")

    class ADC:  # noqa: D101  (simple shim, no extensive docs needed)
        def read(self, channel: int) -> int:  # noqa: D401
            raise NotImplementedError("Real ADC not available on this system.")


# --------------------------------------------------------------------------- #
# Internal / project imports                                                  #
# --------------------------------------------------------------------------- #
from common.devices.sensor import Measurement, Reading, Sensor  # keep path as-is

logger = logging.getLogger(__name__)


# --------------------------------------------------------------------------- #
# Mock implementation for development & tests                                 #
# --------------------------------------------------------------------------- #
class MockGroveADC(ADC):
    """
    Stand-in for grove.adc.ADC.

    It returns pseudo-random values in the same range (0-1023) to allow
    unit-testing without hardware.
    """

    def read(self, channel: int) -> int:  # noqa: D401
        # 10 % chance of registering a louder sound
        if random.random() < 0.10:
            return random.randint(150, 700)
        return random.randint(5, 100)


# --------------------------------------------------------------------------- #
# Concrete sensor class                                                       #
# --------------------------------------------------------------------------- #
class SoundDetectorSensor(Sensor):
    """
    Concrete implementation of the generic `Sensor` interface.

    Parameters
    ----------
    device :
        Instance of `grove.adc.ADC` or `MockGroveADC`.  If *None* a new
        `ADC()` object is instantiated (succeeds only when the hardware
        driver is available).
    channel :
        Analog channel number (A0 → 0, A1 → 1, …).
    """

    device: ADC
    measurement: Measurement
    channel: int

    def __init__(self, device: Optional[ADC] = None, channel: int = 0) -> None:
        # Provide a sensible default that attempts to use real hardware.
        self.device = device or ADC()

        if not isinstance(self.device, (ADC, MockGroveADC)):
            raise TypeError("device must be an instance of grove.adc.ADC or MockGroveADC")

        self.channel = channel
        self.measurement = Measurement.LOUDNESS

    # --------------------------------------------------------------------- #
    # Public API                                                            #
    # --------------------------------------------------------------------- #
    def read_sensor(self) -> Reading:
        """
        Read the current loudness value from the ADC.

        Returns
        -------
        Reading
            `Reading(value=<str>, measurement=Measurement.LOUDNESS)`
            where *value* ∈ ``"0" … "1023"``.
        """
        try:
            raw_value = self.device.read(self.channel)

            # Guard against absurd negative values
            if raw_value < 0:
                logger.warning("ADC returned negative value %s, clamping to 0", raw_value)
                raw_value = 0

            # Convert to string as per project convention.
            reading = Reading(value=str(raw_value), measurement=self.measurement)
            logger.debug("Sound-detector reading: %s", reading)
            return reading

        except Exception as exc:  # pragma: no cover
            logger.error("Failed to read sound sensor on channel %s: %s", self.channel, exc)
            return Reading(value="0", measurement=self.measurement)


# --------------------------------------------------------------------------- #
# Stand-alone manual test:                                                    #
#   $ PYTHONPATH=src python sound_detector.py --real                          #
# --------------------------------------------------------------------------- #
def _main(use_mock: bool = True) -> None:  # pragma: no cover
    print(f"--- Sound Detector Demo (mock={use_mock}) ---")

    adc_dev: ADC = MockGroveADC() if use_mock else ADC()
    sensor = SoundDetectorSensor(device=adc_dev, channel=0)

    print("Press Ctrl-C to stop.")
    while True:
        print(sensor.read_sensor())
        sleep(0.5)


if __name__ == "__main__":  # pragma: no cover
    import argparse

    logging.basicConfig(level=logging.INFO, format="%(levelname)s: %(message)s")
    parser = argparse.ArgumentParser()
    parser.add_argument("--real", action="store_true", help="Use real ADC hardware")
    with contextlib.suppress(KeyboardInterrupt):
        _main(use_mock=not parser.parse_args().real)
