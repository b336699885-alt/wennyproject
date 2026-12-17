"""Summarize occlusion-robustness runs from MongoDB and Unity screenshots."""

from __future__ import annotations

import argparse
import statistics
from collections import defaultdict
from pathlib import Path

from pymongo import MongoClient


DEFAULT_DB = "robot_exp_mochi_functional_daily_life_occlusion_v3_release"
DEFAULT_COLLECTION = (
    "experiment_logs_functional_daily_life_occlusion_v3_release_semantic"
)
DEFAULT_CAPTURE_ROOT = (
    Path(__file__).resolve().parents[2] / "unity" / "DailyLifeCaptures"
)


def numeric_values(documents: list[dict], key: str, minimum: float = 0.0) -> list[float]:
    values: list[float] = []
    for document in documents:
        value = document.get(key)
        if isinstance(value, (int, float)) and float(value) >= minimum:
            values.append(float(value))
    return values


def mean_or_zero(values: list[float]) -> float:
    return statistics.mean(values) if values else 0.0


def min_or_zero(values: list[float]) -> float:
    return min(values) if values else 0.0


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
        "scenario_occlusion_fraction": 1,
        "correct": 1,
        "user_visibility_mean": 1,
        "user_visibility_min": 1,
        "user_visibility_max": 1,
        "interaction_target_visibility_ratio": 1,
    }
    groups: dict[str, list[dict]] = defaultdict(list)
    for document in collection.find({}, projection):
        run_id = document.get("scenario_run_id", "")
        if run_id:
            groups[run_id].append(document)

    print(
        "| run_id | variant | occlusion | records | correct | images | "
        "visibility mean | worst mean | worst best-view | target mean | status |"
    )
    print("|---|---|---:|---:|---:|---:|---:|---:|---:|---:|---|")

    total_records = 0
    total_correct = 0
    total_images = 0
    complete_runs = 0
    for run_id in sorted(groups):
        documents = groups[run_id]
        first = documents[0]
        mean_visibility = numeric_values(documents, "user_visibility_mean")
        best_view_visibility = numeric_values(documents, "user_visibility_max")
        target_visibility = numeric_values(
            documents, "interaction_target_visibility_ratio"
        )
        correct = sum(bool(document.get("correct")) for document in documents)
        images = len(list((args.capture_root / run_id).glob("*.png")))
        complete = (
            len(documents) == args.expected_records
            and correct == args.expected_records
            and images == args.expected_images
        )
        complete_runs += int(complete)
        total_records += len(documents)
        total_correct += correct
        total_images += images
        print(
            f"| {run_id} | {first.get('scenario_variant_name', '')} | "
            f"{float(first.get('scenario_occlusion_fraction', 0.0)):.0%} | "
            f"{len(documents)} | {correct} | {images} | "
            f"{mean_or_zero(mean_visibility):.3f} | "
            f"{min_or_zero(mean_visibility):.3f} | "
            f"{min_or_zero(best_view_visibility):.3f} | "
            f"{mean_or_zero(target_visibility):.3f} | "
            f"{'PASS' if complete else 'CHECK'} |"
        )

    print(
        f"\nSummary: runs={len(groups)}, complete={complete_runs}, "
        f"records={total_records}, correct={total_correct}, images={total_images}"
    )


if __name__ == "__main__":
    main()
