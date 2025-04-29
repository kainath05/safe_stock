from gpiozero import PWMLED
from time import sleep
from dataclasses import dataclass
from common.devices.actuator import Actuator, Action, Command
import logging

logger = logging.getLogger(__name__)


@dataclass
class LedActuator(Actuator):
    """Actuator to control an LED using GPIO with different actions like toggle, pulse, and brightness adjustment"""

    device: PWMLED
    action: Action
    state: float = 0.0

    def control_actuator(self, command: Command) -> bool:
        try:
            if command.action == Action.LED_TOGGLE:
                new_state = float(command.data)
                if not (new_state == 0 or new_state == 1):
                    logger.warning(f"Invalid toggle state: {new_state}. Must be 0 or 1")
                    return False

                if self.device.value == new_state:
                    logger.info("LED already in requested state")
                    return False

                action = "ON" if new_state == 1.0 else "OFF"
                logger.info(f"Turning LED {action}")

                if new_state == 1.0:
                    self.device.on()
                else:
                    self.device.off()
                self.state = new_state
                return True

            elif command.action == Action.LED_BRIGHTNESS:
                brightness = float(command.data)
                if not (0.0 <= brightness <= 1.0):
                    logger.warning(
                        f"Invalid brightness value: {brightness}. Must be between 0.0 and 1.0"
                    )
                    return False

                if self.state == brightness:
                    logger.info("LED already at requested brightness")
                    return False

                logger.info(f"Setting LED brightness to {brightness}")
                self.device.value = brightness
                self.state = brightness
                return True

            elif command.action == Action.LED_PULSE:
                pulse_duration = float(command.data)
                if not (0.0 <= pulse_duration <= 1800.0):
                    logger.warning(
                        f"Invalid pulse duration: {pulse_duration}. Must be between 0.0 and 1800.0"
                    )
                    return False

                logger.info(f"Pulsing LED for {pulse_duration} seconds")
                self.device.pulse(pulse_duration / 2, pulse_duration / 2, n=2)
                return True

            else:
                logger.warning(f"Unsupported action: {command.action.name}")
                return False

        except ValueError:
            logger.error(f"Invalid command data: {command.data}.")
            return False


def main():
    logging.basicConfig(
        level=logging.INFO,
        format="%(asctime)s - %(name)s - %(levelname)s - %(message)s",
    )

    TEST_SLEEP_TIME = 1
    led = PWMLED(pin=12)
    led_actuator = LedActuator(device=led, action=Action.LED_TOGGLE)

    led_on = Command(Action.LED_TOGGLE, 1)
    led_off = Command(Action.LED_TOGGLE, 0)
    led_brightness = Command(Action.LED_BRIGHTNESS, 0.1)
    led_pulse = Command(Action.LED_PULSE, 2.0)

    led_actuator.control_actuator(led_on)
    sleep(TEST_SLEEP_TIME)
    led_actuator.control_actuator(led_off)
    sleep(TEST_SLEEP_TIME)

    led_actuator.control_actuator(led_brightness)
    sleep(TEST_SLEEP_TIME)

    led_actuator.control_actuator(led_pulse)
    sleep(TEST_SLEEP_TIME * 10)


if __name__ == "__main__":
    """
    Usage:
        $ PYTHONPATH=${PYTHONPATH}:src src/hvac_system/devices/led.py
    Alternatively:
        $ export PYTHONPATH=${PYTHONPATH}:${HOME}/path-to-repository/src
        $ python src/hvac_system/devices/led.py
        PYTHONPATH=src python src/hvac_system/devices/led.py
    """
    try:
        main()
    except KeyboardInterrupt:
        pass
