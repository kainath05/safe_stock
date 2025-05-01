import pytest
from inventory_subsystem.devices.motion import (
    MotionSensor,
    MockGroveMiniPIRMotionSensor,
)
from common.devices.sensor import Measurement


@pytest.fixture
def mock_motion_sensor():
    device = MockGroveMiniPIRMotionSensor(pin=17)
    return MotionSensor(device=device)


def test_motion_sensor_initial_state(mock_motion_sensor):
    reading = mock_motion_sensor.read_sensor()
    assert reading.value in ["True", "False"]
    assert reading.measurement == Measurement.MOTION


def test_motion_sensor_motion_detected(mock_motion_sensor):
    mock_motion_sensor.device.simulate_motion()
    reading = mock_motion_sensor.read_sensor()
    assert reading.value == "True"
    assert reading.measurement == Measurement.MOTION


def test_motion_sensor_motion_resets_after_read(mock_motion_sensor):
    mock_motion_sensor.device.simulate_motion()
    reading = mock_motion_sensor.read_sensor()
    assert reading.value == "True"

    reading_after_reset = mock_motion_sensor.read_sensor()
    assert reading_after_reset.value == "False"
