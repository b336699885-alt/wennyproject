# Function-to-File Map: WENNY + MOCHI_DUAL

This document starts from research functionality and traces each function to concrete files, classes, functions, inputs, outputs, callers, callees, and modification impact. Paths are relative to this package. All mappings were checked against function definitions, calls, Flask routes, MongoDB collection access, or Unity serialized/runtime conventions in the copied source.

## 1. System overview

### WENNY baseline

```text
ExperimentRunner
  ↓ schedule event, virtual time, ground-truth activity
UserEntity
  ↓ movement / animation / activity / object event
StaticCameraManager ──→ CameraNode ranking
  ↓ selected CameraNode(s)
VirtualCameraBrain ──→ SkeletonHelper (Unity Avatar bones)
  ↓ PNG Base64 images + skeleton + position/context + activity
POST /predict
  ↓ queue → _predict_worker() → _process_predict()
PerceptionEngine
  ├─ semantic: SceneEngine + build_scene_text() + LLM
  └─ VLM: selected images + direct VLM HAR
  ↓ spatial_action
experiment log / evaluation
  ↓ predicted action (not ground truth)
ObservationStore → HabitLearner / BPA → ProactiveService
```

### MOCHI_DUAL extension

```text
Mom individual HAR ─┐
                    ├─→ MultiPersonSceneAggregator.ingest()
Dad individual HAR ─┘          ↓
                       same-day, ±5 virtual-minute pairing
                               ↓
                    people[] + relations + joint_state
                               ↓
                         multi_scene_logs
                               ↓
                     GET /scene_multi_state
```

MOCHI_DUAL does not replace individual HAR. Its aggregation hook runs after `PerceptionEngine.analyze_action_burst()` returns an individual prediction.

## 2. Classification and risk legend

- Ownership: `WENNY_BASELINE`, `MOCHI_DUAL_EXTENSION`, `SHARED`, `THIRD_PARTY`.
- Role: `RUNTIME`, `EXPERIMENT`, `ANALYSIS`, `TEST`, `UTILITY`, `DOCUMENTATION`.
- Risk: `LOW`, `MEDIUM`, `HIGH`, `DO_NOT_MODIFY_BASELINE`.
- `UNVERIFIED` means no direct definition, call, route, collection access, or serialized/runtime evidence was found in this package.

## 3. WENNY functional mapping

### 3.1 Experiment orchestration

**Purpose.** Select experiment/system modes, advance the seven-day virtual calendar, dispatch Mom/Dad behavior events, configure corruption, and notify the backend of lifecycle/time changes.

**Primary implementation.** `wenny/unity/Assets/ExperimentRunner.cs` — class `ExperimentRunner` (`RUNTIME`, `EXPERIMENT`, `WENNY_BASELINE`, risk `DO_NOT_MODIFY_BASELINE`).

| Function | Input | Processing | Output / side effect | Caller | Main callees |
|---|---|---|---|---|---|
| `Start()` | Serialized scene fields; `runOnStart` | Initializes references and optionally starts experiment | Initialized runner/coroutine | Unity lifecycle | `StartExperiment()`, camera initialization |
| `StartExperiment()` | Selected experiment/system settings | Guards and begins scheduled execution | Running experiment coroutine | `Start()` or UI/editor caller | `RunAllScheduled()` |
| `RunAllScheduled()` | Enabled experiment modes | Runs configured conditions in sequence | Multiple experiment runs | `StartExperiment()` | `RunSingleExperiment(...)` |
| `RunSingleExperiment(...)` | Experiment type, DB, suffix, system/ablation mode | Applies experiment state, lifecycle calls, schedule | One complete scheduled condition | `RunAllScheduled()` | `PostStartExperiment()`, behavior schedule, `PostExperimentDone()` |
| `RunBehaviorEvent(user, ev)` | `UserEntity`, `BehaviorEvent` | Sets virtual time/spot and executes activity | Animation/action plus capture opportunity | Schedule loop | `UserEntity.SwitchActivity()`, device/time HTTP routines |
| `GetNoiseSettings(...)` | `ExperimentType` | Maps baseline/light/medium/heavy to pickup, putdown, object confusion and skeleton noise | Four noise values and mode string | `RunSingleExperiment()` | none |
| `PostStartExperiment(...)` | mode, DB, suffix, system/ablation | POSTs experiment lifecycle configuration | Backend experiment state/DB selection | `RunSingleExperiment()` | UnityWebRequest `/start_experiment` |
| `PostExperimentDone(...)` | experiment mode | POSTs lifecycle completion | Backend completion marker | `RunSingleExperiment()` | UnityWebRequest `/experiment_done` |
| `PostVirtualHourRoutine(hour)` | virtual hour | Synchronizes backend virtual clock | Backend time state | behavior/event loop | `/set_virtual_hour` |

Schedule definitions and `BehaviorEvent` arrays in this class are the first place to inspect when changing event hours, weekday/weekend composition, users, spots, or ADL sequences. Adding an ADL also requires `UserEntity.SwitchActivity()`, the allowed HAR labels/backend candidate set, normalization/evaluation code, and appropriate animation/object handling. Changing virtual-time semantics affects `CurrentVirtualDay`, `CurrentVirtualHour`, `CurrentTimeSlot`, payload serialization, backend time parsing, and evaluation grouping.

### 3.2 User action and animation

**Purpose.** Turn a scheduled activity label into navigation, animation, held-object/device transitions, and the current activity/ground-truth state.

**Implementation.** `wenny/unity/Assets/UserEntity.cs` — class `UserEntity` (`RUNTIME`, `WENNY_BASELINE`, risk `HIGH`).

| Function | Input | Processing | Output / side effect | Upstream | Downstream |
|---|---|---|---|---|---|
| `SwitchActivity(activity)` | ADL string | Dispatches activity to matching coroutine | Character action sequence | `ExperimentRunner.RunBehaviorEvent()` | `Do*()`, activity state, capture trigger |
| `MoveToSpotAndHold(action, spot)` | action and target Transform | Navigates, faces target, holds action | Stable staged action | `Do*()` | `NavWalkTo()`, `SetActivity()` |
| `DoDrink/DoEat/DoCook/DoOpen/DoLaying/DoWatching/DoReading/DoCleaning/DoPhoneUse/DoTyping()` | Serialized spots/props | Activity-specific navigation, animations, pickup/putdown or device state | Observable ADL episode | `SwitchActivity()` | Animator, `/object_event`, `StaticCameraManager` |
| `NavWalkTo(...)` | target position, seat flag | Drives NavMesh movement and walking state | User at target | action routines | Animator/activity transition |
| `PlayAnim(state)` | Animator state string | Plays animation | Avatar pose/bones | action routines | `SkeletonHelper` observes bones |
| `SetActivity(a)` | state string | Updates `currentActivity`; notifies skeleton helper | Observation trigger state | action routines | `SmartScanRoutine()` |

`GroundTruthLabel` is a property derived from the assigned/current activity through `JsonUtil.ToGroundTruthLabel(...)`. Therefore animation refactors are `HIGH`; changing label semantics is `DO_NOT_MODIFY_BASELINE` for baseline comparisons.

### 3.3 Observation trigger

**Purpose.** Capture only stable, relevant action states and avoid walking/transitional frames.

**Implementation.** `wenny/unity/Assets/StaticCameraManager.cs` — class `StaticCameraManager` (`RUNTIME`, `WENNY_BASELINE`, risk `MEDIUM`).

- `SmartScanRoutine(user)` samples position every 0.1 s, estimates speed, skips `Standing`/`Walking`, requires membership in `CaptureStateSet`, avoids duplicate activity capture, waits for stillness, cooldown, and per-user capture lock, and rejects walking/stand-up/pickup/putdown transitional states.
- Constants: `STILL_SPEED_THRESHOLD = 0.05f`, `STILL_DURATION = 0.5f`, `CAPTURE_COOLDOWN = 3.0f`.
- `TriggerManualCapture(user, activity)` is an explicit event/manual entry point.
- `CaptureWithBestNodes(...)` is the handoff to camera selection/capture.

To replace event/stillness capture with fixed-period capture, begin at `SmartScanRoutine()`. Preserve the transition exclusions and per-user lock unless the research design intentionally changes observation sampling.

### 3.4 Camera discovery and selection

**Purpose.** Find cameras associated with the user’s nearest room group, reject obstructed/back views, score visible views, and select diverse top views.

**Files.** `wenny/unity/Assets/StaticCameraManager.cs` (`RUNTIME`, risk `MEDIUM`) and `wenny/unity/Assets/CameraNode.cs` — class `CameraNode` (`RUNTIME`, `WENNY_BASELINE`, risk `MEDIUM`).

- `RegisterRoomCameras(roomName, cameras)` stores room camera lists.
- `FindCamerasForUser(user)` chooses the room-camera group whose camera centroid is nearest the user, with a 1 m movement cache threshold.
- `ScoreCamerasRanked(user, cameras)` computes:

```text
facingDot = dot(user.forward, normalized(cameraPos - userPos))
reject if facingDot < -0.3
visibility = 50 if a ray to chest is unobstructed, otherwise 0
distanceScore = max(0, (25 - distance) × 2)
total = facingDot × 50 + visibility + distanceScore
```

- `CaptureWithBestNodes(...)` selects at most two ranked cameras and requires at least `MIN_VIEW_ANGLE = 30°` separation from the first selected view. It falls back to the best/first camera if necessary.
- `CameraNode` holds node identity, field of view, and `lastScore`; it does not itself capture images.

### 3.5 Camera image capture and `/predict` payload

**Purpose.** Render selected Unity cameras and serialize the observation payload.

**Implementation.** `wenny/unity/Assets/VirtualCameraBrain.cs` — class `VirtualCameraBrain` (`RUNTIME`, `WENNY_BASELINE`, risk `HIGH`).

- `ExecuteMultiCapture(user, sortedNodes, activity)` uses at most `TOP_N = 2` cameras and `BURST_COUNT = 2` frames per camera, separated by `BURST_INTERVAL = 0.3f`.
- Each frame is rendered at `512×512` into `RenderTexture`, copied using `Texture2D.ReadPixels()` (`RGB24`), PNG-encoded with `EncodeToPNG()`, then Base64-encoded.
- Maximum payload is four images. `image_list` contains Base64 PNG strings; `source_nodes` names each camera/burst; `node_scores` repeats the camera score per frame.
- `ExecuteCaptureSequence(...)` wraps a single camera as a list.
- `PostPredict(...)` adds user ID, activity, room, capture time, virtual time, system mode, TV state, seven skeleton fields, image metadata, position and forward vector, then POSTs JSON to `http://127.0.0.1:5000/predict`.

For a dataset recorder whose bytes exactly match backend input, insert after `tex.EncodeToPNG()` and before `Convert.ToBase64String(...)`, or decode the exact string just appended to `imageList`. The latter provides the strongest equality guarantee. This is a new utility concern and should not alter the request payload.

### 3.6 Skeleton features

**Purpose.** Convert Unity Humanoid avatar bone transforms into compact semantic geometry.

**Implementation.** `wenny/unity/Assets/SkeletonHelper.cs` — class `SkeletonHelper` (`RUNTIME`, `WENNY_BASELINE`, risk `HIGH`).

- `BodyAxisAngle()`: angle between avatar body axis and world up.
- `HeadPitch()`: pitch derived from head orientation.
- `HandToHead(useLeft)`: hand-to-head distance normalized by body height.
- `KneeHipRatio()`: knee/hip geometry ratio.
- `ArmElevation(useLeft)`: arm elevation angle.
- `SetSkeletonNoise(enabled, std)`: enables experiment Gaussian perturbation.
- `ToJsonFragment()`: emits `body_axis_angle`, `head_pitch`, `hand_to_head`, `left_hand_to_head`, `knee_hip_ratio`, `arm_elevation`, and `left_arm_elevation`.

**Critical provenance:** WENNY skeleton source is Unity `Animator.GetBoneTransform(HumanBodyBones...)`; it is not Camera → Pose Estimation. Replacing it with vision skeleton requires an adapter at the `VirtualCameraBrain` payload boundary plus matching parsing/semantic thresholds in `PerceptionEngine` and `scene_graph.py`.

### 3.7 Object events

**Purpose.** Track pickup, putdown, and currently held objects as HAR evidence.

```text
UserEntity activity coroutine
  → Unity object-event POST
  → app.py /object_event → object_events MongoDB
  → PerceptionEngine._get_held_object_from_scene()
  → build_scene_text() held/object cue
  → semantic prediction
```

Files: `wenny/unity/Assets/UserEntity.cs`, `wenny/backend/app.py::object_event()`, and `wenny/backend/modules/perception/perception_engine.py` (`RUNTIME`, `WENNY_BASELINE`, risk `HIGH`). `DynamicSyncManager.ApplyConfusion()` provides object-label corruption for the experiment path.

### 3.8 Spatial and scene context

**Purpose.** Maintain static furniture, dynamic objects/users, room, position, facing, nearest functional zone, and learned zone affinity.

- `wenny/unity/Assets/SceneSyncManager.cs` — `StartGlobalScan()`, `ScanRoutine()`, `CaptureFromPivot()`, `PostToBackend()` send static scene objects to `/scene` (`RUNTIME`, risk `HIGH`).
- `wenny/unity/Assets/DynamicSyncManager.cs` — `PositionLoop()/SendPositions()` and `ObjectLoop()/SendObjects()` post changing user/object state to `/track_position` and `/dynamic_sync` (`RUNTIME`, risk `HIGH`).
- `wenny/backend/modules/perception/scene_engine.py` — class `SceneEngine`: `build()`, `_discover_zones()`, `find_nearest_zone()`, `get_zone_affinity()`, `_compute_zone_affinity()`, and `update_user_affinity()` (`RUNTIME`, `WENNY_BASELINE`, risk `DO_NOT_MODIFY_BASELINE` for formulas).

Upstream is Unity scene/dynamic sync; downstream is candidate filtering, scene text, spatial reasoning, observation storage, and user spatial affinity.

### 3.9 Semantic scene description

**Purpose.** Combine skeleton cues, object event, room/time, facing, TV state, and nearby furniture into LLM-readable text.

**Implementation.** `wenny/backend/modules/perception/scene_graph.py` (`RUNTIME`, `WENNY_BASELINE`, risk `HIGH`).

- `_skeleton_to_semantic(...)` maps numeric skeleton fields to posture phrases.
- `_get_facing_target(...)` compares the user forward vector with nearby furniture directions.
- `build_scene_text(...)` queries nearby furniture/dynamic contents, composes semantic fields, and returns a structured dictionary including `text`, `room`, `time`, `posture`, `held`, `facing`, and TV state.

Input comes from `/predict`, object/device collections, and scene snapshots. Output goes only to semantic spatial/LLM reasoning; the `activity` ground-truth field is not an argument.

### 3.10 Backend API and queue

**Implementation.** `wenny/backend/app.py` (`RUNTIME`, `WENNY_BASELINE`, risk `HIGH`).

| Endpoint | Method | Function | Purpose |
|---|---|---|---|
| `/ready` | GET | `ready()` | SceneEngine readiness and zone/affinity counts |
| `/start_experiment` | POST | `start_experiment()` | Switch DB and experiment/system state |
| `/predict` | POST | `predict()` | Validate/enqueue observation and return episode acceptance |
| `/scene` | POST | `handle_scene()` | Persist static scene snapshots and build scene engine |
| `/dynamic_sync` | POST | `dynamic_sync()` | Update dynamic objects/users |
| `/object_event` | POST | `object_event()` | Record pickup/putdown lifecycle |
| `/track_position` | POST | `track_position()` | Update user position/forward/room |
| `/experiment_done` | POST | `experiment_done()` | Mark experiment completion |

Core call chain:

```text
POST /predict → predict() → predict_queue
→ _predict_worker() → _process_predict(episode_id, data)
→ PerceptionEngine.analyze_action_burst(data)
→ experiment/memory/service persistence
```

The `/predict` schema is a high-risk interface shared with `VirtualCameraBrain.PostPredict()`.

### 3.11 Semantic HAR

**Implementation.** `wenny/backend/modules/perception/perception_engine.py` — class `PerceptionEngine` (`RUNTIME`, `WENNY_BASELINE`, risk `DO_NOT_MODIFY_BASELINE` for baseline inference).

```text
analyze_action_burst(payload)
→ _skeleton_args_from_payload()
→ held object + coordinate context
→ _spatial_reasoning()
→ scene_graph.build_scene_text()
→ room-based candidate filtering
→ _llm_reason(scene, PMI/context, candidates, model)
→ Llama JSON action/confidence/reason
→ spatial_action
```

`_get_nearby_objects()` gathers object context. `_llm_reason()` uses semantic scene text, nearest area, candidate ADLs, and temperature 0.0. Ground truth is not passed into `build_scene_text()` or `_llm_reason()`.

### 3.12 VLM HAR

**Implementation.** `PerceptionEngine._select_sample_indices()`, `_call_vlm_direct_har()`, and the `system_mode == "vlm"` branch of `analyze_action_burst()` (`RUNTIME`, risk `DO_NOT_MODIFY_BASELINE`).

- Up to three indices are selected; if four images and scores exist, the three highest-scored frames are used.
- Selected PNG Base64 strings are stripped of any data-URI prefix.
- Candidate ADLs are room-filtered.
- **Actual package behavior:** `_call_vlm_direct_har(img_list, ...)` sends all selected images in one Ollama chat call and returns one action. It does **not** call the model independently per frame and does **not** perform action majority voting.
- Therefore any document describing per-frame inference + majority vote is a reproduction adapter/reference protocol, not this copied WENNY runtime implementation.

### 3.13 Ground truth and evaluation boundary

```text
ExperimentRunner BehaviorEvent
→ UserEntity assigned/current activity
→ UserEntity.GroundTruthLabel
→ StaticCameraManager passes label as `activity`
→ VirtualCameraBrain.PostPredict JSON `activity`
→ PerceptionEngine stores `ground_truth_activity`
→ prediction completes
→ _write_experiment_log() normalizes and compares
```

`_write_experiment_log()` writes ground truth, prediction, correctness, reasons, context, skeleton fields and virtual time. Ground truth is available to debug-image naming and evaluation logging, but inspection of `build_scene_text()` and `_llm_reason()` shows it is not included in the semantic prompt. Changing this path is `DO_NOT_MODIFY_BASELINE`.

### 3.14 Experiment analysis

All are `ANALYSIS`, `WENNY_BASELINE`; editing a new independent report is `LOW`, changing definitions used for paper comparison is `DO_NOT_MODIFY_BASELINE`.

| File | Main functions | Input | Output |
|---|---|---|---|
| `wenny/backend/analysis/exp_config.py` | `normalize_gt()`, `load_docs()`, `compute_accuracy()` | Mongo experiment logs | normalized rows and accuracy |
| `.../exp1_har_baseline.py` | `plot_confusion_matrix()`, `plot_system_comparison()` | baseline/VLM logs | accuracy and confusion figures |
| `.../exp2_har_corruption.py` | `per_class_accuracy()`, plotting/summary | corruption collections | noise degradation results |
| `.../exp3_modality_ablation.py` | `_build_scene_text()`, `_llm_predict()`, `run_ablation_mode()` | recorded baseline docs | offline simplified re-inference |
| `.../exp4_behavior_pattern.py` | loaders, plots, `save_summary()` | observations/schedules | Mom/Dad BPA comparison |

Exp3 is offline simplified re-inference, not Unity rerun with one modality disabled.

### 3.15 Observation Store

**Implementation.** `wenny/backend/modules/memory/observation_store.py` — class `ObservationStore` (`RUNTIME`, `WENNY_BASELINE`, risk `HIGH`).

`record()` rejects non-record actions or missing zones, then `_write_observation_log()` upserts weighted `observation_logs` and `_write_activity_sequence()` appends to `activity_sequences`. The caller in `app._process_predict()` passes `spatial_action`; therefore learning uses the HAR **prediction**, not ground truth.

### 3.16 Habit Learner / BPA / two-step

**Files.** `habit_learner.py` (`HabitLearner`) and `pattern_analyzer.py` (`PatternAnalyzer`) under `wenny/backend/modules/memory/` (`RUNTIME`, `WENNY_BASELINE`, risk `DO_NOT_MODIFY_BASELINE` for formulas).

- `on_new_observation()` normalizes prediction transitions and updates `transition_counts`.
- `_update_transition()` increments count and exponential-recency weight; `_apply_recency_decay()` multiplies weights after each 50 observations.
- `get_top_transitions()` computes probability as transition weight divided by total outgoing weight and enforces minimum count 3.
- `get_2step_lookahead()` multiplies step probabilities (or uses `P1 × 0.5` when step 2 is absent) and checks `MIN_LOOKAHEAD_CONFIDENCE = 0.25` plus an actionable need.
- `PatternAnalyzer.analyze_user()` derives behavior patterns from observation logs and syncs user skill representation.

### 3.17 Proactive and reactive service

**Files.** `wenny/backend/modules/service/proactive_service.py`, `reactive_service.py`, and `proposal_manager.py` (`RUNTIME`, `WENNY_BASELINE`, risk `HIGH`).

- `ProactiveService.evaluate()` only acts after a suitable completed action/standing transition, obtains `HabitLearner.get_2step_lookahead()`, checks confidence, availability and cooldown, then `_generate_proposal()`.
- `ProposalManager.push()/get_next()/handle_response()` persists and serves proposals.
- `ReactiveService.process()/process_stream()` classifies user intent, builds a memory/scene snapshot, resolves requests and navigation choices, and updates preferences/skills.

Upstream is learned prediction history and dynamic objects; downstream is proposal APIs/UI and robot response/navigation.

## 4. MOCHI_DUAL extension

### 4.1 Dual schedule

**Implementation.** `mochi_dual/unity/Assets/ExperimentRunner.cs` (`RUNTIME`, `MOCHI_DUAL_EXTENSION`, risk `HIGH`).

- `ScheduleMode { WennyOriginal, MochiDualUser }` selects the schedule family.
- `MochiMomWeekday()`, `MochiDadWeekday()`, `MochiMomWeekend()`, and `MochiDadWeekend()` define distinct schedules.
- `RunMochiDualObservationExp()` activates both users, merges schedules by virtual hour, groups events whose hours differ by at most `5/60`, then starts each grouped `RunMochiBehavior()` concurrently and waits for the group to finish.
- `RunMochiBehavior()` delegates to the unchanged `RunBehaviorEvent()` individual path.

Thus concurrency changes orchestration, not individual HAR semantics.

### 4.2 Backend isolation

- Unity `ExperimentRunner`: `BACKEND_URL = http://localhost:5001`, baseline DB `robot_exp_mochi_multi`.
- `mochi_dual/backend/config.py`: `Config.FLASK_PORT = 5001`.
- `mochi_dual/backend/app.py::_switch_db()` rebinds all stores/engines, including the aggregator, when `/start_experiment` selects the experiment DB.

WENNY remains on port 5000; MOCHI_DUAL uses 5001. Runtime launch environment may initially provide a different default DB, but the dual experiment lifecycle explicitly requests `robot_exp_mochi_multi`.

### 4.3 Aggregation hook

**Implementation.** `mochi_dual/backend/app.py::_process_predict()` (`RUNTIME`, `MOCHI_DUAL_EXTENSION`, risk `HIGH`).

After `PerceptionEngine.analyze_action_burst()` returns a non-empty individual `spatial_action`, the hook calls `multi_person_aggregator.ingest(...)` with episode ID, predicted action/confidence, virtual day/hour, room, zone, position, forward vector, held object, and ground truth retained as metadata. Individual observation/BPA persistence then continues. Pairing is therefore downstream of individual prediction.

### 4.4 MultiPersonSceneAggregator and ±5-minute pairing

**Implementation.** `mochi_dual/backend/modules/multi_person/scene_aggregator.py` — class `MultiPersonSceneAggregator` (`RUNTIME`, `MOCHI_DUAL_EXTENSION`, risk `HIGH`).

| Function | Input | Processing | Output |
|---|---|---|---|
| `__init__(db, time_window_minutes=5, facing_cosine_threshold=0.55)` | DB/config constants | Establishes pending buffer and thresholds | Aggregator instance |
| `ingest(observation)` | One individual HAR record | Normalizes person, discards stale entries, finds different user on same day within window | `None` or paired scene |
| `_find_match(event)` | Pending/new event | Minimizes absolute virtual-hour difference; requires different user and same day; `delta ≤ 5/60` by default | Matching key/event |
| `_build_and_store(first, second)` | Two events | Sorts people, derives relations/state, averages hour, upserts by source IDs | Scene document |
| `_relations(p1, p2)` | Normalized people | Computes room/zone equality, 3D distance and facing | Relation dictionary |
| `_faces(forward, target)` | XZ vectors | Cosine test against 0.55 | Boolean facing result |
| `latest(day, hour)` | Optional filters | Queries latest `multi_scene_logs` within the same window | Scene or `None` |

### 4.5 `people[]` schema

`_normalize_person()` emits: `user_id`, predicted `action`, `confidence`, `room`, `zone`, `{x,y,z}` position, `{x,y,z}` forward, `held_object`, and `ground_truth_action` metadata. Research interpretation of joint state uses predicted `action`; ground truth is not used for pairing or relation derivation.

### 4.6 Relations

`_relations()` emits:

- `same_room = bool(room1 and room1 == room2)`
- `same_zone = bool(zone1 and zone1 == zone2)`
- `euclidean_distance = sqrt((x2-x1)^2 + (y2-y1)^2 + (z2-z1)^2)`, rounded to four decimals
- `facing[user_id]`, `mom_facing_dad`, `dad_facing_mom`
- `facing_each_other = p1_facing and p2_facing`

Facing ignores Y and evaluates `(forward_x·target_x + forward_z·target_z) / (|forward_xz| |target_xz|) ≥ 0.55`.

### 4.7 Joint state and interaction candidate

Source `if/elif` order:

```text
if not same_room:
    joint_state = different_room
elif action1 == action2:
    joint_state = same_action_same_room
else:
    joint_state = co_present_independent
```

`interaction_candidate` is separately set to `relations.facing_each_other`. There is no `joint_state == "interaction_candidate"` branch in this package.

### 4.8 Multi-scene persistence

`_build_and_store()` upserts `multi_scene_logs` keyed by sorted `source_episode_ids`. The document contains `scene_id`, `source_episode_ids`, `virtual_day`, averaged `virtual_hour`, aggregate `room`, `people[]`, `relations`, `joint_state`, `interaction_candidate`, `scene_summary`, and `created_at`.

### 4.9 Multi-person API

`mochi_dual/backend/app.py::scene_multi_state()` exposes `GET /scene_multi_state`. Optional query parameters are `virtual_day` and `virtual_hour`. It returns the latest matching scene with HTTP 200, or `{"status":"no_paired_scene"}` with HTTP 404 when the route exists but no pair is stored.

### 4.10 Tests

`mochi_dual/backend/tests/test_scene_aggregator.py` (`TEST`, `MOCHI_DUAL_EXTENSION`, risk `LOW`) directly verifies within-window pairing/identity, rejection outside the window, same-action/same-room state, and different-room state. Modify/add tests whenever pairing, relation, or joint-state logic changes.

## 5. End-to-end call chains

### WENNY observation/HAR

```text
ExperimentRunner.RunBehaviorEvent()
→ UserEntity.SwitchActivity()
→ Do*() / NavWalkTo() / PlayAnim() / SetActivity()
→ StaticCameraManager.SmartScanRoutine()
→ FindCamerasForUser() → ScoreCamerasRanked()
→ CaptureWithBestNodes()
→ VirtualCameraBrain.ExecuteMultiCapture()
→ SkeletonHelper.ToJsonFragment()
→ VirtualCameraBrain.PostPredict()
→ app.predict() → predict_queue
→ app._predict_worker() → app._process_predict()
→ PerceptionEngine.analyze_action_burst()
→ semantic: _spatial_reasoning() → build_scene_text() → _llm_reason()
   or VLM: _select_sample_indices() → _call_vlm_direct_har()
→ _write_experiment_log()
→ ObservationStore.record(predicted action)
→ HabitLearner.on_new_observation()
→ ProactiveService.evaluate() → ProposalManager.push()
```

### MOCHI_DUAL aggregation

```text
individual PerceptionEngine result
→ app._process_predict() aggregation hook
→ MultiPersonSceneAggregator.ingest()
→ _find_match() (same day, different user, ±5 virtual min)
→ _build_and_store()
→ _relations() + joint_state
→ multi_scene_logs
→ GET /scene_multi_state → latest()
```

## 6. Function-to-file master table

| Functionality | Version | File | Class/function | Input | Output | Upstream | Downstream | Risk |
|---|---|---|---|---|---|---|---|---|
| Experiment orchestration | WENNY | `wenny/unity/Assets/ExperimentRunner.cs` | `ExperimentRunner` | modes/schedules | lifecycle/events | Unity Start | `UserEntity`, backend | DO_NOT_MODIFY_BASELINE |
| User action | WENNY | `wenny/unity/Assets/UserEntity.cs` | `SwitchActivity()`, `Do*()` | behavior event | pose/state/events | runner | camera/object sync | HIGH |
| Observation trigger | WENNY | `wenny/unity/Assets/StaticCameraManager.cs` | `SmartScanRoutine()` | state/speed | capture request | user | camera selection | MEDIUM |
| Camera selection | WENNY | same + `CameraNode.cs` | `ScoreCamerasRanked()` | cameras/user | ranked top views | trigger | VCB | MEDIUM |
| Image capture | WENNY | `wenny/unity/Assets/VirtualCameraBrain.cs` | `ExecuteMultiCapture()` | CameraNodes | Base64 PNG list | SCM | `/predict` | HIGH |
| Skeleton | WENNY | `wenny/unity/Assets/SkeletonHelper.cs` | geometry methods | avatar bones | seven fields | Animator | VCB/scene graph | HIGH |
| Object cue | WENNY | `UserEntity.cs`, `backend/app.py` | action routines, `object_event()` | pickup/putdown | object_events | user | perception | HIGH |
| Scene sync | WENNY | `SceneSyncManager.cs`, `DynamicSyncManager.cs` | scan/sync routines | Unity scene | scene/dynamic records | Unity | SceneEngine | HIGH |
| Spatial engine | WENNY | `modules/perception/scene_engine.py` | `SceneEngine` | scene/affinity | zones/context | sync | HAR/memory | DO_NOT_MODIFY_BASELINE |
| Scene text | WENNY | `modules/perception/scene_graph.py` | `build_scene_text()` | cues/context | semantic text | perception | LLM | HIGH |
| Backend API | WENNY | `wenny/backend/app.py` | Flask routes/workers | HTTP JSON | prediction/persistence | Unity | engines/stores | HIGH |
| Semantic HAR | WENNY | `perception_engine.py` | `_spatial_reasoning()`, `_llm_reason()` | semantic cues | action | `/predict` | evaluation/memory | DO_NOT_MODIFY_BASELINE |
| VLM HAR | WENNY | `perception_engine.py` | selection/direct HAR | images | action | `/predict` | evaluation | DO_NOT_MODIFY_BASELINE |
| Evaluation | WENNY | `analysis/exp*.py` | analysis functions | logs | metrics/plots | experiment DB | reports | DO_NOT_MODIFY_BASELINE |
| Observation/BPA | WENNY | `observation_store.py`, `habit_learner.py`, `pattern_analyzer.py` | store/learn/analyze | predicted action | observations/transitions | HAR | service | DO_NOT_MODIFY_BASELINE |
| Service | WENNY | `modules/service/*.py` | proactive/reactive/proposal | learned state/request | proposal/response | BPA/user | UI/robot | HIGH |
| Dual schedule | MOCHI | `mochi_dual/unity/Assets/ExperimentRunner.cs` | `RunMochiDualObservationExp()` | two schedules | concurrent events | lifecycle | individual HAR | HIGH |
| Isolation | MOCHI | `ExperimentRunner.cs`, `config.py`, `app.py` | constants/`_switch_db()` | lifecycle | port/DB binding | launcher | all stores | HIGH |
| Aggregation | MOCHI | `modules/multi_person/scene_aggregator.py` | `ingest()` | individual results | paired scene | HAR hook | Mongo/API | HIGH |
| Multi API | MOCHI | `mochi_dual/backend/app.py` | `scene_multi_state()` | filters | scene JSON | Mongo aggregator | client | HIGH |

## 7. “What do I want to change?” index

| Desired change | First file to inspect | Related files |
|---|---|---|
| Modify WENNY schedule | `wenny/unity/Assets/ExperimentRunner.cs` | `UserEntity.cs` |
| Modify MOCHI dual schedule/concurrency | `mochi_dual/unity/Assets/ExperimentRunner.cs` | `UserEntity.cs` |
| Add an ADL | `wenny/unity/Assets/ExperimentRunner.cs` | `UserEntity.cs`, `JsonUtil.cs`, `perception_engine.py`, `analysis/exp_config.py` |
| Modify character action/animation | `wenny/unity/Assets/UserEntity.cs` | Animator and `Assets/Scenes/SampleScene.unity` (serialized runtime asset) |
| Modify capture timing | `wenny/unity/Assets/StaticCameraManager.cs` | `VirtualCameraBrain.cs` |
| Modify camera score/selection/count | `StaticCameraManager.cs` | `CameraNode.cs`, `VirtualCameraBrain.cs` |
| Modify image capture or save dataset | `VirtualCameraBrain.cs` | `/predict` schema; add independent recorder |
| Modify skeleton features | `SkeletonHelper.cs` | `scene_graph.py`, `perception_engine.py` |
| Replace with vision skeleton | New independent Pose Adapter | `VirtualCameraBrain.cs`, `perception_engine.py`, `scene_graph.py` |
| Modify object cue | `UserEntity.cs` | `app.py::object_event()`, `perception_engine.py` |
| Modify spatial/zone formulas | `scene_engine.py` | `scene_graph.py` (baseline formula risk) |
| Modify semantic scene text | `scene_graph.py` | `perception_engine.py` |
| Modify HAR prompt | `perception_engine.py::_llm_reason()` | `config.py` |
| Replace LLM/VLM | `config.py` | `perception_engine.py` |
| Modify ground truth | `UserEntity.cs::GroundTruthLabel` | `JsonUtil.cs`, `VirtualCameraBrain.cs`, evaluation (DO NOT modify baseline) |
| Modify accuracy/confusion evaluation | `analysis/exp_config.py` | `analysis/exp1_har_baseline.py`, experiment logs |
| Modify BPA/two-step | `habit_learner.py` | `observation_store.py`, `pattern_analyzer.py`, `proactive_service.py` |
| Modify dual pairing time | `mochi_dual/backend/modules/multi_person/scene_aggregator.py` | constructor in `mochi_dual/backend/app.py`; no config constant exists |
| Modify multi-person relation | `scene_aggregator.py::_relations()` | `tests/test_scene_aggregator.py` |
| Modify `joint_state` | `scene_aggregator.py::_build_and_store()` | `tests/test_scene_aggregator.py` |
| Modify multi-person API | `mochi_dual/backend/app.py::scene_multi_state()` | `scene_aggregator.py::latest()` |

## 8. High-risk invariants

- Do not silently change baseline schedules, ground-truth normalization, ten ADL definitions, corruption constants, zone-affinity formulas, BPA probabilities/decay, two-step confidence, or accuracy definitions.
- Treat `/predict`, `/scene`, `/dynamic_sync`, and `/object_event` payloads as versioned interfaces.
- Any replacement of Unity-avatar skeleton with vision pose changes measurement provenance and needs a separate experiment condition and adapter contract.
- Keep MOCHI aggregation downstream: it must not feed joint state back into individual HAR unless a new research design explicitly studies that feedback.
- Ground truth may be stored for evaluation, but must not enter semantic/VLM inference prompts.

## 9. Researcher quick navigation

- Understand WENNY end to end: read §§3.1–3.17, then the WENNY call chain in §5.
- Understand dual-person extension: first understand `/predict`, then read §§4.1–4.10.
- Change camera behavior: `StaticCameraManager.cs` → `CameraNode.cs` → `VirtualCameraBrain.cs`.
- Change skeleton: `SkeletonHelper.cs` → `PerceptionEngine._skeleton_args_from_payload()` → `scene_graph._skeleton_to_semantic()`.
- Change semantic HAR: `scene_graph.build_scene_text()` → `PerceptionEngine._spatial_reasoning()` → `_llm_reason()`.
- Change learning/service: `ObservationStore` → `HabitLearner`/`PatternAnalyzer` → `ProactiveService`.
- Change dual-person logic: aggregation hook in `mochi_dual/backend/app.py` → `scene_aggregator.py` → tests → `/scene_multi_state`.

## 10. Evidence status and known divergences

All major mappings above have direct source evidence. Two expected descriptions do not match the copied runtime and are deliberately documented as divergences:

1. VLM per-frame majority vote: **not implemented in the WENNY package copy**; the runtime sends up to three selected images in one request. Any separate adapter must be documented as such.
2. `interaction_candidate` as a `joint_state`: **not implemented**; it is a separate boolean derived from mutual facing.

No other mapping in this document is marked `UNVERIFIED`.
