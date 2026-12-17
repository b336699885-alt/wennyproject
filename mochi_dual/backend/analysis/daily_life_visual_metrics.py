"""Summarize visual-robustness runs from MongoDB and Unity screenshots."""

from __future__ import annotations

import argparse
import statistics
from collections import defaultdict
from pathlib import Path

from PIL import Image
from pymongo import MongoClient


DEFAULT_DB = "robot_exp_mochi_functional_daily_life_visual_robustness"
DEFAULT_COLLECTION = (
    "experiment_logs_functional_daily_life_visual_robustness_semantic"
)
DEFAULT_CAPTURE_ROOT = (
    Path(__file__).resolve().parents[2] / "unity" / "DailyLifeCaptures"
)


def image_metrics(run_dir: Path) -> dict[str, float | int]:
    luminance: list[float] = []
    dark_ratio: list[float] = []
    bright_ratio: list[float] = []
    for path in sorted(run_dir.glob("*.png")):
        image = Image.open(path).convert("L").resize((128, 72))
        histogram = image.histogram()
        total = sum(histogram)
        if total <= 0:
            continue
        luminance.append(
            sum(value * count for value, count in enumerate(histogram)) / total
        )
        dark_ratio.append(sum(histogram[:32]) / total)
        bright_ratio.append(sum(histogram[224:]) / total)

    if not luminance:
        return {
            "images": 0,
            "luma_mean": 0.0,
            "luma_min": 0.0,
            "luma_max": 0.0,
            "dark_ratio": 0.0,
            "bright_ratio": 0.0,
        }
    return {
        "images": len(luminance),
        "luma_mean": statistics.mean(luminance),
        "luma_min": min(luminance),
        "luma_max": max(luminance),
        "dark_ratio": statistics.mean(dark_ratio),
        "bright_ratio": statistics.mean(bright_ratio),
    }


def main() -> None:
    parser = argparse.ArgumentParser()
    parser.add_argument("--mongo-uri", default="mongodb://127.0.0.1:27017/")
    parser.add_argument("--db", default=DEFAULT_DB)
    parser.add_argument("--collection", default=DEFAULT_COLLECTION)
    parser.add_argument("--capture-root", type=Path, default=DEFAULT_CAPTURE_ROOT)
    args = parser.parse_args()

    collection = MongoClient(args.mongo_uri)[args.db][args.collection]
    projection = {
        "_id": 0,
        "scenario_run_id": 1,
        "scenario_variant": 1,
        "scenario_environment_profile": 1,
        "scenario_light_intensity_multiplier": 1,
        "correct": 1,
    }
    groups: dict[str, list[dict]] = defaultdict(list)
    for document in collection.find({}, projection):
        run_id = document.get("scenario_run_id", "")
        if run_id:
            groups[run_id].append(document)

    print(
        "| run_id | profile | light | records | correct | images | "
        "mean luma | dark < 32 | bright > 224 |"
    )
    print("|---|---|---:|---:|---:|---:|---:|---:|---:|")
    for run_id in sorted(groups):
        documents = groups[run_id]
        first = documents[0]
        metrics = image_metrics(args.capture_root / run_id)
        correct = sum(bool(document.get("correct")) for document in documents)
        print(
            f"| {run_id} | "
            f"{first.get('scenario_environment_profile', 'standard')} | "
            f"{float(first.get('scenario_light_intensity_multiplier', 1.0)):.2f} | "
            f"{len(documents)} | {correct} | {metrics['images']} | "
            f"{metrics['luma_mean']:.2f} | {metrics['dark_ratio']:.2%} | "
            f"{metrics['bright_ratio']:.2%} |"
        )


if __name__ == "__main__":
    main()
