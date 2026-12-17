# MOCHI HandOverObject Experiment

## Research question

Can explicit partner geometry and object-transfer cues improve recognition of a
two-person handover in a smart-home scene without changing the original
MOCHI_DUAL baseline schedule?

## Isolation from the baseline

- Original mode: `MochiDualUser`
- New mode: `MochiHandover`
- Database: `robot_exp_mochi_handover`
- Individual log collection: `experiment_logs_handover_semantic`
- Multi-person collection: `multi_scene_logs`

The new individual labels are `GivingObject` and `ReceivingObject`. They are
removed from the candidate set unless the Unity request contains an
`interaction_id`, so ordinary MOCHI/WENNY runs keep their original candidate
labels.

## Unity trial

Use `Mochi > Run Handover Interaction`.

The experiment runs one trial on each of seven virtual days by default. Mom and
Dad alternate giver/receiver roles. Existing drink and dining spots are reused,
so no new scene references are required. The sequence is:

1. Both users walk to nearby spots.
2. Both users face each other.
3. The giver displays a drink object.
4. The giver uses the existing `PuttingDown` animation while labelled
   `GivingObject`.
5. The receiver uses the existing `PickingUp` animation while labelled
   `ReceivingObject`.
6. The displayed object moves from giver to receiver.
7. Both users return to their standing spots.

Each capture includes partner distance and facing observations. It also carries
`expected_joint_action=HandOverObject` only as evaluation ground truth; the
individual classifier prompt does not receive that field.

## Multi-person inference rule

The aggregator predicts `HandOverObject` when:

- both people are in the same room;
- their distance is at most 1.75 metres;
- they face each other; and
- one predicted individual action is `GivingObject` and the other is
  `ReceivingObject`.

An active held object raises the rule confidence. A matching `interaction_id`
is used for correct cross-person pairing and raises confidence, but does not
replace the predicted role actions.

## Metrics

From `mochi_dual/backend`, run:

```powershell
python analysis/handover_metrics.py `
  --out ..\..\experiments\MOCHI_HANDOVER_001\metrics
```

The exporter writes:

- `HANDOVER_METRICS.json`
- `HANDOVER_SCENES.csv`

Report individual role accuracy, joint-action accuracy, and pairing coverage.
