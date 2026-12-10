# OHM IntelliSense AI

**AI-Powered Industrial Equipment Condition Monitoring and Anomaly Detection Platform**

OHM IntelliSense AI is an industrial intelligence platform designed to collect equipment sensor readings, analyse operating conditions, and identify unusual equipment behaviour using machine learning.

The project aims to help industrial operators improve equipment visibility, support maintenance decisions, and move towards data-driven predictive maintenance.

> **Development status:** Active prototype. The current machine-learning model is trained using synthetic pump sensor data. Its results are experimental and have not been validated against real industrial operating data.

---

## 1. Project Vision

Industrial equipment failures can lead to unplanned downtime, increased maintenance costs, and operational disruptions.

OHM IntelliSense AI aims to address this challenge through an integrated platform combining:

- Equipment and sensor data management.
- Real-time and historical sensor monitoring.
- Machine-learning-based anomaly detection.
- Equipment condition assessment.
- Historical analysis and reporting.
- A foundation for future predictive maintenance capabilities.

The initial implementation focuses on industrial pumps, with an architecture intended to support additional equipment categories in future versions.

## 2. Core Technology Stack

| Component | Technology |
|---|---|
| Backend API | ASP.NET Core Web API |
| Backend language | C# |
| Framework | .NET 10 |
| Architecture | Layered / Clean Architecture principles |
| Machine Learning | Python |
| ML framework | Scikit-learn |
| Anomaly detection | Isolation Forest |
| ML API | FastAPI |
| Database | Microsoft SQL Server |
| ORM | Entity Framework Core |
| Frontend (planned) | React and TypeScript |
| UI styling (planned) | Tailwind CSS |
| Source control | Git and GitHub |

## 3. System Architecture

The platform is organised into separate components to improve maintainability, scalability, and separation of responsibilities.

```text
OHM IntelliSense AI
│
├── Frontend
│   └── React + TypeScript (planned)
│
├── Backend
│   ├── OHM.API
│   ├── OHM.Application
│   ├── OHM.Domain
│   └── OHM.Infrastructure
│
├── ML Engine
│   ├── FastAPI
│   ├── Isolation Forest
│   ├── Model Training
│   └── Prediction Services
│
├── Database
│   └── Microsoft SQL Server
│
└── Documentation and Infrastructure
```

### Backend responsibilities

- Expose REST API endpoints.
- Manage equipment and sensor records.
- Store sensor readings and anomaly assessments.
- Coordinate machine-learning analysis.
- Apply application and domain logic.

### Machine-learning responsibilities

- Prepare sensor data for analysis.
- Train the Isolation Forest model.
- Detect unusual patterns in sensor measurements.
- Return anomaly classifications and scores.

### Database responsibilities

- Store equipment information.
- Maintain sensor configurations.
- Record historical sensor readings.
- Persist anomaly assessment results.

## 4. Current Features

The current prototype includes:

- Equipment registration and management.
- Sensor registration and configuration.
- Sensor reading storage.
- Python-based machine-learning engine.
- Isolation Forest model training.
- Anomaly prediction API.
- Backend integration with the ML engine.
- Automated anomaly assessment persistence.
- SQL Server database integration.
- Entity Framework Core migrations.

## 5. Initial Monitoring Parameters

The initial pump-monitoring prototype uses three sensor measurements:

| Parameter | Unit | Purpose |
|---|---|---|
| Vibration | mm/s | Monitor vibration behaviour |
| Temperature | °C | Monitor operating temperature |
| Pressure | bar | Monitor pressure behaviour |

The current demonstration values and sensor ranges are provisional. They must be checked against equipment specifications and manufacturer guidance before real-world deployment.

## 6. Repository Structure

```text
OHM-IntelliSense-AI/
│
├── backend/
│   ├── OHM.API/
│   ├── OHM.Application/
│   ├── OHM.Domain/
│   └── OHM.Infrastructure/
│
├── ml-engine/
│   ├── app/
│   ├── artifacts/
│   ├── tests/
│   ├── train_model.py
│   ├── test_predictions.py
│   └── requirements.txt
│
├── frontend/
├── data-engineering/
├── database/
├── infrastructure/
├── tests/
├── docs/
│
├── .gitignore
└── OHM.IntelliSense.slnx
```

Some directories are reserved for planned development and may not yet contain implementation files.

## 7. Running the Project Locally

### Prerequisites

Install the following:

- .NET 10 SDK
- Python 3.12
- Microsoft SQL Server
- Visual Studio Code
- Git

### Backend API

From the project root:

```powershell
dotnet restore
dotnet build
dotnet run --project backend/OHM.API
```

The API is configured to run locally at:

```text
http://localhost:5089
```

Swagger documentation:

```text
http://localhost:5089/swagger
```

### Machine Learning Engine

Install the Python dependencies:

```powershell
.\ml-engine\.venv\Scripts\python.exe -m pip install -r ml-engine/requirements.txt
```

Start the ML API:

```powershell
.\ml-engine\.venv\Scripts\python.exe -m uvicorn app.main:app --app-dir ml-engine --port 8000
```

FastAPI documentation:

```text
http://localhost:8000/docs
```

The Python environment and trained model artifact are local development resources and are not committed to Git.

### Database

The backend uses Microsoft SQL Server and Entity Framework Core.

Configure the database connection for your environment before starting the API.

Apply migrations when required:

```powershell
dotnet ef database update --project backend/OHM.Infrastructure --startup-project backend/OHM.API
```

Use local development secrets or environment variables for connection strings and other sensitive configuration.

## 8. Machine Learning Approach

The prototype uses the Isolation Forest algorithm from Scikit-learn.

Isolation Forest is an unsupervised anomaly-detection algorithm that identifies observations that differ from the patterns found in the training dataset.

The current model uses:

- Algorithm: Isolation Forest
- Number of estimators: 200
- Contamination parameter: 0.05
- Random state: 42

The model currently uses synthetic pump sensor data for development and integration testing.

**Important:** An anomaly classification indicates unusual behaviour according to the trained model. It does not establish the cause of a fault or confirm that equipment is failing.

Future development will include real sensor datasets, model evaluation, threshold calibration, and validation with industrial equipment specialists.

## 9. Engineering Principles

The project follows these engineering priorities:

- Object-oriented programming.
- Separation of concerns.
- Maintainable and reusable components.
- Input validation.
- Error handling.
- Database integrity.
- API design and documentation.
- Automated testing.
- Version control.
- Secure configuration management.
- Performance and scalability considerations.

## 10. Development Roadmap

| Phase | Objective | Status |
|---|---|---|
| 1 | Backend foundation and project structure | Completed |
| 2 | SQL Server integration and persistence | Completed |
| 3 | Python ML engine and Isolation Forest | Prototype completed |
| 4 | Backend-to-ML integration | Prototype completed |
| 5 | Git and GitHub source control | Completed |
| 6 | Professional documentation | In progress |
| 7 | React and TypeScript dashboard | Planned |
| 8 | Automated unit and integration testing | Planned |
| 9 | Docker and CI/CD pipeline | Planned |
| 10 | Real industrial sensor data integration | Planned |
| 11 | Model evaluation and performance monitoring | Planned |
| 12 | Deployment and production hardening | Planned |

## 11. Future Enhancements

Planned capabilities include:

- Interactive industrial equipment dashboard.
- Live sensor-data ingestion.
- Equipment health indicators.
- Historical sensor trend visualisations.
- Anomaly notifications and alerts.
- Maintenance recommendations.
- Equipment performance reporting.
- Model versioning and monitoring.
- Secure authentication and role-based access.
- Cloud and container deployment.

## 12. Disclaimer

OHM IntelliSense AI is currently an experimental engineering prototype.

It is not certified for safety-critical industrial use. Its machine-learning outputs should not be used as the sole basis for equipment shutdown, maintenance decisions, or safety interventions.

Real-world deployment requires validated sensor data, equipment-specific thresholds, model evaluation, cybersecurity controls, and appropriate engineering review.

## 13. Author

**Andile Vilakati**

Software Development | Systems Engineering | Industrial AI

GitHub: [Ndilez](https://github.com/Ndilez)

---

*OHM IntelliSense AI — Building intelligent systems for industrial equipment monitoring.*