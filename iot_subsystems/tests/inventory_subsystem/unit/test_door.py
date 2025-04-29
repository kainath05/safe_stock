from common.devices.sensor import Measurement
from gpiozero.pins.mock import MockPin

def test_door_sensor_initialization(mock_door_sensor):
    """Test that sensor initializes with correct properties"""
    assert isinstance(mock_door_sensor.device.pin, MockPin)
    assert mock_door_sensor.measurement == Measurement.DOOR
    assert mock_door_sensor.device.pull_up is True

def test_door_closed_state(mock_door_sensor, mock_button):
    """Test reading when door is closed (button pressed)"""
    mock_button.pin.drive_low()  
    reading = mock_door_sensor.read_sensor()
    assert reading.value == "True"  
    assert reading.measurement == Measurement.DOOR

def test_door_open_state(mock_door_sensor, mock_button):
    """Test reading when door is open (button not pressed)"""
    mock_button.pin.drive_high()  
    reading = mock_door_sensor.read_sensor()
    assert reading.value == "False"  
    assert reading.measurement == Measurement.DOOR

def test_door_sensor_logging(mock_door_sensor, mock_button, caplog):
    """Test that sensor logs state changes properly"""
    with caplog.at_level("INFO"):
        mock_button.pin.drive_low()
        mock_door_sensor.read_sensor()
        assert "CLOSED" in caplog.text
        
        caplog.clear()
        
        mock_button.pin.drive_high()
        mock_door_sensor.read_sensor()
        assert "OPEN" in caplog.text