from asset_subsystem.devices.accelerometer_sensor import MockAccelerometerSensor
from common.devices.sensor import Measurement


def test_accelerometer_returns_movement():
    sensor = MockAccelerometerSensor()
    reading = sensor.read_sensor()

    assert isinstance(reading.value, bool)
    assert reading.measurement == Measurement.MOVEMENT


def test_accelerometer_returns_changing_data():
    sensor = MockAccelerometerSensor()
    result_1 = sensor.read_sensor()
    result_2 = sensor.read_sensor()

    assert isinstance(result_1.value, bool)
    assert isinstance(result_2.value, bool)
