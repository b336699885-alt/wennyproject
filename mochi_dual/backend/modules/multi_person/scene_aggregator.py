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
        interaction_id = event["person"].get("interaction_id", "")
        for key, other in self._pending.items():
            if other["virtual_day"] != event["virtual_day"]:
                continue
            if other["person"]["user_id"] == event["person"]["user_id"]:
                continue
            other_interaction_id = other["person"].get("interaction_id", "")
            if interaction_id or other_interaction_id:
                if not interaction_id or interaction_id != other_interaction_id:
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
        joint_action, joint_confidence = self._infer_joint_action(people, relations)
        if joint_action:
            joint_state = "interactive_handover"
        elif not relations["same_room"]:
            joint_state = "different_room"
        elif people[0]["action"] == people[1]["action"]:
            joint_state = "same_action_same_room"
        else:
            joint_state = "co_present_independent"
        hour = round((first["virtual_hour"] + second["virtual_hour"]) / 2.0, 4)
        source_ids = sorted(x for x in (first["episode_id"], second["episode_id"]) if x)
        interaction_ids = {p.get("interaction_id", "") for p in people
                           if p.get("interaction_id")}
        interaction_id = next(iter(interaction_ids)) if len(interaction_ids) == 1 else ""
        expected_actions = {p.get("ground_truth_joint_action", "") for p in people
                            if p.get("ground_truth_joint_action")}
        ground_truth_joint_action = (
            next(iter(expected_actions)) if len(expected_actions) == 1 else "")
        transfer_success = any(
            p.get("object_transfer_success", False) for p in people)
        interaction_candidate = bool(
            transfer_success or
            (relations["same_room"] and
             relations["euclidean_distance"] <= 2.0))
        transfer_evidence = next(({
            "object_id": p.get("object_id", ""),
            "owner_before": p.get("object_owner_before", ""),
            "owner_after": p.get("object_owner_after", ""),
            "transfer_success": bool(p.get("object_transfer_success", False)),
        } for p in people if p.get("object_transfer_success", False)), {
            "object_id": "", "owner_before": "", "owner_after": "",
            "transfer_success": False,
        })
        doc = {
            "scene_id": f"mochi-d{first['virtual_day']}-h{hour:.4f}-{uuid.uuid4().hex[:10]}",
            "source_episode_ids": source_ids,
            "virtual_day": first["virtual_day"], "virtual_hour": hour,
            "room": people[0]["room"] if relations["same_room"] else "multiple",
            "people": people, "relations": relations, "joint_state": joint_state,
            "joint_action": joint_action or "None",
            "joint_action_confidence": joint_confidence,
            "ground_truth_joint_action": ground_truth_joint_action,
            "interaction_id": interaction_id,
            "interaction_candidate": interaction_candidate,
            "object_transfer": transfer_evidence,
            "scene_summary": self._summary(people, relations, joint_action),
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
            "interaction_id": obs.get("interaction_id") or "",
            "interaction_phase": obs.get("interaction_phase") or "",
            "partner_user_id": obs.get("partner_user_id") or "",
            "ground_truth_joint_action": obs.get("ground_truth_joint_action") or "",
            "object_id": obs.get("object_id") or "",
            "object_owner_before": obs.get("object_owner_before") or "",
            "object_owner_after": obs.get("object_owner_after") or "",
            "object_transfer_success": bool(
                obs.get("object_transfer_success", False)),
            "hands_distance": self._number(obs.get("hands_distance", -1), -1.0),
            "hands_close": bool(obs.get("hands_close", False)),
        }

    @staticmethod
    def _infer_joint_action(people, relations):
        # A handover is defined by ownership of the same object changing from
        # one participant to the other. Facing and action labels are useful
        # descriptions, but they are not proof that a transfer happened.
        verified = [p for p in people
                    if p.get("object_transfer_success", False)]
        if not verified:
            return "", 0.0

        object_ids = {p.get("object_id", "") for p in verified
                      if p.get("object_id")}
        owners_before = {p.get("object_owner_before", "") for p in verified
                         if p.get("object_owner_before")}
        owners_after = {p.get("object_owner_after", "") for p in verified
                        if p.get("object_owner_after")}
        participant_ids = {p.get("user_id", "") for p in people}
        if (len(object_ids) != 1 or len(owners_before) != 1 or
                len(owners_after) != 1):
            return "", 0.0

        owner_before = next(iter(owners_before))
        owner_after = next(iter(owners_after))
        if (owner_before == owner_after or
                owner_before not in participant_ids or
                owner_after not in participant_ids):
            return "", 0.0

        return "HandOverObject", 1.0

    @staticmethod
    def _confidence(value):
        try:
            return float(value or 0.0)
        except (TypeError, ValueError):
            return 0.0

    @staticmethod
    def _number(value, default=0.0):
        try:
            return float(value)
        except (TypeError, ValueError):
            return float(default)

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
        hand_distances = [p["hands_distance"] for p in (p1, p2)
                          if p["hands_distance"] >= 0]
        return {"same_room": bool(p1["room"] and p1["room"] == p2["room"]),
                "same_zone": bool(p1["zone"] and p1["zone"] == p2["zone"]),
                "euclidean_distance": round(distance, 4), "facing": facing,
                "hands_distance": (round(min(hand_distances), 4)
                                   if hand_distances else -1.0),
                "hands_close": bool(p1["hands_close"] or p2["hands_close"]),
                "mom_facing_dad": facing.get("User_Mom", False),
                "dad_facing_mom": facing.get("User_Dad", False),
                "facing_each_other": p1_facing and p2_facing}

    def _faces(self, forward, target):
        fx, fz, tx, tz = forward["x"], forward["z"], target["x"], target["z"]
        fn, tn = math.hypot(fx, fz), math.hypot(tx, tz)
        return bool(fn >= 1e-6 and tn >= 1e-6 and
                    (fx * tx + fz * tz) / (fn * tn) >= self.facing_cosine_threshold)

    @staticmethod
    def _summary(people, relations, joint_action=""):
        a, b = people
        if joint_action:
            return (f"{a['user_id']} and {b['user_id']} perform "
                    f"{joint_action} in {a['room']}.")
        if relations["same_room"]:
            return f"{a['user_id']} is {a['action']} and {b['user_id']} is {b['action']} in {a['room']}."
        return f"{a['user_id']} is {a['action']} in {a['room']}; {b['user_id']} is {b['action']} in {b['room']}."
