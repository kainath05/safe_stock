from unittest.mock import patch
import pytest
from gpiozero.pins.mock import MockFactory, MockPWMPin
from gpiozero import PWMLED

from common.devices.actuator import Action, Actuator
from inventory_subsystem.devices.led import LedActuator
# from inventory_subsystem.devices.motion import MotionSensor
from common.devices.sensor import Sensor


class MockGroveMiniPIRMotionSensor:
    def __init__(self, pin):
        self.pin = pin
        self.on_detect = None

    def simulate_motion(self):
        """Simulate motion being detected."""
        if self.on_detect:
            self.on_detect()

    def reset_motion(self):
        """Clear the simulated motion state."""
        pass

@pytest.fixture(autouse=True)
def mock_rpi_gpio():
    try:
        with patch("grove.gpio.gpio_rpi.RPi.GPIO", autospec=True):
            yield
    except ImportError:
        # Handle ImportError gracefully
        pass


@pytest.fixture
def mock_motion_sensor():
    with patch("inventory_subsystem.devices.motion.GroveMiniPIRMotionSensor", MockGroveMiniPIRMotionSensor):
        # Import MotionSensor *after* patching
        from inventory_subsystem.devices.motion import MotionSensor
        sensor = MotionSensor(pin=17)
        return sensor


@pytest.fixture
def mock_led() -> PWMLED:
    return PWMLED(pin=12, pin_factory=MockFactory(pin_class=MockPWMPin))

@pytest.fixture
def led_toggle_actuator(mock_led: PWMLED) -> LedActuator:
    """Fixture actuator for the LED_TOGGLE action."""
    return LedActuator(device=mock_led, action=Action.LED_TOGGLE, state=0)


@pytest.fixture
def all_test_sensors(mock_motion_sensor) -> list[Sensor]:
    """Fixture returning all mocked sensors."""
    return [mock_motion_sensor]


@pytest.fixture
def all_test_actuators(led_toggle_actuator) -> list[Actuator]:
    """Fixture returning all mocked actuators."""
    return [led_toggle_actuator]

# @pytest.fixture
# def device_controller(all_actuators: list[Actuator]) -> DeviceController:
#     """Fixture DeviceController instantiated with all available actuators and sensors."""
#     return DeviceController(actuators=all_actuators)