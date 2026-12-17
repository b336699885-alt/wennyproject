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


def person(user, hour, action, room, zone, pos, forward, episode,
           interaction_id="", held_object=None, expected_joint_action="",
           object_id="", owner_before="", owner_after="",
           transfer_success=False, hands_distance=-1, hands_close=False):
    return {"episode_id": episode, "user_id": user, "virtual_day": 1,
            "virtual_hour": hour, "action": action, "confidence": 0.8,
            "room": room, "zone": zone, "position": pos, "forward": forward,
            "held_object": held_object if held_object is not None else
                           ("book" if user == "User_Mom" else "phone"),
            "interaction_id": interaction_id,
            "ground_truth_joint_action": expected_joint_action,
            "object_id": object_id,
            "object_owner_before": owner_before,
            "object_owner_after": owner_after,
            "object_transfer_success": transfer_success,
            "hands_distance": hands_distance,
            "hands_close": hands_close}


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

    def test_detects_verified_handover_without_requiring_facing(self):
        interaction_id = "handover-d1-t1"
        transfer = {
            "object_id": "cup-handover-d1-t1",
            "owner_before": "User_Mom",
            "owner_after": "User_Dad",
            "transfer_success": True,
        }
        self.agg.ingest(person(
            "User_Mom", 16.5, "GivingObject", "Kitchen", "table_Zone",
            {"x": 0, "z": 0}, {"x": 0, "z": 1}, "mom-h1",
            interaction_id=interaction_id, held_object="none",
            expected_joint_action="HandOverObject",
            hands_distance=0.12, hands_close=True, **transfer))
        scene = self.agg.ingest(person(
            "User_Dad", 16.5, "ReceivingObject", "Kitchen", "table_Zone",
            {"x": 1, "z": 0}, {"x": 0, "z": 1}, "dad-h1",
            interaction_id=interaction_id, held_object="cup",
            expected_joint_action="HandOverObject",
            hands_distance=0.12, hands_close=True, **transfer))

        self.assertEqual(scene["joint_state"], "interactive_handover")
        self.assertEqual(scene["joint_action"], "HandOverObject")
        self.assertEqual(scene["ground_truth_joint_action"], "HandOverObject")
        self.assertEqual(scene["interaction_id"], interaction_id)
        self.assertEqual(scene["joint_action_confidence"], 1.0)
        self.assertTrue(scene["interaction_candidate"])
        self.assertFalse(scene["relations"]["facing_each_other"])
        self.assertTrue(scene["relations"]["hands_close"])
        self.assertEqual(scene["relations"]["hands_distance"], 0.12)
        self.assertEqual(scene["object_transfer"]["owner_before"], "User_Mom")
        self.assertEqual(scene["object_transfer"]["owner_after"], "User_Dad")

    def test_role_actions_without_ownership_change_are_not_handover(self):
        interaction_id = "handover-no-transfer"
        self.agg.ingest(person(
            "User_Mom", 16.5, "GivingObject", "Kitchen", "table_Zone",
            {"x": 0, "z": 0}, {"x": 1, "z": 0}, "mom-h0",
            interaction_id=interaction_id, held_object="cup"))
        scene = self.agg.ingest(person(
            "User_Dad", 16.5, "ReceivingObject", "Kitchen", "table_Zone",
            {"x": 1, "z": 0}, {"x": -1, "z": 0}, "dad-h0",
            interaction_id=interaction_id, held_object="none"))
        self.assertEqual(scene["joint_action"], "None")
        self.assertEqual(scene["joint_state"], "co_present_independent")

    def test_interaction_ids_prevent_cross_trial_pairing(self):
        self.agg.ingest(person(
            "User_Mom", 16.5, "GivingObject", "Kitchen", "table_Zone",
            {"x": 0, "z": 0}, {"x": 1, "z": 0}, "mom-h2",
            interaction_id="trial-a", held_object="cup"))
        self.assertIsNone(self.agg.ingest(person(
            "User_Dad", 16.5, "ReceivingObject", "Kitchen", "table_Zone",
            {"x": 1, "z": 0}, {"x": -1, "z": 0}, "dad-h2",
            interaction_id="trial-b", held_object="none")))
        scene = self.agg.ingest(person(
            "User_Dad", 16.5, "ReceivingObject", "Kitchen", "table_Zone",
            {"x": 1, "z": 0}, {"x": -1, "z": 0}, "dad-h3",
            interaction_id="trial-a", held_object="none"))
        self.assertEqual(scene["interaction_id"], "trial-a")

    def test_close_facing_people_are_not_handover_without_role_actions(self):
        self.agg.ingest(person(
            "User_Mom", 20, "Watching", "LivingRoom", "sofa_Zone",
            {"x": 0, "z": 0}, {"x": 1, "z": 0}, "mom-h4"))
        scene = self.agg.ingest(person(
            "User_Dad", 20, "Reading", "LivingRoom", "sofa_Zone",
            {"x": 1, "z": 0}, {"x": -1, "z": 0}, "dad-h4"))
        self.assertEqual(scene["joint_action"], "None")
        self.assertEqual(scene["joint_state"], "co_present_independent")

    def test_close_hands_are_supporting_context_not_transfer_proof(self):
        self.agg.ingest(person(
            "User_Mom", 18, "GivingObject", "Kitchen", "table_Zone",
            {"x": 0, "z": 0}, {"x": 0, "z": 1}, "mom-h5",
            interaction_id="hands-only", hands_distance=0.08,
            hands_close=True))
        scene = self.agg.ingest(person(
            "User_Dad", 18, "ReceivingObject", "Kitchen", "table_Zone",
            {"x": 1, "z": 0}, {"x": 0, "z": 1}, "dad-h5",
            interaction_id="hands-only", hands_distance=0.08,
            hands_close=True))
        self.assertTrue(scene["relations"]["hands_close"])
        self.assertEqual(scene["joint_action"], "None")


if __name__ == "__main__":
    unittest.main()
