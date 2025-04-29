from iot_subsystems.src.common.devices.actuator import Action, Actuator, Command
from dataclasses import dataclass
import contextlib
import time
import seeed_python_reterminal.core as rt


@dataclass
class BuzzerActuator(Actuator):
    """Actuator class for controlling the reTerminal's built-in buzzer."""

    device: None
    action: Action
    state: float

    def control_actuator(self, command: Command) -> bool:
        if command.action != self.action:
            raise ValueError(
                f"Incompatible action: {command.action} for this actuator."
            )

        if not (self.action.min_value <= command.data <= self.action.max_value):
            raise ValueError(
                f"Command data {command.data} out of range ({self.action.min_value}-{self.action.max_value})"
            )

        try:
            new_state = bool(int(command.data))
            rt.buzzer = new_state

            changed = self.state != new_state
            self.state = new_state

            print(f"BUZZER {'ON' if new_state else 'OFF'}")

            return changed
        except Exception as e:
            print(f"Failed to control buzzer: {e}")
            return False


TEST_SLEEP_TIME = 1


def main() -> None:
    """Routine for testing buzzer when this file is run as a script.

    Usage:
        $ PYTHONPATH=src:${PYTHONPATH} python src/example_system/devices/buzzer_actuator.py
    Alternatively:
        $ export PYTHONPATH=${HOME}/path-to-repository/src:${PYTHONPATH}
        $ python src/example_system/devices/buzzer_actuator.py
    """
    buzzer_actuator = BuzzerActuator(device=None, action=Action.BUZZER_TOGGLE, state=0)

    buzzer_on = Command(Action.BUZZER_TOGGLE, 1)
    buzzer_off = Command(Action.BUZZER_TOGGLE, 0)

    buzzer_actuator.control_actuator(buzzer_on)
    time.sleep(TEST_SLEEP_TIME)

    buzzer_actuator.control_actuator(buzzer_on)
    time.sleep(TEST_SLEEP_TIME)

    buzzer_actuator.control_actuator(buzzer_off)
    time.sleep(TEST_SLEEP_TIME)

    buzzer_actuator.control_actuator(buzzer_off)
    time.sleep(TEST_SLEEP_TIME)


if __name__ == "__main__":
    with contextlib.suppress(KeyboardInterrupt):
        main()
