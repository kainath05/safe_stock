# File: src/example_system/devices/toggle_actuator.py
# Project: final-project-upstream
# Creation date: 29 Apr 2025
# Author: michaelhaaf <michael.haaf@gmail.com>
# Modified By: Amaan
# Changes made: N/AImplemented a sound detector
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

import contextlib
import logging
import random
from time import sleep

# Attempt to import the real ADC, handle ImportError for systems without it
try:
    from grove.adc import ADC
except ImportError:
    print("Warning: 'grove.adc' not found. Using MockGroveADC.")
    # Define a placeholder if ADC cannot be imported,
    # MockGroveADC will be used primarily anyway.
    class ADC:
        def read(self, channel):
            raise NotImplementedError("Real ADC not available.")

# Make sure this import path matches your project structure
from common.devices.sensor import Measurement, Reading, Sensor # Adapt path as needed

logger = logging.getLogger(__name__)

# --- Mock Device ---
class MockGroveADC(ADC):
    """Mock implementation of the grove.adc.ADC for testing."""

    def __init__(self) -> None:
        """Initializes the mock ADC."""
        pass # No specific hardware init needed for mock

    def read(self, channel: int) -> int:
        """
        Returns a random reading simulating loudness.
        The range 0-1023 is typical for many ADCs. Adjust if needed based on expected sensor values.
        """
        # Simulate occasional loud noises and general ambient sound
        if random.random() < 0.1: # 10% chance of a 'loud' noise
            return random.randint(150, 700)
        else: # Otherwise, simulate lower ambient noise
            return random.randint(5, 100)

# --- Sensor Implementation ---
class SoundDetectorSensor(Sensor):
    """Implementation of Sensor for taking Loudness measurements."""

    # Specify the type hint using the base ADC class
    device: ADC
    measurement: Measurement
    channel: int

    def __init__(self, device: ADC, channel: int = 0) -> None:
        """
        SoundDetectorSensor constructor.

        Args:
            device (ADC): An instance compatible with grove.adc.ADC (real or mock).
            channel (int): The ADC channel the sensor is connected to (default: 0 for A0).
        """
        if not isinstance(device, (ADC, MockGroveADC)):
             raise TypeError("Device must be an instance of ADC or MockGroveADC")

        self.device = device
        self.channel = channel
        # Ensure LOUDNESS is defined in your Measurement Enum
        try:
            self.measurement = Measurement.LOUDNESS
        except AttributeError:
             # Provide a more informative error if LOUDNESS is missing
             raise AttributeError("Measurement.LOUDNESS is not defined in the Measurement Enum. Please add it in common/devices/sensor.py")


    def read_sensor(self) -> Reading:
        """
        Reads the loudness value from the connected ADC channel.

        Returns:
            Reading: A Reading object containing the loudness value (as a string)
                     and measurement type.
        """
        try:
            loudness_value = self.device.read(self.channel)
            # Basic validation: ADC values are typically non-negative
            if loudness_value < 0:
                 logger.warning(f"Received unexpected negative ADC value: {loudness_value}. Clamping to 0.")
                 loudness_value = 0

            # --- MODIFIED HERE ---
            # Convert the integer ADC value to string for the Reading dataclass
            reading = Reading(value=str(loudness_value), measurement=self.measurement)
            # --------------------

            logger.info(reading) # Log the Reading object
            return reading
        except Exception as e:
             logger.error(f"Error reading sound sensor on channel {self.channel}: {e}")
             # Return a default Reading with a string value
             # --- MODIFIED HERE ---
             return Reading(value="0", measurement=self.measurement) # Example default string

# --- Main Function for Standalone Testing ---
def main(use_mock: bool = True) -> None:
    """
    Routine for testing the sound detector sensor when this file is run as a script.

    Args:
        use_mock (bool): If True, uses MockGroveADC. If False, tries to use the real ADC.
                         Defaults to True for safety without hardware.

    Usage:
        # Using Mock Device (Default)
        $ PYTHONPATH=src:${PYTHONPATH} python path/to/sound_detector.py

        # Attempting to use Real Device (Requires hardware and grove.py installed)
        $ PYTHONPATH=src:${PYTHONPATH} python path/to/sound_detector.py --real
    """
    print(f"--- Running Sound Detector Test (Mock: {use_mock}) ---")

    adc_device: ADC
    if use_mock:
        print("Using Mock Grove ADC.")
        adc_device = MockGroveADC()
    else:
        try:
            print("Attempting to use Real Grove ADC on channel 0.")
            # Ensure the correct bus/setup is handled by ADC() if needed,
            # The basic grove.adc.ADC() might suffice for default setups.
            adc_device = ADC()
        except NameError:
             print("Real ADC class not available (ImportError). Aborting.")
             return
        except Exception as e:
            print(f"Error initializing real ADC: {e}. Aborting.")
            # This might catch errors like missing smbus or hardware issues
            return

    # Assuming the sensor is connected to A0, which corresponds to channel 0
    sound_sensor = SoundDetectorSensor(device=adc_device, channel=0)

    print("Detecting sound levels... Press Ctrl+C to stop.")
    while True:
        reading = sound_sensor.read_sensor()
        # Access the string value for comparisons/logic
        current_value_str = reading.value
        try:
            # Convert back to number if needed for logic, handle potential errors
            current_value_num = int(current_value_str)
            if current_value_num > 100: # Example threshold for "loud"
                 print(f"LOUD Detected! Value: {current_value_num}")
            else:
                 print(f"Ambient sound level: {current_value_num}")
        except ValueError:
             # Handle cases where the string value might not be a valid integer (e.g., the default "0")
             print(f"Received non-numeric reading: {current_value_str}")

        sleep(0.5) # Read every half second

if __name__ == "__main__":
    import argparse

    # Basic logging configuration for standalone testing
    # Adjust the path based on where your 'common' module actually is relative to project root
    # E.g., if common is in iot_subsystems/src/common:
    log_format = '%(asctime)s - %(name)s - %(levelname)s - %(message)s'
    logging.basicConfig(level=logging.INFO, format=log_format)


    parser = argparse.ArgumentParser(description="Run Sound Detector Sensor Test")
    parser.add_argument('--real', action='store_true', help="Attempt to use real hardware instead of mock device.")
    args = parser.parse_args()

    # Update the path based on your project structure BEFORE running main
    # Example: If common is in iot_subsystems/src/common
    # import sys
    # import os
    # project_root = os.path.abspath(os.path.join(os.path.dirname(__file__), '../../../../')) # Adjust as needed
    # src_path = os.path.join(project_root, 'iot_subsystems/src')
    # if src_path not in sys.path:
    #    sys.path.insert(0, src_path)

    with contextlib.suppress(KeyboardInterrupt):
        # Pass False to main if --real flag is used
        main(use_mock=not args.real)
    print("\n--- Test stopped ---")
