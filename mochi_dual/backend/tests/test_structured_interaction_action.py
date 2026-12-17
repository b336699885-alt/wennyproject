import datetime
import unittest
from types import SimpleNamespace

from modules.perception.perception_engine import (
    ACTION_TO_RELATION,
    BEHAVIOR_LABELS,
    PerceptionEngine,
)
from modules.perception.scene_engine import SceneEngine


class StructuredInteractionActionTests(unittest.TestCase):
    FUNCTIONAL_HOME_ACTIONS = {
        "OpeningFridge", "TakingBottleFromFridge", "ClosingFridge",
        "CarryingBottle", "PreparingCup", "PouringWater", "PuttingBottleDown",
    }

    FUNCTIONAL_DINING_ACTIONS = {
        "TakingMealFromCounter", "CarryingMeal", "PlacingMealOnTable",
        "SittingAtDiningTable", "EatingMeal", "StandingFromDiningTable",
        "ClearingTable", "PuttingDishInSink",
    }

    def test_functional_surfaces_are_forced_zone_anchors(self):
        self.assertTrue(SceneEngine._is_primary_anchor_label("Dining Table"))
        self.assertTrue(SceneEngine._is_primary_anchor_label("table2"))
        self.assertTrue(SceneEngine._is_primary_anchor_label("Kitchen Sink"))
        self.assertFalse(SceneEngine._is_primary_anchor_label("chair3"))

    def payload(self, **overrides):
        data = {
            "interaction_id": "daily-handover-d1-t1",
            "expected_joint_action": "HandOverObject",
            "interaction_phase": "contact",
            "partner_user_id": "User_Dad",
            "object_id": "cup-daily-handover-d1-t1",
            "object_owner_before": "User_Mom",
            "object_owner_after": "",
            "object_transfer_success": False,
            "hands_close": True,
        }
        data.update(overrides)
        return data

    def test_pickup_uses_tracked_initial_owner(self):
        result = PerceptionEngine._structured_interaction_action(
            self.payload(interaction_phase="pickup", hands_close=False),
            "User_Mom")
        self.assertEqual(result[0], "PickingUp")

    def test_contact_source_is_giving(self):
        result = PerceptionEngine._structured_interaction_action(
            self.payload(), "User_Mom")
        self.assertEqual(result[0], "GivingObject")

    def test_contact_destination_is_receiving(self):
        result = PerceptionEngine._structured_interaction_action(
            self.payload(
                partner_user_id="User_Mom", object_id="",
                object_owner_before="", object_owner_after=""),
            "User_Dad")
        self.assertEqual(result[0], "ReceivingObject")

    def test_contact_without_close_hands_is_not_role_proof(self):
        result = PerceptionEngine._structured_interaction_action(
            self.payload(hands_close=False), "User_Mom")
        self.assertIsNone(result)

    def test_verified_transfer_assigns_both_roles(self):
        transferred = self.payload(
            interaction_phase="post_transfer",
            object_owner_after="User_Dad",
            object_transfer_success=True)
        self.assertEqual(
            PerceptionEngine._structured_interaction_action(
                transferred, "User_Mom")[0],
            "GivingObject")
        self.assertEqual(
            PerceptionEngine._structured_interaction_action(
                transferred, "User_Dad")[0],
            "ReceivingObject")

    def test_drink_phase_returns_to_normal_har(self):
        result = PerceptionEngine._structured_interaction_action(
            self.payload(
                interaction_phase="drink",
                object_owner_after="User_Dad",
                object_transfer_success=True),
            "User_Dad")
        self.assertIsNone(result)

    def test_putdown_requires_verified_destination_owner(self):
        result = PerceptionEngine._structured_interaction_action(
            self.payload(
                interaction_phase="putdown",
                object_owner_after="User_Dad",
                object_transfer_success=True),
            "User_Dad")
        self.assertEqual(result[0], "PuttingDown")

    def test_recent_real_putdown_event_is_deterministic(self):
        result = PerceptionEngine._object_transition_action(
            "just put down water")
        self.assertEqual(result[0], "PuttingDown")

    def test_holding_event_is_not_a_putdown(self):
        result = PerceptionEngine._object_transition_action(
            "has been holding water for a while")
        self.assertIsNone(result)

    def test_meal_transition_rules_use_observable_context(self):
        standing = {"knee_hip_ratio": 0.48, "hand_to_head": 0.46,
                    "left_hand_to_head": 0.46}
        seated = {"knee_hip_ratio": 0.82, "hand_to_head": 0.60,
                  "left_hand_to_head": 0.59}
        eating = {"knee_hip_ratio": 0.75, "hand_to_head": 0.21,
                  "left_hand_to_head": 0.32}

        cases = [
            ("just picked up bowl", "sink_Zone", "sink",
             {"x": 5.05, "y": 0.0, "z": 4.92}, standing,
             "TakingMealFromCounter"),
            ("holding bowl for 3 seconds", "refrigerator_Zone", "stove",
             {"x": 3.92, "y": 0.0, "z": 5.65}, standing,
             "CarryingMeal"),
            ("just put down bowl", "refrigerator_Zone", "chair3",
             {"x": 2.67, "y": 0.0, "z": 6.83}, standing,
             "PlacingMealOnTable"),
            ("just put down bowl", "refrigerator_Zone", "chair3",
             {"x": 2.04, "y": 0.19, "z": 6.93}, seated,
             "SittingAtDiningTable"),
            ("just picked up bowl", "refrigerator_Zone", "chair3",
             {"x": 2.04, "y": 0.19, "z": 6.93}, eating,
             "EatingMeal"),
            ("just put down bowl", "refrigerator_Zone", "chair3",
             {"x": 2.04, "y": 0.19, "z": 6.93}, standing,
             "StandingFromDiningTable"),
            ("just picked up bowl", "refrigerator_Zone", "table2",
             {"x": 2.04, "y": 0.0, "z": 6.93}, standing,
             "ClearingTable"),
            ("just put down bowl", "sink_Zone", "sink",
             {"x": 5.05, "y": 0.0, "z": 5.18}, standing,
             "PuttingDishInSink"),
        ]
        for event, zone, coord, position, payload, expected in cases:
            with self.subTest(expected=expected):
                result = PerceptionEngine._object_transition_action(
                    event, zone, coord, position, payload)
                self.assertEqual(result[0], expected)

    def test_camera_sync_window_treats_near_future_putdown_as_current(self):
        capture = datetime.datetime(2026, 11, 18, 15, 3, 4, 845000)
        event = {
            "object": "water",
            "pickup_time": capture - datetime.timedelta(seconds=12),
            "putdown_time": capture + datetime.timedelta(seconds=0.357),
            "transfer_from": "User_Mom",
        }

        class Events:
            def find_one(self, *args, **kwargs):
                return event

        engine = object.__new__(PerceptionEngine)
        engine.db = SimpleNamespace(object_events=Events())
        held, _ = engine._get_held_object_from_scene(
            "User_Dad", t_capture=capture)
        self.assertEqual(held, "just put down water")

    def test_transfer_to_close_is_not_a_putdown_action(self):
        capture = datetime.datetime(2026, 11, 18, 15, 2, 53)
        event = {
            "object": "water",
            "pickup_time": capture - datetime.timedelta(seconds=4),
            "putdown_time": capture + datetime.timedelta(seconds=0.2),
            "transfer_to": "User_Dad",
        }

        class Events:
            def find_one(self, *args, **kwargs):
                return event

        engine = object.__new__(PerceptionEngine)
        engine.db = SimpleNamespace(object_events=Events())
        held, _ = engine._get_held_object_from_scene(
            "User_Mom", t_capture=capture)
        self.assertTrue(held.startswith("holding water"))

    def test_functional_home_actions_are_registered(self):
        self.assertTrue(self.FUNCTIONAL_HOME_ACTIONS.issubset(
            set(BEHAVIOR_LABELS)))

    def test_functional_home_actions_have_scene_relations(self):
        for action in self.FUNCTIONAL_HOME_ACTIONS:
            self.assertIn(action, ACTION_TO_RELATION)

    def test_functional_dining_actions_are_registered(self):
        self.assertTrue(self.FUNCTIONAL_DINING_ACTIONS.issubset(
            set(BEHAVIOR_LABELS)))

    def test_functional_dining_actions_have_scene_relations(self):
        for action in self.FUNCTIONAL_DINING_ACTIONS:
            self.assertIn(action, ACTION_TO_RELATION)


if __name__ == "__main__":
    unittest.main()
