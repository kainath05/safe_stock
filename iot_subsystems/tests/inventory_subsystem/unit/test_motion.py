def test_motion_sensor_initial_state(mock_motion_sensor):
    """Test that initially, there is no motion detected."""
    reading = mock_motion_sensor.read_sensor()
    assert reading.value == "False"

def test_motion_sensor_motion_detected(mock_motion_sensor):
    """Test that the motion sensor detects motion."""
    mock_motion_sensor.device.simulate_motion()
    reading = mock_motion_sensor.read_sensor()
    assert reading.value == "True"

def test_motion_sensor_motion_resets_after_read(mock_motion_sensor):
    """Test that motion detection resets after a read."""
    mock_motion_sensor.device.simulate_motion()
    reading = mock_motion_sensor.read_sensor()
    assert reading.value == "True"  # Motion detected

    reading_after_reset = mock_motion_sensor.read_sensor()
    assert reading_after_reset.value == "False"  # Motion cleared after first read

def test_motion_sensor_multiple_detections(mock_motion_sensor):
    """Test repeated motion events are detected correctly."""
    # First motion event
    mock_motion_sensor.device.simulate_motion()
    reading = mock_motion_sensor.read_sensor()
    assert reading.value == "True"

    # Second motion event
    mock_motion_sensor.device.simulate_motion()
    reading = mock_motion_sensor.read_sensor()
    assert reading.value == "True"

    # Should reset again
    reading_after_reset = mock_motion_sensor.read_sensor()
    assert reading_after_reset.value == "False"
