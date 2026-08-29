import unittest

from modules.multi_person.scene_aggregator import MultiPersonSceneAggregator


class FakeCollection:
    def __init__(self):
        self.docs = []

    def update_one(self, query, update, upsert=False):
        if not any(all(doc.get(k) == v for k, v in query.items()) for doc in self.docs):
            self.docs.append(update["$setOnInsert"])

    def find_one(self, query, projection=None, sort=None):
        return self.docs[-1] if self.docs else None


class FakeDB:
    def __init__(self):
        self.multi_scene_logs = FakeCollection()


def person(user, hour, action, room, zone, pos, forward, episode):
    return {"episode_id": episode, "user_id": user, "virtual_day": 1,
            "virtual_hour": hour, "action": action, "confidence": 0.8,
            "room": room, "zone": zone, "position": pos, "forward": forward,
            "held_object": "book" if user == "User_Mom" else "phone"}


class AggregatorTests(unittest.TestCase):
    def setUp(self):
        self.db = FakeDB()
        self.agg = MultiPersonSceneAggregator(self.db, time_window_minutes=5)

    def test_pairs_within_window_and_preserves_identity(self):
        self.assertIsNone(self.agg.ingest(person(
            "User_Mom", 10.0, "Reading", "LivingRoom", "sofa_Zone",
            {"x": 0, "y": 0, "z": 0}, {"x": 1, "y": 0, "z": 0}, "mom-1")))
        scene = self.agg.ingest(person(
            "User_Dad", 10.05, "UsingPhone", "LivingRoom", "sofa_Zone",
            {"x": 2, "y": 0, "z": 0}, {"x": -1, "y": 0, "z": 0}, "dad-1"))
        self.assertEqual(scene["joint_state"], "co_present_independent")
        self.assertTrue(scene["relations"]["same_room"])
        self.assertTrue(scene["relations"]["same_zone"])
        self.assertEqual(scene["relations"]["euclidean_distance"], 2.0)
        self.assertTrue(scene["relations"]["facing_each_other"])
        cues = {p["user_id"]: p for p in scene["people"]}
        self.assertEqual(cues["User_Mom"]["held_object"], "book")
        self.assertEqual(cues["User_Dad"]["held_object"], "phone")

    def test_does_not_pair_outside_window(self):
        self.agg.ingest(person("User_Mom", 8.0, "Cleaning", "Kitchen", "sink_Zone",
                               {"x": 0, "z": 0}, {"x": 1, "z": 0}, "mom-2"))
        self.assertIsNone(self.agg.ingest(person(
            "User_Dad", 8.5, "Typing", "DadRoom", "monitor_Zone",
            {"x": 3, "z": 0}, {"x": -1, "z": 0}, "dad-2")))

    def test_same_action_same_room(self):
        self.agg.ingest(person("User_Mom", 20, "Watching", "LivingRoom", "tv_Zone",
                               {"x": 0, "z": 0}, {"x": 0, "z": 1}, "mom-3"))
        scene = self.agg.ingest(person("User_Dad", 20, "Watching", "LivingRoom", "sofa_Zone",
                                       {"x": 0, "z": 2}, {"x": 0, "z": 1}, "dad-3"))
        self.assertEqual(scene["joint_state"], "same_action_same_room")

    def test_different_room(self):
        self.agg.ingest(person("User_Mom", 7, "Opening", "Kitchen", "refrigerator_Zone",
                               {"x": 5, "z": 7}, {"x": 0, "z": -1}, "mom-4"))
        scene = self.agg.ingest(person("User_Dad", 7, "Typing", "DadRoom", "monitor_Zone",
                                       {"x": 0, "z": 0}, {"x": 0, "z": 1}, "dad-4"))
        self.assertEqual(scene["joint_state"], "different_room")

    def test_unknown_confidence_is_preserved_as_zero_not_an_exception(self):
        mom = person("User_Mom", 12, "Eating", "DiningRoom", "table_Zone",
                     {"x": 0, "z": 0}, {"x": 1, "z": 0}, "mom-5")
        dad = person("User_Dad", 12, "Eating", "DiningRoom", "table_Zone",
                     {"x": 1, "z": 0}, {"x": -1, "z": 0}, "dad-5")
        mom["confidence"] = "unknown"
        self.agg.ingest(mom)
        scene = self.agg.ingest(dad)
        cues = {p["user_id"]: p for p in scene["people"]}
        self.assertEqual(cues["User_Mom"]["confidence"], 0.0)


if __name__ == "__main__":
    unittest.main()
