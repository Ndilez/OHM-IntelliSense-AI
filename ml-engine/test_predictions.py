
import json
from urllib.request import Request, urlopen

# Normal operating observations and deliberately unusual observations.
test_readings = {
    "readings": [
        [2.5, 65.0, 5.0],
        [2.6, 66.0, 4.9],
        [2.4, 64.0, 5.1],
        [9.5, 105.0, 1.5],
        [12.0, 115.0, 1.0]
    ]
}

payload = json.dumps(test_readings).encode("utf-8")

request = Request(
    "http://127.0.0.1:8000/api/ml/predict",
    data=payload,
    headers={"Content-Type": "application/json"},
    method="POST"
)

with urlopen(request) as response:
    print("HTTP status:", response.status)
    result = json.loads(response.read().decode("utf-8"))

    print(json.dumps(result, indent=4))
