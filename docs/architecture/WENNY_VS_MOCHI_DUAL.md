# WENNY vs. MOCHI_DUAL

MOCHI_DUAL is a separate extension tree. It reuses WENNY's individual HAR
pipeline and adds concurrent scheduling plus downstream scene aggregation; it
does not overwrite the baseline.

| Dimension | WENNY baseline | MOCHI_DUAL |
|---|---|---|
| User model | One evaluated user observation at a time; schedules include Mom and Dad but the baseline runner isolates the active user | Mom and Dad remain active and can execute grouped events concurrently |
| HAR | Semantic or VLM individual activity prediction | Same individual HAR path for each person |
| Schedule | Original seven-day WENNY weekday/weekend behavior design | Separate Mochi Mom/Dad weekday/weekend schedules in `ScheduleMode.MochiDualUser` |
| Backend port | 5000 | 5001 |
| Experiment database | WENNY experiment DB selected by lifecycle configuration | `robot_exp_mochi_multi` |
| Aggregation | None | Post-HAR `MultiPersonSceneAggregator` |
| Pairing | Not applicable | Different users, same virtual day, closest record within ±5 virtual minutes |
| Relation model | Individual spatial/zone context | `same_room`, `same_zone`, Euclidean distance, per-person/mutual facing |
| Joint state | Not applicable | Rule-based `different_room`, `same_action_same_room`, or `co_present_independent` |
| Interaction flag | Not applicable | `interaction_candidate = facing_each_other`; separate from joint state |
| Main API | `/predict`, `/scene`, `/dynamic_sync`, `/object_event`, `/track_position` | Same individual APIs on 5001 plus `/scene_multi_state` |
| Persistence | Experiment logs, observations, sequences, transitions, skills/proposals | Same individual stores plus `multi_scene_logs` |
| Experiment evidence | WENNY experiment/analysis outputs live with the baseline research line | `experiments/MOCHI_DUAL_001/` packages the available dual-person metrics, manifests and logs |

## Shared individual pipeline

```text
ExperimentRunner → UserEntity → StaticCameraManager
→ VirtualCameraBrain + SkeletonHelper/context
→ /predict → PerceptionEngine → individual prediction
```

MOCHI_DUAL preserves this chain. Its aggregation hook receives the completed
individual result and does not feed multi-person state back into the HAR model.

## Research interpretation

- WENNY asks whether multimodal semantic/VLM evidence can recognize an
  individual's ADL and support behavior learning/service.
- MOCHI_DUAL asks whether two independently recognized observations can be
  synchronized into a useful scene-level representation.
- MOCHI_DUAL v1 is not a shared multi-person LLM, identity-recognition model, or
  learned joint-action classifier.
- Direct numerical comparison must keep individual HAR metrics separate from
  scene-pairing and whole-scene exact-match metrics.

For detailed functions and modification entry points, see
[FUNCTION_TO_FILE_MAP.md](FUNCTION_TO_FILE_MAP.md).
