# Files Changed

Source commits: Unity `26c065d9b3c1430d2a23e6e100b97451e6bbc342`; backend `0fb4022a8333c20760f2703e926a30a4ae1e902f`. “Before” means the byte-for-byte file in the original Wenny tree at copy time; “After” means the corresponding Mochi-copy file.

| Original source | Mochi file | Reason | Before | After |
|---|---|---|---|---|
| `env3/Assets/ExperimentRunner.cs` | `env3_mochi/Assets/ExperimentRunner.cs` | Dual-user schedule and run mode | Wenny schedules/single active user | Originals retained; Mochi schedule and concurrent grouped events added |
| `env3/Assets/Scenes/SampleScene.unity` | corresponding Mochi scene | Default mode/endpoints | Wenny fields/5000 | `MochiDualUser`, serialized endpoints 5001 |
| Eight Unity endpoint C# files | corresponding Mochi files | Independent backend | 5000 | 5001 |
| none | `Assets/Editor/MochiExperimentLauncher.cs` | Repeatable scene/play request | absent | request-driven SampleScene launcher |
| `pythonBackend3/config.py` | Mochi config | Independent DB/port/window | baseline DB, 5000 | `robot_exp_mochi`, 5001, configurable 5 min |
| `pythonBackend3/app.py` | Mochi app | Downstream aggregation/API | individual path only | individual path retained; hook and `/scene_multi_state` added |
| none | `modules/multi_person/*` | Aggregation implementation | absent | identity-safe pairing, geometry, joint state, Mongo persistence |
| none | `analysis/mochi_*` | Reproducible metrics/recovery | absent | deterministic exports and documented hotfix backfill |
| none | `tests/test_scene_aggregator.py` | Unit verification | absent | four deterministic aggregation tests |
| original launch scripts | `start_*_mochi.sh` | Independent startup | Wenny paths/5000 | Mochi paths/5001 |

Exact unified patches are stored in `03_source_diff`. Unity-generated `Library`, editor layout, crash dump, and `.meta` products are not research-source changes.
