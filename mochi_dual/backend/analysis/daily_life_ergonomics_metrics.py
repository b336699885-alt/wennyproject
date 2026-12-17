"""Summarize daily-life ergonomics runs from MongoDB and Unity screenshots."""

from __future__ import annotations

import argparse
import statistics
from collections import defaultdict
from pathlib import Path

from pymongo import MongoClient


DEFAULT_DB = "robot_exp_mochi_functional_daily_life_ergonomics_v4_release"
DEFAULT_COLLECTION = (
    "experiment_logs_functional_daily_life_ergonomics_v4_release_semantic"
)
DEFAULT_CAPTURE_ROOT = (
    Path(__file__).resolve().parents[2] / "unity" / "DailyLifeCaptures"
)


def numeric_values(documents: list[dict], key: str) -> list[float]:
    values: list[float] = []
    for document in documents:
        value = document.get(key)
        if isinstance(value, (int, float)) and float(value) >= 0.0:
            values.append(float(value))
    return values


def mean_or_zero(values: list[float]) -> float:
    return statistics.mean(values) if values else 0.0


def max_or_zero(values: list[float]) -> float:
    return max(values) if values else 0.0


def main() -> None:
    parser = argparse.ArgumentParser()
    parser.add_argument("--mongo-uri", default="mongodb://127.0.0.1:27017/")
    parser.add_argument("--db", default=DEFAULT_DB)
    parser.add_argument("--collection", default=DEFAULT_COLLECTION)
    parser.add_argument("--capture-root", type=Path, default=DEFAULT_CAPTURE_ROOT)
    parser.add_argument("--expected-records", type=int, default=45)
    parser.add_argument("--expected-images", type=int, default=90)
    args = parser.parse_args()

    collection = MongoClient(args.mongo_uri)[args.db][args.collection]
    projection = {
        "_id": 0,
        "scenario_run_id": 1,
        "scenario_variant_name": 1,
        "scenario_stance_forward_offset": 1,
        "correct": 1,
        "navigation_error": 1,
        "interaction_reach_distance": 1,
        "body_collision_count": 1,
        "ergonomic_pass": 1,
    }
    groups: dict[str, list[dict]] = defaultdict(list)
    for document in collection.find({}, projection):
        run_id = document.get("scenario_run_id", "")
        if run_id:
            groups[run_id].append(document)

    print(
        "| run_id | stance | offset | records | correct | ergonomic | images | "
        "navigation mean/max | reach mean/max | collisions | status |"
    )
    print("|---|---|---:|---:|---:|---:|---:|---:|---:|---:|---|")

    total_records = 0
    total_correct = 0
    total_images = 0
    total_collisions = 0
    complete_runs = 0
    for run_id in sorted(groups):
        documents = groups[run_id]
        first = documents[0]
        navigation = numeric_values(documents, "navigation_error")
        reach = numeric_values(documents, "interaction_reach_distance")
        correct = sum(bool(document.get("correct")) for document in documents)
        ergonomic = sum(bool(document.get("ergonomic_pass")) for document in documents)
        collisions = sum(int(document.get("body_collision_count", 0)) for document in documents)
        images = len(list((args.capture_root / run_id).glob("*.png")))
        complete = (
            len(documents) == args.expected_records
            and correct == args.expected_records
            and ergonomic == args.expected_records
            and collisions == 0
            and images == args.expected_images
        )
        complete_runs += int(complete)
        total_records += len(documents)
        total_correct += correct
        total_images += images
        total_collisions += collisions
        print(
            f"| {run_id} | {first.get('scenario_variant_name', '')} | "
            f"{float(first.get('scenario_stance_forward_offset', 0.0)):+.3f} m | "
            f"{len(documents)} | {correct} | {ergonomic} | {images} | "
            f"{mean_or_zero(navigation):.3f}/{max_or_zero(navigation):.3f} m | "
            f"{mean_or_zero(reach):.3f}/{max_or_zero(reach):.3f} m | "
            f"{collisions} | {'PASS' if complete else 'CHECK'} |"
        )

    print(
        f"\nSummary: runs={len(groups)}, complete={complete_runs}, "
        f"records={total_records}, correct={total_correct}, "
        f"images={total_images}, collisions={total_collisions}"
    )


if __name__ == "__main__":
    main()
