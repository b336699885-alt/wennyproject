import datetime
import math
import threading
import uuid


class MultiPersonSceneAggregator:
    """Pairs individual HAR outputs without changing the individual HAR path."""

    def __init__(self, db, time_window_minutes=5, facing_cosine_threshold=0.55):
        self.db = db
        self.time_window_minutes = float(time_window_minutes)
        self.facing_cosine_threshold = float(facing_cosine_threshold)
        self._pending = {}
        self._lock = threading.Lock()

    @property
    def window_hours(self):
        return self.time_window_minutes / 60.0

    def switch_db(self, db):
        with self._lock:
            self.db = db
            self._pending.clear()

    def ingest(self, observation):
        person = self._normalize_person(observation)
        day = int(observation.get("virtual_day", 1))
        hour = float(observation.get("virtual_hour", -1))
        if not person["user_id"] or hour < 0:
            return None
        event = {"episode_id": observation.get("episode_id", ""),
                 "virtual_day": day, "virtual_hour": hour,
                 "timestamp": observation.get("timestamp") or datetime.datetime.utcnow(),
                 "person": person}
        with self._lock:
            self._discard_stale(day, hour)
            key, match = self._find_match(event)
            if match is None:
                pending_id = observation.get("episode_id") or uuid.uuid4().hex
                self._pending[(day, person["user_id"], pending_id)] = event
                return None
            self._pending.pop(key, None)
            return self._build_and_store(match, event)

    def latest(self, virtual_day=None, virtual_hour=None):
        query = {}
        if virtual_day is not None:
            query["virtual_day"] = int(virtual_day)
        if virtual_hour is not None:
            h = float(virtual_hour)
            query["virtual_hour"] = {"$gte": h - self.window_hours,
                                     "$lte": h + self.window_hours}
        return self.db.multi_scene_logs.find_one(query, {"_id": 0}, sort=[("created_at", -1)])

    def _find_match(self, event):
        best_key = best = None
        best_delta = float("inf")
        for key, other in self._pending.items():
            if other["virtual_day"] != event["virtual_day"]:
                continue
            if other["person"]["user_id"] == event["person"]["user_id"]:
                continue
            delta = abs(other["virtual_hour"] - event["virtual_hour"])
            if delta <= self.window_hours and delta < best_delta:
                best_key, best, best_delta = key, other, delta
        return best_key, best

    def _discard_stale(self, day, hour):
        stale = [key for key, value in self._pending.items()
                 if value["virtual_day"] < day or
                 (value["virtual_day"] == day and
                  value["virtual_hour"] < hour - self.window_hours)]
        for key in stale:
            self._pending.pop(key, None)

    def _build_and_store(self, first, second):
        people = sorted([first["person"], second["person"]], key=lambda p: p["user_id"])
        relations = self._relations(people[0], people[1])
        if not relations["same_room"]:
            joint_state = "different_room"
        elif people[0]["action"] == people[1]["action"]:
            joint_state = "same_action_same_room"
        else:
            joint_state = "co_present_independent"
        hour = round((first["virtual_hour"] + second["virtual_hour"]) / 2.0, 4)
        source_ids = sorted(x for x in (first["episode_id"], second["episode_id"]) if x)
        doc = {
            "scene_id": f"mochi-d{first['virtual_day']}-h{hour:.4f}-{uuid.uuid4().hex[:10]}",
            "source_episode_ids": source_ids,
            "virtual_day": first["virtual_day"], "virtual_hour": hour,
            "room": people[0]["room"] if relations["same_room"] else "multiple",
            "people": people, "relations": relations, "joint_state": joint_state,
            "interaction_candidate": relations["facing_each_other"],
            "scene_summary": self._summary(people, relations),
            "created_at": datetime.datetime.utcnow(),
        }
        self.db.multi_scene_logs.update_one(
            {"source_episode_ids": source_ids}, {"$setOnInsert": doc}, upsert=True)
        return doc

    def _normalize_person(self, obs):
        return {
            "user_id": obs.get("user_id") or obs.get("user") or obs.get("userID") or "",
            "action": obs.get("action") or obs.get("spatial_action") or "Unknown",
            "confidence": self._confidence(obs.get("confidence", 0.0)),
            "room": obs.get("room") or obs.get("room_name") or "",
            "zone": obs.get("zone") or obs.get("zone_label") or "",
            "position": self._vector(obs.get("position") or obs.get("user_pos") or {}),
            "forward": self._vector(obs.get("forward") or obs.get("user_forward") or {}),
            "held_object": obs.get("held_object") or obs.get("held_event") or "none",
            "ground_truth_action": obs.get("ground_truth_action") or "",
        }

    @staticmethod
    def _confidence(value):
        try:
            return float(value or 0.0)
        except (TypeError, ValueError):
            return 0.0

    @staticmethod
    def _vector(value):
        if isinstance(value, (list, tuple)):
            return {"x": float(value[0]) if len(value) else 0.0,
                    "y": float(value[1]) if len(value) > 2 else 0.0,
                    "z": float(value[2] if len(value) > 2 else value[1]) if len(value) > 1 else 0.0}
        return {"x": float(value.get("x", 0.0)), "y": float(value.get("y", 0.0)),
                "z": float(value.get("z", 0.0))}

    def _relations(self, p1, p2):
        delta = {axis: p2["position"][axis] - p1["position"][axis]
                 for axis in ("x", "y", "z")}
        distance = math.sqrt(sum(v * v for v in delta.values()))
        p1_facing = self._faces(p1["forward"], delta)
        p2_facing = self._faces(p2["forward"], {k: -v for k, v in delta.items()})
        facing = {p1["user_id"]: p1_facing, p2["user_id"]: p2_facing}
        return {"same_room": bool(p1["room"] and p1["room"] == p2["room"]),
                "same_zone": bool(p1["zone"] and p1["zone"] == p2["zone"]),
                "euclidean_distance": round(distance, 4), "facing": facing,
                "mom_facing_dad": facing.get("User_Mom", False),
                "dad_facing_mom": facing.get("User_Dad", False),
                "facing_each_other": p1_facing and p2_facing}

    def _faces(self, forward, target):
        fx, fz, tx, tz = forward["x"], forward["z"], target["x"], target["z"]
        fn, tn = math.hypot(fx, fz), math.hypot(tx, tz)
        return bool(fn >= 1e-6 and tn >= 1e-6 and
                    (fx * tx + fz * tz) / (fn * tn) >= self.facing_cosine_threshold)

    @staticmethod
    def _summary(people, relations):
        a, b = people
        if relations["same_room"]:
            return f"{a['user_id']} is {a['action']} and {b['user_id']} is {b['action']} in {a['room']}."
        return f"{a['user_id']} is {a['action']} in {a['room']}; {b['user_id']} is {b['action']} in {b['room']}."
