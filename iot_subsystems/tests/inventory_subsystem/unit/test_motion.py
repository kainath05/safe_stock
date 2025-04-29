from common.devices.sensor import Measurement


def test_motion_sensor_initial_state(mock_motion_sensor):
    """Test that initially, there is no motion detected."""
    reading = mock_motion_sensor.read_sensor()
    assert reading.value == "False"
    assert reading.measurement == Measurement.MOTION


def test_motion_sensor_motion_detected(mock_motion_sensor):
    """Test that the motion sensor detects motion."""
    mock_motion_sensor.device.simulate_motion()
    reading = mock_motion_sensor.read_sensor()
    assert reading.value == "True"
    assert reading.measurement == Measurement.MOTION

def test_motion_sensor_motion_resets_after_read(mock_motion_sensor):
    """Test that motion detection resets after a read."""
    mock_motion_sensor.device.simulate_motion()
    reading = mock_motion_sensor.read_sensor()
    assert reading.value == "True"  

    reading_after_reset = mock_motion_sensor.read_sensor()
    assert reading_after_reset.value == "False" 