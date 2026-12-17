#!/usr/bin/env python3
"""Export deterministic metrics for the MOCHI handover interaction experiment."""

import argparse
import csv
import json
from collections import Counter
from pathlib import Path

from pymongo import MongoClient


def norm(value):
    return str(value or "").replace(" ", "").replace("_", "").lower()


def accuracy(rows, expected_key, predicted_key):
    valid = [row for row in rows if row.get(expected_key)]
    correct = sum(
        norm(row.get(expected_key)) == norm(row.get(predicted_key))
        for row in valid
    )
    return {
        "correct": correct,
        "total": len(valid),
        "accuracy_percent": round(100 * correct / len(valid), 4) if valid else None,
    }


def main():
    parser = argparse.ArgumentParser()
    parser.add_argument("--db", default="robot_exp_mochi_handover")
    parser.add_argument("--suffix", default="_handover_semantic")
    parser.add_argument("--out", required=True)
    parser.add_argument("--expected-trials", type=int, default=7)
    args = parser.parse_args()

    output_dir = Path(args.out)
    output_dir.mkdir(parents=True, exist_ok=True)
    db = MongoClient("mongodb://localhost:27017/")[args.db]

    individual_rows = list(db[f"experiment_logs{args.suffix}"].find(
        {"ground_truth": {"$in": ["GivingObject", "ReceivingObject"]}}, {"_id": 0}))
    scenes = list(db.multi_scene_logs.find(
        {"ground_truth_joint_action": "HandOverObject"}, {"_id": 0}))

    role_metrics = {
        role: accuracy(
            [row for row in individual_rows if row.get("ground_truth") == role],
            "ground_truth", "spatial_action")
        for role in ("GivingObject", "ReceivingObject")
    }
    joint_metrics = accuracy(
        scenes, "ground_truth_joint_action", "joint_action")
    predicted_joint_counts = Counter(
        scene.get("joint_action", "None") for scene in scenes)

    metrics = {
        "experiment_id": "MOCHI_HANDOVER_001",
        "database": args.db,
        "collection": f"experiment_logs{args.suffix}",
        "giving_object_har": role_metrics["GivingObject"],
        "receiving_object_har": role_metrics["ReceivingObject"],
        "joint_action_accuracy": joint_metrics,
        "pairing_coverage": {
            "paired_scenes": len(scenes),
            "expected_trials": args.expected_trials,
            "percent": round(100 * len(scenes) / args.expected_trials, 4)
                       if args.expected_trials else None,
        },
        "predicted_joint_action_counts": dict(predicted_joint_counts),
    }

    (output_dir / "HANDOVER_METRICS.json").write_text(
        json.dumps(metrics, indent=2, default=str) + "\n", encoding="utf-8")

    with (output_dir / "HANDOVER_SCENES.csv").open(
            "w", newline="", encoding="utf-8") as handle:
        fields = [
            "interaction_id", "virtual_day", "virtual_hour", "room",
            "joint_action", "ground_truth_joint_action",
            "joint_action_confidence", "joint_state", "correct",
        ]
        writer = csv.DictWriter(handle, fields)
        writer.writeheader()
        for scene in scenes:
            row = {key: scene.get(key, "") for key in fields}
            row["correct"] = (
                norm(scene.get("joint_action")) ==
                norm(scene.get("ground_truth_joint_action")))
            writer.writerow(row)

    print(json.dumps(metrics, indent=2))


if __name__ == "__main__":
    main()
