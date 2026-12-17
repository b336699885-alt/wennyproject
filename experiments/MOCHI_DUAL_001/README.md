# MOCHI_DUAL_001 Evidence

Status: **COMPLETE_WITH_LIMITATION**

This directory is a byte-preserving copy of the available evidence generated
under `/home/mochi/pros/MOCHI_MULTI_PERSON_001`. It does not contain regenerated
or edited predictions.

## Independently rechecked results

| Metric | Result |
|---|---:|
| Mom HAR | 51 / 56 = 91.07% |
| Dad HAR | 54 / 56 = 96.43% |
| Combined individual HAR | 105 / 112 = 93.75% |
| Scene pairing | 35 / 35 = 100% |
| Whole-scene exact match | 32 / 35 = 91.43%  |

The individual figures were recomputed from the 112 rows in
`metrics/INDIVIDUAL_PREDICTIONS.csv`. Scene counts and exact match were
recomputed from the 35 unique source pairs in
`logs/SCENE_AGGREGATION.jsonl`; a scene is exact only when every person's
predicted `action` equals that person's `ground_truth_action`.

## Known limitations

- 8 / 35 pre-hotfix scenes were reconstructed from preserved individual HAR
  records and carry `relations.facing_data_available=false`; capture-time
  forward was unavailable for those scenes.
- BPA observation learning contains 27 post-hotfix records according to the
  completed experiment validation log; the package does not claim this as a
  full-run BPA baseline.
- Identity ground truth: N/A. There is no independent annotated
  cue-to-person identity ground truth.
- `joint_state` is a rule-based scene state, not full joint-action recognition.

## Evidence index

- `metrics/METRICS.json`: recorded metric summary.
- `metrics/INDIVIDUAL_PREDICTIONS.csv`: 112 raw individual evaluation rows.
- `logs/SCENE_AGGREGATION.jsonl`: 35 paired scene records.
- `logs/COMMAND_HISTORY.md`: execution and validation history.
- `manifests/MANIFEST.json` and `MANIFEST.md`: original evidence inventory.
- `manifests/FILES_CHANGED.md`: recorded MOCHI source changes.
- `manifests/CODE_MAP.md`: experiment source map.
