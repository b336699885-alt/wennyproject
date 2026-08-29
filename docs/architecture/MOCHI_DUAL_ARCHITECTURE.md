# MOCHI_DUAL Architecture

## Purpose

MOCHI_DUAL extends WENNY with concurrent Mom/Dad schedules and a downstream
multi-person scene representation while preserving each person's individual
HAR path.

## Core flow

```text
Mom Individual HAR ─┐
                    │
                    ├→ MultiPersonSceneAggregator.ingest()
                    │
Dad Individual HAR ─┘
                    ↓
              same virtual day
       time difference <= 5 virtual min
                    ↓
                 people[]
                 relations
                 joint_state
                    ↓
             multi_scene_logs
                    ↓
          GET /scene_multi_state
```

**MOCHI_DUAL v1 does not put Mom and Dad together into one LLM prompt.** It is:

```text
Individual HAR
    ↓
Downstream Scene Aggregation
```

## Dual schedule

`mochi_dual/unity/Assets/ExperimentRunner.cs` adds
`ScheduleMode.MochiDualUser`, separate Mom/Dad weekday/weekend schedule arrays,
and `RunMochiDualObservationExp()`. Events are merged by virtual hour. Events
within `5/60` virtual hours are started concurrently through
`RunMochiBehavior()`, which delegates to the existing individual
`RunBehaviorEvent()` flow.

## Runtime isolation

- MOCHI Unity backend URL: `http://localhost:5001`.
- MOCHI experiment database: `robot_exp_mochi_multi`.
- `mochi_dual/backend/config.py` Flask port: 5001.
- WENNY baseline remains a separate tree and uses port 5000.

`app.py::_switch_db()` rebinds the perception, memory, service, and
multi-person components when `/start_experiment` selects the experiment DB.

## Aggregation hook

In `mochi_dual/backend/app.py::_process_predict()`, the individual
`PerceptionEngine.analyze_action_burst()` result is completed first. The hook
then calls `MultiPersonSceneAggregator.ingest()` with predicted action,
confidence, virtual day/hour, room, zone, position, forward vector, held object,
and episode identity. Ground truth is retained as metadata but is not used for
pairing, relations, or joint-state classification.

## Pairing

`modules/multi_person/scene_aggregator.py` keeps pending individual records.
`_find_match()` requires:

1. the same virtual day;
2. a different `user_id`; and
3. absolute virtual-hour difference no greater than `5/60` by default.

The closest eligible event is selected. Stale unmatched events are discarded.

## Multi-person schema and relations

Each `people[]` entry includes user ID, predicted action/confidence, room, zone,
position, forward vector, held object, and ground-truth metadata.

`_relations()` derives:

- `same_room` and `same_zone` by non-empty string equality;
- three-dimensional Euclidean distance;
- per-user facing from an XZ-plane cosine threshold of 0.55;
- `facing_each_other`, `mom_facing_dad`, and `dad_facing_mom`.

## Joint state

The implementation uses this ordered rule:

```text
if rooms differ:
    different_room
elif predicted actions match:
    same_action_same_room
else:
    co_present_independent
```

`interaction_candidate` is a separate boolean equal to mutual facing. It is not
a fourth `joint_state` value and is not full joint-action recognition.

## Persistence and API

`_build_and_store()` upserts `multi_scene_logs` by the paired source episode
IDs. Records contain scene ID, source IDs, averaged virtual hour, `people[]`,
relations, joint state, interaction candidate, summary, and creation time.

`GET /scene_multi_state` accepts optional virtual-day/hour filters and returns
the latest matching paired scene. When none exists, the route returns
`{"status":"no_paired_scene"}` with HTTP 404.

`mochi_dual/backend/tests/test_scene_aggregator.py` covers valid pairing,
outside-window rejection, same-action/same-room state, and different-room state.

See [FUNCTION_TO_FILE_MAP.md](FUNCTION_TO_FILE_MAP.md) for the exact hook,
function mapping, relation formulas, and modification risks.
