from common.devices.sensor import Measurement


def test_motion_sensor_initial_state(mock_motion_sensor):
    reading = mock_motion_sensor.read_sensor()
    assert reading.value in ["True", "False"]
    assert reading.measurement == Measurement.MOTION


def test_motion_sensor_motion_detected(mock_motion_sensor):
    mock_motion_sensor.device.simulate_motion()
    reading = mock_motion_sensor.read_sensor()
    assert reading.value == "True"
    assert reading.measurement == Measurement.MOTION
