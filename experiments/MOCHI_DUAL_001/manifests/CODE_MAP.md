# Code Map

| Concern | Wenny source | Mochi implementation |
|---|---|---|
| Schedule and orchestration | `env3/Assets/ExperimentRunner.cs` | `env3_mochi/Assets/ExperimentRunner.cs`: `ScheduleMode`, four `Mochi*` schedules, dual-user coroutine |
| Individual user action | `env3/Assets/UserEntity.cs` | Preserved logic; endpoint points to 5001 |
| Camera selection/capture | `StaticCameraManager`, `VirtualCameraBrain` | Research logic preserved; endpoint points to 5001 |
| Individual HAR | `modules/perception/perception_engine.py` | Preserved |
| Scene text and LLM | `modules/perception/scene_graph.py`, perception `_llm_reason` | Preserved |
| Individual storage/learning | `ObservationStore`, `HabitLearner` | Preserved |
| Multi-person aggregation | None | `modules/multi_person/scene_aggregator.py:MultiPersonSceneAggregator` |
| Multi-scene API | None | `app.py:scene_multi_state` |
| Multi-scene persistence | None | MongoDB `multi_scene_logs` |
| Metrics | Existing experiment analysis | `analysis/mochi_multi_metrics.py` |
| Pre-hotfix recovery | None | `analysis/mochi_backfill_scenes.py` |
| Editor launch | None | `Assets/Editor/MochiExperimentLauncher.cs` |

All listed Mochi paths are inside the copied projects. No Wenny source path was edited.
