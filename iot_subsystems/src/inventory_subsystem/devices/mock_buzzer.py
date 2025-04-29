# mock_seeed_python_reterminal/core.py

"""
Mock implementation of seeed_python_reterminal.core for development on macOS
or other platforms without access to reTerminal hardware.
"""

class MockBuzzer:
    def __init__(self):
        self._state = False

    @property
    def buzzer(self):
        return self._state

    @buzzer.setter
    def buzzer(self, value: bool):
        self._state = bool(value)
        print(f"[Mock] Buzzer {'ON' if self._state else 'OFF'}")


# Simulate the `seeed_python_reterminal.core` module interface
# by exposing a "buzzer" property just like the real module
buzzer_device = MockBuzzer()

# Provide a module-level `buzzer` property
# so you can do `import ... as rt` and use `rt.buzzer = True`
import sys
import types

this_module = types.SimpleNamespace()
this_module.buzzer = False  # default state

def _buzzer_setter(value):
    buzzer_device.buzzer = value
    this_module.buzzer = value

def _buzzer_getter():
    return this_module.buzzer

# monkey-patch module-level property
class MockCore(types.ModuleType):
    @property
    def buzzer(self):
        return _buzzer_getter()

    @buzzer.setter
    def buzzer(self, value):
        _buzzer_setter(value)

sys.modules["seeed_python_reterminal.core"] = MockCore("seeed_python_reterminal.core")
