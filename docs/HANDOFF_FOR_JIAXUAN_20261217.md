# Project handoff for Jiaxuan (2026-12-17)

This branch is a curated backup of the work completed before the new
`Assets/CarePoC/` scenario-library phase. Generated camera captures are not
included because they total nearly 1 GB and are not required to run the code.

## Environment

- Unity: `2022.3.62f3`
- Unity project: `mochi_dual/unity`
- Backend: `mochi_dual/backend`
- Backend port: `5001`
- Git LFS is required for FBX assets.

After cloning, run:

```powershell
git lfs pull
```

## Start the backend

From the repository root, run:

```text
start_mochi_backend.bat
```

Keep the backend window open when running the older MOCHI experiments.
The Elder Care structured-log modes do not require the backend.

## Open the Unity scene

Open this scene in Unity:

```text
mochi_dual/unity/Assets/Scenes/FunctionalHome_V2.unity
```

The `Mochi` menu contains the handover, functional-home, daily-life,
robustness, multi-room V6, and Elder Care structured-log launchers.

## Elder Care structured logs

Two launchers are available:

- `Mochi > Elder Care PoC > Run Normal Days 1-5 (With Medicine)`
- `Mochi > Elder Care PoC > Run Anomaly Day 6 (Skip Medicine)`

The output schema is one JSON object per line:

```json
{"day":1,"time":"07:30","room":"DiningRoom","actor":"Elder","action":"TakeMedicine"}
```

The checked-in examples are under:

```text
mochi_dual/unity/BehaviorLogs/ElderCare/
```

Verified example counts:

- normal days 1-5: 75 events, 5 `TakeMedicine` events;
- anomaly day 6: 14 events, no `TakeMedicine` event.

## Validation

The relevant backend tests passed before handoff:

```powershell
python -m unittest `
  tests.test_scene_aggregator `
  tests.test_daily_life_structured_reasoning `
  tests.test_structured_interaction_action
```

Result: 35 tests passed.

## Deliberately excluded

- `DailyLifeCaptures/`
- `DiningCaptures/`
- `FridgeDoorCaptures/`
- `HandoverCaptures/`
- Unity `Library/`, `Temp/`, `Logs/`, generated `.csproj`, and `unity.sln`

These are generated outputs and can be recreated locally.
