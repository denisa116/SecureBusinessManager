import sys
import json

logs = json.load(sys.stdin)

relevant_events = [
    "Login eșuat",
    "Login blocat",
    "Cont blocat automat",
    "Tentativă acces neautorizat",
    "Scenariu comportamental suspect",
    "Incident securitate simulat",
    "Activitate suspectă simulată"
]

users = {}

for log in logs:
    event_type = log.get("EventType", "")

    if event_type not in relevant_events:
        continue

    username = log.get("Username", "unknown")

    if username not in users:
        users[username] = {
            "total_events": 0,
            "failed_logins": 0,
            "high_risk": 0,
            "medium_risk": 0
        }

    users[username]["total_events"] += 1

    if event_type == "Login eșuat":
        users[username]["failed_logins"] += 1

    if log.get("RiskLevel") == "Ridicat":
        users[username]["high_risk"] += 1

    if log.get("RiskLevel") == "Mediu":
        users[username]["medium_risk"] += 1

results = []

for username, data in users.items():
    score = (
        data["failed_logins"] * 20
        + data["high_risk"] * 25
        + data["medium_risk"] * 10
    )

    if data["total_events"] > 10:
        score += 10

    if score > 100:
        score = 100

    if score >= 70:
        classification = "Suspect"
    elif score >= 35:
        classification = "Risc mediu"
    else:
        classification = "Normal"

    results.append({
        "Username": username,
        "TotalEvents": data["total_events"],
        "FailedLogins": data["failed_logins"],
        "HighRiskEvents": data["high_risk"],
        "MediumRiskEvents": data["medium_risk"],
        "RiskScore": score,
        "Classification": classification
    })

results.sort(key=lambda item: item["RiskScore"], reverse=True)

print(json.dumps(results, ensure_ascii=False))