#!/usr/bin/env python3
"""Backfill only scene pairs missed before the confidence-normalization hotfix."""
import datetime
from pymongo import MongoClient
from modules.multi_person.scene_aggregator import MultiPersonSceneAggregator

DB = "robot_exp_mochi_multi"
COL = "experiment_logs_mochi_multi_semantic"

def main():
    db = MongoClient()[DB]
    existing = {x for s in db.multi_scene_logs.find({}, {"source_episode_ids": 1})
                for x in s.get("source_episode_ids", [])}
    rows = list(db[COL].find({"user": {"$in": ["User_Mom", "User_Dad"]}}, {"_id": 0}))
    rows.sort(key=lambda r: (r.get("virtual_day", 0), r.get("virtual_hour", -1), r.get("timestamp")))
    agg = MultiPersonSceneAggregator(db, 5)
    inserted = 0
    for r in rows:
        episode = r.get("episode_id", "")
        if episode in existing:
            continue
        scene = agg.ingest({
            "episode_id": episode, "user_id": r.get("user"),
            "action": r.get("spatial_action"), "confidence": r.get("vlm_confidence", 0),
            "virtual_day": r.get("virtual_day"), "virtual_hour": r.get("virtual_hour"),
            "timestamp": r.get("timestamp") or datetime.datetime.now(datetime.timezone.utc),
            "room": r.get("room_name", ""), "zone": r.get("zone_label", ""),
            "position": r.get("user_pos") or {}, "forward": {},
            "held_object": r.get("held_event", "none"),
            "ground_truth_action": r.get("ground_truth", ""),
        })
        if scene:
            db.multi_scene_logs.update_one(
                {"scene_id": scene["scene_id"]},
                {"$set": {"relations.facing_data_available": False,
                          "relations.facing_unavailable_reason": "capture-time forward was not persisted before hotfix",
                          "backfilled_after_confidence_hotfix": True}})
            inserted += 1
    print({"inserted": inserted, "total_scenes": db.multi_scene_logs.count_documents({})})

if __name__ == "__main__": main()
