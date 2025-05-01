from common.devices.actuator import Action, Command
from inventory_subsystem.devices.buzzer import BuzzerActuator


def test_buzzer_turns_on_and_off(buzzer_actuator: BuzzerActuator):
    on_command = Command(action=Action.BUZZER_TOGGLE, data=1)
    result_on = buzzer_actuator.control_actuator(on_command)
    assert result_on is True
    assert buzzer_actuator.device.value == 1

    result_on_again = buzzer_actuator.control_actuator(on_command)
    assert result_on_again is False

    off_command = Command(action=Action.BUZZER_TOGGLE, data=0)
    result_off = buzzer_actuator.control_actuator(off_command)
    assert result_off is True
    assert buzzer_actuator.device.value == 0

    result_off_again = buzzer_actuator.control_actuator(off_command)
    assert result_off_again is False


def test_invalid_buzzer_command_action(buzzer_actuator: BuzzerActuator):
    invalid_command = Command(action=Action.FAN_TOGGLE, data=1)
    assert buzzer_actuator.control_actuator(invalid_command) is False


def test_invalid_buzzer_command_data(buzzer_actuator: BuzzerActuator):
    invalid_data_command = Command(action=Action.BUZZER_TOGGLE, data=2)
    assert buzzer_actuator.control_actuator(invalid_data_command) is False
