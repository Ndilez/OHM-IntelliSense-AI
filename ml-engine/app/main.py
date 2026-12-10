
from pathlib import Path

import numpy as np
from fastapi import FastAPI, HTTPException
from pydantic import BaseModel, Field
from typing import List

from app.models.anomaly_detector import AnomalyDetector


# Model storage location
MODEL_PATH = (
    Path(__file__).resolve().parents[1]
    / "artifacts"
    / "pump_isolation_forest.joblib"
)


app = FastAPI(
    title="OHM IntelliSense AI",
    description="Industrial Equipment Anomaly Detection Engine",
    version="1.0.0"
)


detector = AnomalyDetector()


class TrainingRequest(BaseModel):
    readings: List[List[float]] = Field(min_length=20)


class PredictionRequest(BaseModel):
    readings: List[List[float]] = Field(min_length=1)


@app.on_event("startup")
def load_saved_model():
    """Load the previously trained model when the API starts."""

    try:
        loaded = detector.load(MODEL_PATH)

        if loaded:
            print("Saved anomaly detection model loaded successfully.")
        else:
            print("No saved model found. Training is required.")

    except (ValueError, OSError) as error:
        print(f"Could not load saved model: {error}")


@app.get("/")
def health_check():
    return {
        "application": "OHM IntelliSense AI",
        "status": "running",
        "engine": "Isolation Forest",
        "model_trained": detector.is_trained
    }


@app.post("/api/ml/train")
def train_model(request: TrainingRequest):

    try:
        detector.train(np.array(request.readings))

        detector.save(MODEL_PATH)

        return {
            "message": "Anomaly detection model trained and saved successfully.",
            "training_samples": len(request.readings),
            "model_path": str(MODEL_PATH)
        }

    except ValueError as error:
        raise HTTPException(status_code=400, detail=str(error))

    except RuntimeError as error:
        raise HTTPException(status_code=400, detail=str(error))


@app.post("/api/ml/predict")
def predict_anomalies(request: PredictionRequest):

    try:
        results = detector.predict(np.array(request.readings))

        return {
            "predictions": results,
            "total_readings": len(results),
            "anomalies_detected": sum(
                item["is_anomaly"] for item in results
            )
        }

    except RuntimeError as error:
        raise HTTPException(status_code=409, detail=str(error))

    except ValueError as error:
        raise HTTPException(status_code=400, detail=str(error))
