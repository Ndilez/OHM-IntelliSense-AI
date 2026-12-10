
from pathlib import Path

import joblib
import numpy as np
from sklearn.ensemble import IsolationForest


class AnomalyDetector:
    """Detect unusual patterns in industrial sensor readings."""

    def __init__(
        self,
        contamination: float = 0.05,
        random_state: int = 42
    ):
        if not 0 < contamination <= 0.5:
            raise ValueError("Invalid contamination value.")

        self.model = IsolationForest(
            contamination=contamination,
            random_state=random_state,
            n_estimators=200
        )

        self.is_trained = False

    def train(self, readings: np.ndarray) -> None:
        """Train the anomaly detection model."""

        readings = np.asarray(readings, dtype=float)

        if readings.ndim != 2 or readings.shape[0] < 20:
            raise ValueError("At least 20 observations are required.")

        if not np.isfinite(readings).all():
            raise ValueError("Training data contains invalid values.")

        self.model.fit(readings)
        self.is_trained = True

    def predict(self, readings: np.ndarray) -> list[dict]:
        """Identify unusual sensor readings."""

        if not self.is_trained:
            raise RuntimeError("Train the model before prediction.")

        readings = np.asarray(readings, dtype=float)

        if readings.ndim != 2 or not np.isfinite(readings).all():
            raise ValueError("Invalid prediction data.")

        # Ensure prediction data has the same number of features.
        if readings.shape[1] != self.model.n_features_in_:
            raise ValueError(
                f"Expected {self.model.n_features_in_} features, "
                f"received {readings.shape[1]}."
            )

        predictions = self.model.predict(readings)
        scores = self.model.decision_function(readings)

        return [
            {
                "is_anomaly": bool(prediction == -1),
                "anomaly_score": round(float(-score), 6),
                "status": "ANOMALY" if prediction == -1 else "NORMAL"
            }
            for prediction, score in zip(predictions, scores)
        ]

    def save(self, file_path: str | Path) -> None:
        """Save the trained model to disk."""

        if not self.is_trained:
            raise RuntimeError("Cannot save an untrained model.")

        file_path = Path(file_path)
        file_path.parent.mkdir(parents=True, exist_ok=True)

        joblib.dump(
            {
                "model": self.model,
                "is_trained": self.is_trained
            },
            file_path
        )

    def load(self, file_path: str | Path) -> bool:
        """Load a previously trained model from disk."""

        file_path = Path(file_path)

        if not file_path.exists():
            return False

        saved_data = joblib.load(file_path)

        if not isinstance(saved_data, dict):
            raise ValueError("Invalid saved model format.")

        model = saved_data.get("model")
        is_trained = saved_data.get("is_trained")

        if not isinstance(model, IsolationForest):
            raise ValueError("Saved model is not an Isolation Forest.")

        if is_trained is not True:
            raise ValueError("Saved model is not marked as trained.")

        self.model = model
        self.is_trained = True

        return True
