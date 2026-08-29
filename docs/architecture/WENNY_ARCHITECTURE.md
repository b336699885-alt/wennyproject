# WENNY Baseline Architecture

## Purpose

WENNY is a Unity-to-Python smart-home research pipeline for recognizing a
single observed user activity, evaluating that prediction against a Unity
activity label, learning behavior patterns, and generating service proposals.

## End-to-end flow

```text
ExperimentRunner
    ↓ BehaviorEvent, virtual day/hour
UserEntity
    ↓ navigation, Action / Animation, activity and object state
StaticCameraManager
    ↓ stable-action observation trigger and camera ranking
┌───────────────────────┬────────────────────────┬─────────────────────┐
│ VirtualCameraBrain    │ SkeletonHelper         │ Scene/Dynamic Sync  │
│ camera PNG frames     │ seven numeric features │ room/object/context │
└───────────────────────┴────────────────────────┴─────────────────────┘
                            ↓
                     POST /predict
                            ↓
              Flask queue and _process_predict()
                            ↓
                   PerceptionEngine
                 ┌──────────┴──────────┐
                 │                     │
          Semantic HAR             VLM HAR
  SceneEngine + scene_graph     selected image frames
         + Llama LLM              + Gemma VLM
                 └──────────┬──────────┘
                            ↓
                     HAR prediction
                            ↓
        Ground-truth comparison / experiment log
                            ↓
                   ObservationStore
                            ↓
               HabitLearner / BPA / 2-step
                            ↓
                   Proactive Service
```

## Unity orchestration and action

`wenny/unity/Assets/ExperimentRunner.cs` owns experiment mode, seven-day
schedule, virtual time, corruption settings, backend lifecycle calls, and
`RunBehaviorEvent()`. It delegates each event to
`wenny/unity/Assets/UserEntity.cs::SwitchActivity()`. `UserEntity` performs
NavMesh movement, animation, activity-state transitions, pickup/putdown, and
device actions.

The baseline schedule and ground-truth normalization are experimental
invariants. Changes to these are research-design changes, not compatibility
changes.

## Observation and camera pipeline

`StaticCameraManager.SmartScanRoutine()` waits until a recognized activity is
stable, excludes walking and transitional states, and applies stillness and
cooldown gates. It ranks room cameras by user-facing dot product, raycast
visibility, and distance. `CaptureWithBestNodes()` selects up to two views with
at least 30 degrees separation.

`VirtualCameraBrain.ExecuteMultiCapture()` renders two burst frames from each
selected camera, up to four frames total. Each 512×512 RGB texture is PNG
encoded and Base64 serialized. `PostPredict()` sends images, source-node names,
camera scores, skeleton values, position, facing, room, virtual time, system
mode, and evaluation activity to `/predict`.

## Skeleton provenance

```text
Unity Avatar Bones
    ↓ Animator.GetBoneTransform(HumanBodyBones...)
SkeletonHelper
    ↓ geometric measurement
7 Skeleton Features
```

The fields are `body_axis_angle`, `head_pitch`, `hand_to_head`,
`left_hand_to_head`, `knee_hip_ratio`, `arm_elevation`, and
`left_arm_elevation`.

**WENNY does not derive these skeleton features from RGB pose estimation.**
Replacing this source with Camera → Pose Estimation requires an explicit
adapter and a new research condition.

## Context and semantic HAR

`SceneSyncManager` and `DynamicSyncManager` populate static furniture, dynamic
objects, user position/facing, room, and device state through `/scene`,
`/dynamic_sync`, and `/track_position`. Object pickup/putdown reaches
`app.py::object_event()` and MongoDB `object_events`.

`scene_engine.py` discovers functional zones and provides zone affinity.
`scene_graph.py::build_scene_text()` converts skeleton, object, spatial, time,
facing and TV cues into semantic text. `PerceptionEngine._spatial_reasoning()`
filters candidate ADLs and `_llm_reason()` asks the semantic LLM for one action.

## VLM HAR

The copied WENNY runtime selects at most three frames. Its
`_call_vlm_direct_har()` sends those selected images together in one VLM call.
It is not an independent-per-frame majority-vote implementation. This source
fact must be distinguished from later compatibility/reproduction adapters.

## Ground truth and evaluation isolation

`UserEntity.GroundTruthLabel` is sent as the `/predict` payload `activity`
field. Prediction is produced first; `_write_experiment_log()` then normalizes
and compares prediction with ground truth. Neither `build_scene_text()` nor
`_llm_reason()` accepts the ground-truth activity.

Experiment analyses live in `wenny/backend/analysis/exp_config.py` and the
`exp1`–`exp4` scripts. Exp3 performs offline simplified re-inference rather than
rerunning Unity with a modality disabled.

## Learning and service

`ObservationStore.record()` receives the predicted `spatial_action`, not ground
truth. It updates `observation_logs` and `activity_sequences`. `HabitLearner`
updates recency-weighted `transition_counts`, derives top transitions and
two-step confidence, and refreshes patterns/skills through `PatternAnalyzer`.
`ProactiveService` evaluates actionable lookahead and `ProposalManager`
persists proposals; `ReactiveService` handles explicit user requests.

See [FUNCTION_TO_FILE_MAP.md](FUNCTION_TO_FILE_MAP.md) for function-level calls,
inputs, outputs, downstream impact, and modification risk.
