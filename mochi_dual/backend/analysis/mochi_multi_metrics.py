#!/usr/bin/env python3
"""Deterministically export MOCHI_DUAL_001 individual and scene metrics."""
import argparse, csv, json
from pathlib import Path
from pymongo import MongoClient

USERS = ("User_Mom", "User_Dad")

def norm(value):
    return str(value or "").replace(" ", "").replace("_", "").lower()

def accuracy(rows):
    valid = [r for r in rows if r.get("ground_truth")]
    correct = sum(norm(r.get("ground_truth")) == norm(r.get("spatial_action")) for r in valid)
    return {"correct": correct, "total": len(valid),
            "accuracy_percent": round(100 * correct / len(valid), 4) if valid else None}

def main():
    p = argparse.ArgumentParser()
    p.add_argument("--db", default="robot_exp_mochi_multi")
    p.add_argument("--suffix", default="_mochi_multi_semantic")
    p.add_argument("--out", required=True)
    p.add_argument("--expected-overlaps", type=int, default=35)
    a = p.parse_args(); out = Path(a.out); out.mkdir(parents=True, exist_ok=True)
    db = MongoClient("mongodb://localhost:27017/")[a.db]
    rows = list(db[f"experiment_logs{a.suffix}"].find({}, {"_id": 0}))
    scenes = list(db.multi_scene_logs.find({}, {"_id": 0}))
    per_user = {u: accuracy([r for r in rows if r.get("user") == u]) for u in USERS}
    combined = accuracy([r for r in rows if r.get("user") in USERS])
    exact = sum(all(norm(x.get("action")) == norm(x.get("ground_truth_action"))
                    for x in s.get("people", [])) and len(s.get("people", [])) == 2
                for s in scenes)
    metrics = {"experiment_id": "MOCHI_DUAL_001", "database": a.db,
      "collection": f"experiment_logs{a.suffix}", "mom_har": per_user["User_Mom"],
      "dad_har": per_user["User_Dad"], "combined_individual_har": combined,
      "scene_pairing_coverage": {"paired_scenes": len(scenes),
        "expected_overlap_windows": a.expected_overlaps,
        "percent": round(100 * len(scenes) / a.expected_overlaps, 4) if a.expected_overlaps else None},
      "whole_scene_exact_match": {"correct": exact, "total": len(scenes),
        "accuracy_percent": round(100 * exact / len(scenes), 4) if scenes else None},
      "identity_assignment_accuracy": "N/A",
      "identity_assignment_note": "No independent annotated cue-to-person ground truth."}
    (out / "METRICS.json").write_text(json.dumps(metrics, indent=2, default=str) + "\n")
    with (out / "INDIVIDUAL_PREDICTIONS.csv").open("w", newline="") as f:
        fields = ["episode_id","user","virtual_day","virtual_hour","ground_truth","spatial_action","correct","room","zone_label"]
        w=csv.DictWriter(f, fields); w.writeheader()
        for r in rows:
            w.writerow({k: (norm(r.get("ground_truth")) == norm(r.get("spatial_action")) if k=="correct" else r.get(k,"")) for k in fields})
    with (out / "SCENE_AGGREGATION.jsonl").open("w") as f:
        for s in scenes: f.write(json.dumps(s, default=str) + "\n")
    print(json.dumps(metrics, indent=2))

if __name__ == "__main__": main()
