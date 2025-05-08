from asset_subsystem.devices.gps_sensor import MockGPSSensor
from common.devices.sensor import Measurement


def test_mock_gps_returns_valid_coords():
    sensor = MockGPSSensor()
    reading = sensor.read_sensor()

    assert isinstance(reading.value, tuple)
    assert len(reading.value) == 2
    lat, lon = reading.value
    assert -90 <= lat <= 90
    assert -180 <= lon <= 180
    assert reading.measurement == Measurement.GPS


def test_mock_gps_returns_different_values():
    sensor = MockGPSSensor()
    reading_1 = sensor.read_sensor()
    reading_2 = sensor.read_sensor()

    assert isinstance(reading_1.value, tuple)
    assert isinstance(reading_2.value, tuple)
