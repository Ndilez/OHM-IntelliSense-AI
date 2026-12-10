
import csv
import json
from pathlib import Path
from urllib.request import Request, urlopen

data_path = Path(__file__).parent / "pump_training_data.csv"

with data_path.open("r", newline="") as file:
    reader = csv.DictReader(file)

    readings = [
        [
            float(row["vibration"]),
            float(row["temperature"]),
            float(row["pressure"])
        ]
        for row in reader
    ]

payload = json.dumps({"readings": readings}).encode("utf-8")

request = Request(
    "http://127.0.0.1:8000/api/ml/train",
    data=payload,
    headers={"Content-Type": "application/json"},
    method="POST"
)

with urlopen(request) as response:
    print("HTTP status:", response.status)
    print(response.read().decode("utf-8"))
