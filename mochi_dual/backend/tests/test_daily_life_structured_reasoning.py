import unittest

from modules.perception.perception_engine import PerceptionEngine


def classify(event, anchor, **payload):
    data = {"interaction_anchor": anchor, **payload}
    return PerceptionEngine._object_transition_action(
        event, zone_label="sink_Zone", coord_label="sink", payload=data)[0]


class DailyLifeStructuredReasoningTests(unittest.TestCase):
    def test_fridge_actions_use_door_state_and_bottle_transition(self):
        common = {
            "fridge_test_run_id": "fridge-observable-test",
            "fridge_door_blocked": False,
        }
        self.assertEqual(classify(
            "none", "FunctionalFridgeDoor",
            **common, fridge_door_target_angle=-75.0,
            fridge_door_achieved_angle=-75.0), "OpeningFridge")
        self.assertEqual(classify(
            "just picked up FunctionalBottle", "FunctionalBottle",
            **common, object_event_kind="pickup",
            object_event_object="FunctionalBottle",
            fridge_door_target_angle=-75.0,
            fridge_door_achieved_angle=-75.0), "TakingBottleFromFridge")
        self.assertEqual(classify(
            "holding FunctionalBottle", "FunctionalFridgeDoor",
            **common, fridge_door_target_angle=0.0,
            fridge_door_achieved_angle=0.0), "ClosingFridge")

    def test_blocked_fridge_door_is_not_claimed_as_complete(self):
        result = PerceptionEngine._object_transition_action(
            "none", payload={
                "interaction_anchor": "FunctionalFridgeDoor",
                "fridge_door_target_angle": -90.0,
                "fridge_door_achieved_angle": -24.0,
                "fridge_door_blocked": True,
            })
        self.assertIsNone(result)

    def test_atomic_object_event_beats_stale_held_plate(self):
        self.assertEqual(classify(
            "holding FunctionalDirtyPlate for 2 seconds",
            "Daily_SpongeRest", object_event_kind="pickup",
            object_event_object="FunctionalSponge"), "PickingUp")
        self.assertEqual(classify(
            "holding FunctionalDirtyPlate for 2 seconds",
            "Daily_SpongeRest", object_event_kind="putdown",
            object_event_object="FunctionalSponge"), "PuttingDown")

    def test_faucet_contact_overrides_held_plate(self):
        self.assertEqual(classify(
            "holding FunctionalDirtyPlate for 2 seconds",
            "Daily_FaucetHandle"), "Opening")

    def test_plate_at_sink_is_cleaning_not_meal_carry(self):
        self.assertEqual(classify(
            "holding FunctionalDirtyPlate for 2 seconds",
            "Daily_SinkHandContact"), "Cleaning")
        self.assertEqual(classify(
            "holding FunctionalDirtyPlate for 2 seconds",
            "Daily_DirtyPlateInSink"), "Cleaning")

    def test_close_empty_hands_at_sink_is_cleaning(self):
        self.assertEqual(classify(
            "none", "", hands_distance_self=0.08), "Cleaning")

    def test_sponge_contact_and_dishrack_putdown(self):
        self.assertEqual(classify(
            "just picked up FunctionalSponge",
            "Daily_SpongeRest"), "PickingUp")
        self.assertEqual(classify(
            "just put down FunctionalDirtyPlate",
            "Daily_DishRackSurface"), "PuttingDown")

    def test_cutting_and_drinking_use_observable_state(self):
        self.assertEqual(classify(
            "holding FunctionalKnife for 2 seconds",
            "Daily_CuttingBoard"), "Cooking")
        self.assertEqual(classify(
            "holding FunctionalTeaCup for 2 seconds", "",
            hand_to_head=0.20, left_hand_to_head=0.80), "Drinking")


if __name__ == "__main__":
    unittest.main()
