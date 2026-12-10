
# OHM IntelliSense AI — System Architecture

**Project:** OHM IntelliSense AI
**Architecture style:** Layered architecture / Clean Architecture principles
**Backend:** ASP.NET Core Web API (.NET 10)
**Machine Learning:** Python, FastAPI, Scikit-learn
**Database:** Microsoft SQL Server
**Status:** Working prototype — December 2026

---

## 1. System Overview

OHM IntelliSense AI is an industrial equipment intelligence platform designed to analyse equipment sensor measurements and identify potentially abnormal operating patterns.

The initial prototype focuses on industrial pumps and uses an Isolation Forest machine-learning model to analyse:

- Vibration (mm/s)
- Temperature (°C)
- Pressure (bar)

The system combines an ASP.NET Core Web API, a Python-based machine-learning service and Microsoft SQL Server persistence.

The current model is trained using synthetic pump data. It is an experimental prototype and has not yet been validated against real industrial operating data.

## 2. Architecture Overview

The current architecture consists of three implemented components:

1. ASP.NET Core backend.
2. Python machine-learning engine.
3. Microsoft SQL Server database.

The React frontend, automated data pipelines and deployment infrastructure are planned components.

### Logical architecture

```mermaid
flowchart TD
    A[Client / API Consumer] --> B[ASP.NET Core Web API]

    B --> C[Application Layer]
    C --> D[Domain Layer]
    C --> E[Infrastructure Layer]

    E --> F[(Microsoft SQL Server)]

    C --> G[Python FastAPI ML Service]
    G --> H[Isolation Forest Model]

    H --> G
    G --> C

    C --> E

    I[React Dashboard - Planned] -.-> B
    J[Data Engineering - Planned] -.-> B
```

## 3. Backend Architecture

The backend follows Clean Architecture principles by separating business logic, application services and infrastructure concerns.

### 3.1 OHM.Domain

Location: `backend/OHM.Domain`

Contains the core business entities and enumerations.

Important entities include:

- `IndustrialEquipment`
- `Pump`
- `ElectricMotor`
- `Sensor`
- `SensorReading`
- `AnomalyAssesment`

Enumerations include:

- `AnomalyStatus`
- `EquipmentType`
- `SensorType`

The domain layer represents the industrial equipment concepts used by the application.

### 3.2 OHM.Application

Location: `backend/OHM.Application`

Contains application services, DTOs and interfaces.

Current components include:

- `AnomalyAnalysisService`
- `EquipmentService`
- `SensorReadingService`
- `SensorService`

Repository interfaces define how application services access equipment, sensors, readings and anomaly assessments.

`IAnomalyDetectionClient` abstracts communication with the Python machine-learning service.

### 3.3 OHM.Infrastructure

Location: `backend/OHM.Infrastructure`

Implements external dependencies and persistence.

Current components include:

- Entity Framework Core database context.
- SQL Server persistence.
- Repository implementations.
- Python anomaly-detection client.
- Entity Framework Core migrations.

### 3.4 OHM.API

Location: `backend/OHM.API`

Provides HTTP endpoints and dependency-injection configuration.

Current controllers include:

- `AnomalyAnalysisController`
- `AnomalyDetectionController`
- `EquipmentController`
- `SensorReadingsController`
- `SensorsController`

The API acts as the entry point for application operations.

## 4. Machine Learning Architecture

Location: `ml-engine`

The machine-learning component is implemented in Python and exposes functionality through FastAPI.

### Current structure

```text
ml-engine/
├── app/
│   ├── api/
│   ├── core/
│   ├── models/
│   │   └── anomaly_detector.py
│   ├── schemas/
│   ├── services/
│   └── main.py
├── tests/
├── pump_training_data.csv
├── train_model.py
├── test_predictions.py
└── requirements.txt
```

The `api`, `core`, `schemas` and `services` packages currently contain package initialization files; their future responsibilities are not yet implemented.

### 4.1 Model

The current anomaly-detection algorithm is Scikit-learn Isolation Forest.

Configuration:

- Algorithm: Isolation Forest
- Estimators: 200
- Contamination: 0.05
- Random state: 42

The model analyses three input features:

1. Vibration.
2. Temperature.
3. Pressure.

### 4.2 Model output

The prediction response includes:

- `is_anomaly`
- `anomaly_score`
- `status`

The model returns a normal or anomaly classification according to its learned decision boundary.

An anomaly score is a model output, not a direct measurement of equipment health or failure probability.

### 4.3 Training data

The current training dataset is:

`ml-engine/pump_training_data.csv`

It contains synthetic pump measurements.

Real equipment data, labelled failure records and industrial validation are future requirements.

## 5. Database Architecture

The application uses Microsoft SQL Server and Entity Framework Core.

Current database:

`OHMIntelliSenseDB`

The database stores equipment, sensor information, sensor readings and anomaly assessments.

Entity Framework Core migrations currently include:

- `InitialCreate`
- `AddAnomalyAssessments`

The database context is located at:

`backend/OHM.Infrastructure/Persistence/OHMDbContext.cs`

## 6. End-to-End Data Flow

The current analysis workflow is:

1. Equipment and sensor records are registered in the application.
2. Sensor measurements are stored in SQL Server.
3. An analysis request is submitted to the ASP.NET Core API.
4. `AnomalyAnalysisService` retrieves the relevant measurements.
5. Measurements are grouped into vibration, temperature and pressure features.
6. The application communicates with the Python machine-learning service.
7. The Isolation Forest model evaluates the input.
8. The prediction is returned to the application.
9. An anomaly assessment is saved in SQL Server.
10. The API returns the analysis result.

The current prototype uses stored sensor readings. Live industrial sensor ingestion and streaming are not yet implemented.

## 7. Current API and Service Endpoints

Development addresses:

| Component | Address |
|---|---|
| ASP.NET Core API | `http://localhost:5089` |
| ASP.NET Core Swagger | `http://localhost:5089/swagger` |
| Python FastAPI service | `http://localhost:8000` |
| Python API documentation | `http://localhost:8000/docs` |

These are local development addresses, not production endpoints.

## 8. Current Project Structure

```text
OHM-IntelliSense-AI/
├── backend/
│   ├── OHM.API/
│   ├── OHM.Application/
│   ├── OHM.Domain/
│   └── OHM.Infrastructure/
├── ml-engine/
├── frontend/
├── database/
├── data-engineering/
├── infrastructure/
├── tests/
├── docs/
└── OHM.IntelliSense.slnx
```

The frontend, database scripts, data-engineering, infrastructure and dedicated automated test directories are currently empty.

## 9. Security and Configuration

The application must follow secure configuration practices.

Current development configuration uses SQL Server Windows Authentication.

Recommended improvements include:

- Store connection strings in .NET User Secrets during local development.
- Use environment variables or a managed secrets service in deployment.
- Validate and sanitize API input.
- Apply authentication and role-based authorization.
- Protect internal machine-learning service communication.
- Configure HTTPS and secure deployment settings.
- Avoid committing secrets, certificates and local configuration files.

The project `.gitignore` excludes local development settings, Python environments, model artifacts and build outputs.

## 10. Known Limitations

The current implementation is a functional prototype, not a production-ready industrial predictive-maintenance system.

Known limitations:

- Training data is synthetic.
- The model has not been validated against real pump failures.
- No physical sensor integration is implemented.
- No real-time streaming pipeline is implemented.
- The React dashboard has not been developed.
- Automated integration and end-to-end test coverage remains to be developed.
- Model performance and false-positive rates require evaluation using representative data.
- Sensor operating limits need to be verified against equipment manufacturer specifications.

An anomaly classification must not be interpreted as a confirmed equipment fault.

## 11. Planned Architecture Enhancements

### Phase 1 — Frontend

- React.
- TypeScript.
- Tailwind CSS.
- Equipment monitoring dashboard.
- Sensor trend visualizations.
- Anomaly assessment history.

### Phase 2 — Data Engineering

- Real sensor data ingestion.
- Data validation and cleaning.
- Timestamp synchronization.
- Historical data processing.
- Data quality monitoring.

### Phase 3 — Machine Learning

- Real industrial datasets.
- Model evaluation and validation.
- Precision, recall and false-positive analysis.
- Model versioning.
- Model monitoring and retraining.

### Phase 4 — Testing and Security

- Unit tests.
- Integration tests.
- API authentication and authorization.
- Structured logging.
- Error handling and observability.

### Phase 5 — Deployment

- Docker containerization.
- CI/CD automation.
- Environment-specific configuration.
- Production database configuration.
- Cloud or on-premises deployment.

## 12. Long-Term Vision

OHM IntelliSense AI is intended to evolve into an industrial operations intelligence platform.

Potential future modules include:

- Predictive maintenance.
- Equipment lifecycle management.
- Maintenance work orders.
- Spare-parts and inventory management.
- Procurement intelligence.
- Operational performance analytics.

These are roadmap capabilities, not claims about current functionality.

---

**Document status:** Initial architecture baseline. Update this document as the implementation evolves.
