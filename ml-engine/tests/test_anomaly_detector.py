
import numpy as np
import pytest

from app.models.anomaly_detector import AnomalyDetector


@pytest.fixture
def training_data():
    """Generate reproducible normal operating observations."""
    rng = np.random.default_rng(42)

    vibration = rng.normal(2.5, 0.25, 100)
    temperature = rng.normal(65.0, 3.0, 100)
    pressure = rng.normal(5.0, 0.3, 100)

    return np.column_stack(
        (vibration, temperature, pressure)
    )


@pytest.fixture
def trained_detector(training_data):
    detector = AnomalyDetector()
    detector.train(training_data)
    return detector


def test_model_trains_successfully(trained_detector):
    assert trained_detector.is_trained is True


def test_model_rejects_less_than_20_observations():
    detector = AnomalyDetector()
    readings = np.ones((10, 3))

    with pytest.raises(ValueError):
        detector.train(readings)


def test_model_rejects_invalid_training_data():
    detector = AnomalyDetector()
    readings = np.ones((30, 3))
    readings[0, 0] = np.nan

    with pytest.raises(ValueError):
        detector.train(readings)


def test_prediction_returns_expected_structure(trained_detector):
    readings = np.array([[2.5, 65.0, 5.0]])

    results = trained_detector.predict(readings)

    assert len(results) == 1
    assert "is_anomaly" in results[0]
    assert "anomaly_score" in results[0]
    assert "status" in results[0]


def test_prediction_rejects_wrong_feature_count(trained_detector):
    readings = np.array([[2.5, 65.0]])

    with pytest.raises(ValueError):
        trained_detector.predict(readings)


def test_prediction_rejects_invalid_values(trained_detector):
    readings = np.array([[np.nan, 65.0, 5.0]])

    with pytest.raises(ValueError):
        trained_detector.predict(readings)


def test_prediction_before_training_fails():
    detector = AnomalyDetector()

    with pytest.raises(RuntimeError):
        detector.predict(np.array([[2.5, 65.0, 5.0]]))


def test_model_can_be_saved_and_loaded(
    trained_detector, tmp_path
):
    model_path = tmp_path / "test_model.joblib"

    trained_detector.save(model_path)

    loaded_detector = AnomalyDetector()
    loaded = loaded_detector.load(model_path)

    assert loaded is True
    assert loaded_detector.is_trained is True

    readings = np.array([[2.5, 65.0, 5.0]])

    original = trained_detector.predict(readings)
    restored = loaded_detector.predict(readings)

    assert original == restored
