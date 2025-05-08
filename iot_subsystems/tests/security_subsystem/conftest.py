import sys
from unittest.mock import MagicMock, patch
import pytest


# create a mock GPIO module because it would import from the actual class and it does not work on mac
class MockGPIO:
    IN = 1
    OUT = 0


mock_grove_module = MagicMock()
sys.modules["grove"] = mock_grove_module
sys.modules["grove.grove_mini_pir_motion_sensor"] = MagicMock()
sys.modules["RPi"] = MagicMock()
sys.modules["RPi.GPIO"] = MockGPIO()
with patch("grove.gpio.GPIO", new=MockGPIO):
    from gpiozero.pins.mock import MockFactory, MockPWMPin, MockPin
    from gpiozero import PWMLED, Button
    from common.devices.actuator import Action, Actuator
    from security_subsystem.devices.led import LedActuator
    from common.devices.sensor import Sensor
    from security_subsystem.devices.motion import (
        MotionSensor,
        MockGroveMiniPIRMotionSensor,
    )
    from security_subsystem.devices.door import MagneticDoorSensor
    from common.devices.device_controller import DeviceController
    from security_subsystem.devices.buzzer import MockBuzzer
    from security_subsystem.devices.buzzer import BuzzerActuator


@pytest.fixture
def mock_button():
    return Button(pin=16, pull_up=True, pin_factory=MockFactory(pin_class=MockPin))


@pytest.fixture
def mock_door_sensor(mock_button) -> MagneticDoorSensor:
    return MagneticDoorSensor(device=mock_button)


@pytest.fixture
def mock_motion_sensor() -> MotionSensor:
    return MotionSensor(device=MockGroveMiniPIRMotionSensor(pin=17))


@pytest.fixture
def mock_led() -> PWMLED:
    return PWMLED(pin=12, pin_factory=MockFactory(pin_class=MockPWMPin))


@pytest.fixture
def mock_buzzer():
    return MockBuzzer()


@pytest.fixture
def buzzer_actuator(mock_buzzer) -> BuzzerActuator:
    return BuzzerActuator(device=mock_buzzer)


@pytest.fixture
def led_toggle_actuator(mock_led: PWMLED) -> LedActuator:
    return LedActuator(device=mock_led, action=Action.LED_TOGGLE, state=0)


@pytest.fixture
def all_test_sensors(mock_motion_sensor, mock_door_sensor) -> list[Sensor]:
    return [mock_motion_sensor, mock_door_sensor]


@pytest.fixture
def all_test_actuators(led_toggle_actuator, buzzer_actuator) -> list[Actuator]:
    return [led_toggle_actuator, buzzer_actuator]


@pytest.fixture
def device_controller(all_test_actuators: list[Actuator], all_test_sensors: list[Sensor]) -> DeviceController:
    return DeviceController(actuators=all_test_actuators, sensors=all_test_sensors)
