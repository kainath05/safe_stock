import sys
from unittest.mock import MagicMock, patch
import pytest

#create a mock GPIO module because it would import from the actual class and it does not work on mac
class MockGPIO:
    IN = 1
    OUT = 0

sys.modules['RPi'] = MagicMock()
sys.modules['RPi.GPIO'] = MockGPIO()
with patch('grove.gpio.GPIO', new=MockGPIO):
    from gpiozero.pins.mock import MockFactory, MockPWMPin
    from gpiozero import PWMLED
    from common.devices.actuator import Action, Actuator
    from inventory_subsystem.devices.led import LedActuator
    from common.devices.sensor import Sensor
    from inventory_subsystem.devices.motion import MotionSensor, MockGroveMiniPIRMotionSensor

@pytest.fixture
def mock_motion_sensor() -> MotionSensor:
    mock_device = MockGroveMiniPIRMotionSensor(pin=17)
    sensor = MotionSensor(device=mock_device)
    return sensor

@pytest.fixture
def mock_led() -> PWMLED:
    return PWMLED(pin=12, pin_factory=MockFactory(pin_class=MockPWMPin))

@pytest.fixture
def led_toggle_actuator(mock_led: PWMLED) -> LedActuator:
    return LedActuator(device=mock_led, action=Action.LED_TOGGLE, state=0)

@pytest.fixture
def all_test_sensors(mock_motion_sensor) -> list[Sensor]:
    return [mock_motion_sensor]


@pytest.fixture
def all_test_actuators(led_toggle_actuator) -> list[Actuator]:
    return [led_toggle_actuator]

# @pytest.fixture
# def device_controller(all_actuators: list[Actuator]) -> DeviceController:
#     """Fixture DeviceController instantiated with all available actuators and sensors."""
#     return DeviceController(actuators=all_actuators)