import contextlib
import logging
import time

from common.devices.actuator import Action, Command
from security_subsystem.devices.toggle_actuator import ToggleActuator

logger = logging.getLogger(__name__)


class MockBuzzer:
    def __init__(self):
        self._state = 0

    def on(self):
        self._state = 1

    def off(self):
        self._state = 0

    @property
    def value(self):
        return self._state


class ReterminalBuzzer:
    """Wrapper for controlling the reTerminal buzzer via seeed-python-reterminal."""

    def on(self):
        import seeed_python_reterminal.core as rt

        rt.buzzer = True

    def off(self):
        import seeed_python_reterminal.core as rt

        rt.buzzer = False

    @property
    def value(self) -> int:
        import seeed_python_reterminal.core as rt

        return 1 if rt.buzzer else 0


class BuzzerActuator(ToggleActuator):
    device: ReterminalBuzzer
    action: Action
    state: float = 0

    def __init__(self, device: ReterminalBuzzer) -> None:
        self.device = device
        self.action = Action.BUZZER_TOGGLE


TEST_SLEEP_TIME = 1


def main():
    buzzer = ReterminalBuzzer()
    buzzer_actuator = BuzzerActuator(device=buzzer)

    buzz_on = Command(Action.BUZZER_TOGGLE, 1)
    buzz_off = Command(Action.BUZZER_TOGGLE, 0)

    buzzer_actuator.control_actuator(buzz_on)
    time.sleep(TEST_SLEEP_TIME)
    buzzer_actuator.control_actuator(buzz_off)
    time.sleep(TEST_SLEEP_TIME)


if __name__ == "__main__":
    """Standalone test loop for buzzer.

    Usage:
        $ PYTHONPATH=src:${PYTHONPATH} python src/security_subsystem/devices/buzzer.py
    """
    with contextlib.suppress(KeyboardInterrupt):
        main()
