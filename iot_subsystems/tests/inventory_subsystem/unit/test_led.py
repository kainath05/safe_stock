from common.devices.actuator import Action, Command
from inventory_subsystem.devices.led import LedActuator


def test_control_actuator_return_true_off_to_on(led_toggle_actuator: LedActuator):
    led_on = Command(Action.LED_TOGGLE, 1)
    assert led_toggle_actuator.control_actuator(led_on)


def test_control_actuator_return_true_on_to_off(led_toggle_actuator: LedActuator):
    led_on = Command(Action.LED_TOGGLE, 1)
    led_off = Command(Action.LED_TOGGLE, 0)
    led_toggle_actuator.control_actuator(led_on)
    assert led_toggle_actuator.control_actuator(led_off)


def test_control_actuator_return_false_on_to_on(led_toggle_actuator: LedActuator):
    led_on = Command(Action.LED_TOGGLE, 1)
    led_toggle_actuator.control_actuator(led_on)
    assert not led_toggle_actuator.control_actuator(led_on)


def test_control_actuator_return_false_off_to_off(led_toggle_actuator: LedActuator):
    led_off = Command(Action.LED_TOGGLE, 0)
    led_toggle_actuator.control_actuator(led_off)
    assert not led_toggle_actuator.control_actuator(led_off)
