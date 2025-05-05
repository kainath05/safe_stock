import pytest

from common.devices.sensor import Measurement, Reading
from iot_subsystems.src.climate_subsystem.devices.sound_detector import SoundDetectorSensor


def test_sound_sensor_initialization(sound_detector_sensor: SoundDetectorSensor):
    """
    Tests if the SoundDetectorSensor initializes with the correct measurement type and channel.
    """
    assert sound_detector_sensor.measurement == Measurement.LOUDNESS
    # Assuming the fixture initializes with channel 0 
    assert sound_detector_sensor.channel == 0


def test_sound_sensor_read_sensor_returns_reading(
    sound_detector_sensor: SoundDetectorSensor,
):
    """
    Tests if read_sensor returns an object of type Reading.
    """
    reading = sound_detector_sensor.read_sensor()
    assert isinstance(reading, Reading)


def test_sound_sensor_reading_value_is_string(
    sound_detector_sensor: SoundDetectorSensor,
):
    """
    Tests if the value attribute of the returned Reading is a string,
    as required by the common Reading dataclass definition.
    """
    reading = sound_detector_sensor.read_sensor()
    assert isinstance(reading.value, str)
    try:
        int(reading.value)
    except ValueError:
        pytest.fail(f"Reading value '{reading.value}' is not a valid integer string")


def test_sound_sensor_reading_measurement_is_loudness(
    sound_detector_sensor: SoundDetectorSensor,
):
    """
    Tests if the measurement attribute of the returned Reading is Measurement.LOUDNESS.
    """
    reading = sound_detector_sensor.read_sensor()
    assert reading.measurement == Measurement.LOUDNESS
    assert reading.measurement == sound_detector_sensor.measurement
