
## 2026-08-19T09:12:59+08:00

- PWD: `/home/mochi`
- Command: `bash -lc for\ p\ in\ /home/mochi/pros/env3_mochi\ /home/mochi/pros/pythonBackend3_mochi\ /home/mochi/pros/MOCHI_MULTI_PERSON_001\ /home/mochi/pros/start_backend3_mochi.sh\ /home/mochi/pros/start_env3_mochi.sh\;\ do\ if\ \[\ -e\ \"\"\ \]\;\ then\ printf\ \'EXISTS\ %s\\n\'\ \"\"\;\ else\ printf\ \'ABSENT\ %s\\n\'\ \"\"\;\ fi\;\ done\;\ printf\ \'ENV3_COMMIT\\n\'\;\ git\ -C\ /home/mochi/pros/env3\ rev-parse\ HEAD\;\ printf\ \'ENV3_STATUS\\n\'\;\ git\ -C\ /home/mochi/pros/env3\ status\ --short\;\ printf\ \'BACKEND_COMMIT\\n\'\;\ git\ -C\ /home/mochi/pros/pythonBackend3\ rev-parse\ HEAD\;\ printf\ \'BACKEND_STATUS\\n\'\;\ git\ -C\ /home/mochi/pros/pythonBackend3\ status\ --short`
- Purpose: Inspect target-path existence and capture original Wenny repository status before any Mochi work
- Exit code: 0

```text
Failed to create stream fd: Operation not permitted
Failed to create stream fd: Operation not permitted
Failed to create stream fd: Operation not permitted
ABSENT 
ABSENT 
ABSENT 
ABSENT 
ABSENT 
ENV3_COMMIT
26c065d9b3c1430d2a23e6e100b97451e6bbc342
ENV3_STATUS
 M Assets/ExperimentRunner.cs
 M Assets/Scenes/SampleScene.unity
?? Assets/Editor.meta
?? Assets/Editor/
?? Assets/ExperimentConfigs.meta
?? Assets/ExperimentConfigs/
?? CAMERA_FIX_REPORT.md
?? CAMERA_INSPECTION.txt
?? GAME_VIEW_VALIDATION.png
?? GAME_VIEW_VALIDATION.txt
BACKEND_COMMIT
0fb4022a8333c20760f2703e926a30a4ae1e902f
BACKEND_STATUS
 M analysis/results/exp1_confusion_matrix_semantic.png
 M analysis/results/exp1_confusion_matrix_vlm.png
 M analysis/results/exp1_system_comparison.png
 M analysis/results/exp2_accuracy_drop.png
 M analysis/results/exp2_summary.txt
 M analysis/results/exp3_ablation_bar.png
 M analysis/results/exp3_summary.txt
 M analysis/results/exp4_actual_scheduled.png
 M analysis/results/exp4_shared_vs_exclusive.png
 M analysis/results/exp4_stacked_eating_highlight.png
 M analysis/results/exp4_summary.txt
 M debug_images/unknown_Cleaning_User_Mom_f0.jpg
 M debug_images/unknown_Cleaning_User_Mom_f1.jpg
 M debug_images/unknown_Cleaning_User_Mom_f2.jpg
 M debug_images/unknown_Cooking_User_Mom_f0.jpg
 M debug_images/unknown_Cooking_User_Mom_f1.jpg
 M debug_images/unknown_Drinking_User_Dad_f0.jpg
 M debug_images/unknown_Drinking_User_Dad_f1.jpg
 M debug_images/unknown_Drinking_User_Dad_f2.jpg
 M debug_images/unknown_Drinking_User_Mom_f0.jpg
 M debug_images/unknown_Drinking_User_Mom_f1.jpg
 M debug_images/unknown_Drinking_User_Mom_f2.jpg
 M debug_images/unknown_Eating_User_Dad_f0.jpg
 M debug_images/unknown_Eating_User_Dad_f1.jpg
 M debug_images/unknown_Eating_User_Dad_f2.jpg
 M debug_images/unknown_Eating_User_Mom_f0.jpg
 M debug_images/unknown_Eating_User_Mom_f1.jpg
 M debug_images/unknown_Eating_User_Mom_f2.jpg
 M debug_images/unknown_Laying_User_Dad_f0.jpg
 M debug_images/unknown_Laying_User_Dad_f1.jpg
 M debug_images/unknown_Laying_User_Mom_f0.jpg
 M debug_images/unknown_Laying_User_Mom_f1.jpg
 M debug_images/unknown_Opening_User_Mom_f0.jpg
 M debug_images/unknown_Opening_User_Mom_f1.jpg
 M debug_images/unknown_Opening_User_Mom_f2.jpg
 M debug_images/unknown_Reading_User_Mom_f0.jpg
 M debug_images/unknown_Reading_User_Mom_f1.jpg
 M debug_images/unknown_Reading_User_Mom_f2.jpg
 M debug_images/unknown_Typing_User_Dad_f0.jpg
 M debug_images/unknown_Typing_User_Dad_f1.jpg
 M debug_images/unknown_Typing_User_Dad_f2.jpg
 M debug_images/unknown_UsingPhone_User_Dad_f0.jpg
 M debug_images/unknown_UsingPhone_User_Dad_f1.jpg
 M debug_images/unknown_UsingPhone_User_Dad_f2.jpg
 M debug_images/unknown_UsingPhone_User_Mom_f0.jpg
 M debug_images/unknown_UsingPhone_User_Mom_f1.jpg
 M debug_images/unknown_UsingPhone_User_Mom_f2.jpg
 M debug_images/unknown_Watching_User_Dad_f0.jpg
 M debug_images/unknown_Watching_User_Dad_f1.jpg
 M debug_images/unknown_Watching_User_Dad_f2.jpg
 M debug_images/unknown_Watching_User_Mom_f0.jpg
 M debug_images/unknown_Watching_User_Mom_f1.jpg
 M debug_images/unknown_Watching_User_Mom_f2.jpg
?? environment.hpz2.yml
?? requirements.hpz2.lock.txt
```

## 2026-08-19T09:13:06+08:00

- PWD: `/home/mochi`
- Command: `bash -lc test\ \!\ -e\ /home/mochi/pros/env3_mochi\ \&\&\ echo\ ABSENT_env3_mochi\ \|\|\ echo\ EXISTS_env3_mochi\;\ test\ \!\ -e\ /home/mochi/pros/pythonBackend3_mochi\ \&\&\ echo\ ABSENT_pythonBackend3_mochi\ \|\|\ echo\ EXISTS_pythonBackend3_mochi\;\ test\ \!\ -e\ /home/mochi/pros/MOCHI_MULTI_PERSON_001\ \&\&\ echo\ ABSENT_record\ \|\|\ echo\ EXISTS_record\;\ test\ \!\ -e\ /home/mochi/pros/start_backend3_mochi.sh\ \&\&\ echo\ ABSENT_backend_script\ \|\|\ echo\ EXISTS_backend_script\;\ test\ \!\ -e\ /home/mochi/pros/start_env3_mochi.sh\ \&\&\ echo\ ABSENT_unity_script\ \|\|\ echo\ EXISTS_unity_script`
- Purpose: Recheck every target with explicit paths to avoid shell-variable interpolation ambiguity
- Exit code: 0

```text
Failed to create stream fd: Operation not permitted
Failed to create stream fd: Operation not permitted
Failed to create stream fd: Operation not permitted
ABSENT_env3_mochi
ABSENT_pythonBackend3_mochi
ABSENT_record
ABSENT_backend_script
ABSENT_unity_script
```

## 2026-08-19T09:13:32+08:00

- PWD: `/home/mochi`
- Command: `bash -lc date\ --iso-8601=seconds\;\ git\ -C\ /home/mochi/pros/env3_mochi\ rev-parse\ HEAD\;\ git\ -C\ /home/mochi/pros/pythonBackend3_mochi\ rev-parse\ HEAD\;\ printf\ \'MOCHI\ UNITY\ STATUS\\n\'\;\ git\ -C\ /home/mochi/pros/env3_mochi\ status\ --short\;\ printf\ \'MOCHI\ BACKEND\ STATUS\\n\'\;\ git\ -C\ /home/mochi/pros/pythonBackend3_mochi\ status\ --short\;\ printf\ \'CACHE\ CHECK\\n\'\;\ for\ p\ in\ /home/mochi/pros/env3_mochi/Library\ /home/mochi/pros/env3_mochi/Temp\ /home/mochi/pros/env3_mochi/Logs\;\ do\ test\ -e\ \"\"\ \&\&\ echo\ UNEXPECTED_CACHE\ \|\|\ true\;\ done`
- Purpose: Verify copy integrity, preserved git history, and obtain exact copy timestamp
- Exit code: 0

```text
Failed to create stream fd: Operation not permitted
Failed to create stream fd: Operation not permitted
Failed to create stream fd: Operation not permitted
2026-08-19T09:13:33+08:00
26c065d9b3c1430d2a23e6e100b97451e6bbc342
0fb4022a8333c20760f2703e926a30a4ae1e902f
MOCHI UNITY STATUS
git-lfs filter-process: 1: git-lfs: not found
fatal: the remote end hung up unexpectedly
MOCHI BACKEND STATUS
 M analysis/results/exp1_confusion_matrix_semantic.png
 M analysis/results/exp1_confusion_matrix_vlm.png
 M analysis/results/exp1_system_comparison.png
 M analysis/results/exp2_accuracy_drop.png
 M analysis/results/exp2_summary.txt
 M analysis/results/exp3_ablation_bar.png
 M analysis/results/exp3_summary.txt
 M analysis/results/exp4_actual_scheduled.png
 M analysis/results/exp4_shared_vs_exclusive.png
 M analysis/results/exp4_stacked_eating_highlight.png
 M analysis/results/exp4_summary.txt
 M debug_images/unknown_Cleaning_User_Mom_f0.jpg
 M debug_images/unknown_Cleaning_User_Mom_f1.jpg
 M debug_images/unknown_Cleaning_User_Mom_f2.jpg
 M debug_images/unknown_Cooking_User_Mom_f0.jpg
 M debug_images/unknown_Cooking_User_Mom_f1.jpg
 M debug_images/unknown_Drinking_User_Dad_f0.jpg
 M debug_images/unknown_Drinking_User_Dad_f1.jpg
 M debug_images/unknown_Drinking_User_Dad_f2.jpg
 M debug_images/unknown_Drinking_User_Mom_f0.jpg
 M debug_images/unknown_Drinking_User_Mom_f1.jpg
 M debug_images/unknown_Drinking_User_Mom_f2.jpg
 M debug_images/unknown_Eating_User_Dad_f0.jpg
 M debug_images/unknown_Eating_User_Dad_f1.jpg
 M debug_images/unknown_Eating_User_Dad_f2.jpg
 M debug_images/unknown_Eating_User_Mom_f0.jpg
 M debug_images/unknown_Eating_User_Mom_f1.jpg
 M debug_images/unknown_Eating_User_Mom_f2.jpg
 M debug_images/unknown_Laying_User_Dad_f0.jpg
 M debug_images/unknown_Laying_User_Dad_f1.jpg
 M debug_images/unknown_Laying_User_Mom_f0.jpg
 M debug_images/unknown_Laying_User_Mom_f1.jpg
 M debug_images/unknown_Opening_User_Mom_f0.jpg
 M debug_images/unknown_Opening_User_Mom_f1.jpg
 M debug_images/unknown_Opening_User_Mom_f2.jpg
 M debug_images/unknown_Reading_User_Mom_f0.jpg
 M debug_images/unknown_Reading_User_Mom_f1.jpg
 M debug_images/unknown_Reading_User_Mom_f2.jpg
 M debug_images/unknown_Typing_User_Dad_f0.jpg
 M debug_images/unknown_Typing_User_Dad_f1.jpg
 M debug_images/unknown_Typing_User_Dad_f2.jpg
 M debug_images/unknown_UsingPhone_User_Dad_f0.jpg
 M debug_images/unknown_UsingPhone_User_Dad_f1.jpg
 M debug_images/unknown_UsingPhone_User_Dad_f2.jpg
 M debug_images/unknown_UsingPhone_User_Mom_f0.jpg
 M debug_images/unknown_UsingPhone_User_Mom_f1.jpg
 M debug_images/unknown_UsingPhone_User_Mom_f2.jpg
 M debug_images/unknown_Watching_User_Dad_f0.jpg
 M debug_images/unknown_Watching_User_Dad_f1.jpg
 M debug_images/unknown_Watching_User_Dad_f2.jpg
 M debug_images/unknown_Watching_User_Mom_f0.jpg
 M debug_images/unknown_Watching_User_Mom_f1.jpg
 M debug_images/unknown_Watching_User_Mom_f2.jpg
?? environment.hpz2.yml
?? requirements.hpz2.lock.txt
CACHE CHECK
```

## 2026-08-19T09:13:51+08:00

- PWD: `/home/mochi`
- Command: `bash -lc sed\ -n\ \'1\,380p\'\ /home/mochi/pros/env3_mochi/Assets/ExperimentRunner.cs\;\ sed\ -n\ \'380\,720p\'\ /home/mochi/pros/env3_mochi/Assets/ExperimentRunner.cs\;\ sed\ -n\ \'1\,340p\'\ /home/mochi/pros/pythonBackend3_mochi/app.py\;\ sed\ -n\ \'580\,790p\'\ /home/mochi/pros/pythonBackend3_mochi/app.py\;\ sed\ -n\ \'900\,980p\'\ /home/mochi/pros/pythonBackend3_mochi/app.py\;\ sed\ -n\ \'1\,240p\'\ /home/mochi/pros/env3_mochi/Assets/VirtualCameraBrain.cs\;\ sed\ -n\ \'880\,970p\'\ /home/mochi/pros/env3_mochi/Assets/UserEntity.cs`
- Purpose: Inspect Mochi-copy experiment control, predict persistence, object event schema, and app initialization before implementation
- Exit code: 0

```text
Failed to create stream fd: Operation not permitted
Failed to create stream fd: Operation not permitted
Failed to create stream fd: Operation not permitted
using System.Collections;
using System.Collections.Generic;
using System;
using System.IO;
using System.Reflection;
using UnityEngine;
using UnityEngine.Networking;

public class ExperimentRunner : MonoBehaviour
{
    [Serializable]
    public class CalendarEventConfig
    {
        public string eventId;
        public int day = 1;
        public float virtualHour;
        public string action;
        public string animation;
        public string spotField;
        public string expectedZone;
        public string expectedObject;
    }

    [Serializable]
    public class CalendarExperimentConfig
    {
        public string experimentId;
        public string experimentName;
        public string database;
        public string collectionSuffix = "_semantic";
        public string systemMode = "semantic";
        public string user = "User_Dad";
        public CalendarEventConfig[] events;
    }

    [Header("Run Mode")]
    public RunMode mode = RunMode.Experiment;

    [Header("Experiment Settings")]
    public bool           autoRunAll     = false;
    public ExperimentType experimentType = ExperimentType.Baseline;

    [Header("Users")]
    public UserEntity userMom;
    public UserEntity userDad;

    [Header("Camera System")]
    public StaticCameraManager  cameraManager;
    public VirtualCameraBrain   virtualCameraBrain;
    public DemoCameraController demoCameraController;
    public List<CameraNode>     livingRoomNodes;
    public List<CameraNode>     kitchenNodes;
    public List<CameraNode>     dadRoomNodes;

    [Header("Demo Items")]
    public GameObject demoEgg;
    public GameObject demoMiniPCLight;
    public GameObject demoWater;
    public GameObject demoTVScreen;
    public GameObject demoBowl;
    public Transform  mamiTransform;

    [Header("Demo Spots - Mom")]
    public Transform demoMomOpenSpot;
    public Transform demoMomCookSpot;
    public Transform demoMomEatSpot;
    public Transform demoMomSittingSpot;
    public Transform demoMomWatchSpot;
    public Transform demoMomSeatedDrinkSpot;

    [Header("Demo Spots - Dad")]
    public Transform demoDadTypingSpot;

    [Header("Mom Spots")]
    public Transform momSpot_OpenKitchen;
    public Transform momSpot_CookKitchen;
    public Transform momSpot_EatDining;
    public Transform momSpot_EatSofa;
    public Transform momSpot_CleanKitchen;
    public Transform momSpot_CleanLiving;
    public Transform momSpot_ReadSofa;
    public Transform momSpot_ReadBedroom;
    public Transform momSpot_DrinkKitchen;
    public Transform momSpot_SeatedDrinkSofa;
    public Transform momSpot_LaySofa;
    public Transform momSpot_LayBed;
    public Transform momSpot_WatchSofa;
    public Transform momSpot_PhoneSofa;

    [Header("Dad Spots")]
    public Transform dadSpot_EatDining;
    public Transform dadSpot_EatSofa;
    public Transform dadSpot_TypingDesk;
    public Transform dadSpot_DrinkDesk;
    public Transform dadSpot_SeatedDrinkSofa;
    public Transform dadSpot_PhoneDesk;
    public Transform dadSpot_PhoneSofa;
    public Transform dadSpot_LaySofa;
    public Transform dadSpot_LayBed;
    public Transform dadSpot_WatchSofa;

    const string BACKEND_URL           = "http://localhost:5000";
    const string DB_BASELINE           = "robot_exp_WENNY_FULL_001_baseline";
    const string DB_CORRUPTION         = "robot_exp_WENNY_FULL_001_corruption";
    const float  WAIT_BETWEEN_EPISODES = 2.0f;
    [SerializeField] bool runOnStart = true;
    [Header("Optional External Calendar Experiment")]
    public TextAsset calendarOverride;
    public string experimentOutputDirectory = "";
    const float  DEMO_SCENE_TIME       = 5.0f;

    const float PICKUP_MISS_LIGHT   = 0.15f;
    const float PICKUP_MISS_MEDIUM  = 0.25f;
    const float PICKUP_MISS_HEAVY   = 0.35f;
    const float PUTDOWN_MISS_LIGHT  = 0.05f;
    const float PUTDOWN_MISS_MEDIUM = 0.10f;
    const float PUTDOWN_MISS_HEAVY  = 0.15f;
    const float OBJ_CONFUSE_LIGHT   = 0.10f;
    const float OBJ_CONFUSE_MEDIUM  = 0.15f;
    const float OBJ_CONFUSE_HEAVY   = 0.20f;
    const float SKEL_NOISE_LIGHT    = 5f;
    const float SKEL_NOISE_MEDIUM   = 10f;
    const float SKEL_NOISE_HEAVY    = 15f;

    public enum RunMode        { Experiment, Demo }
    public enum ExperimentType
    {
        Baseline,
        Vlm,
        CorruptionLight,
        CorruptionMedium,
        CorruptionHeavy,
    }
    public enum DayType    { Weekday, Weekend }
    enum DayDiffType { Remove, Replace }

    public static int    CurrentVirtualDay     = 1;
    public static float  CurrentVirtualHour    = 7f;
    public static string CurrentTimeSlot       = "Morning";
    public static bool   UseVirtualDay         = false;
    public static string CurrentExperimentMode = "";
    public static string CurrentSystemMode     = "";

    static readonly DayType[] WeekPattern = new DayType[]
    {
        DayType.Weekday, DayType.Weekday, DayType.Weekday,
        DayType.Weekday, DayType.Weekday,
        DayType.Weekend, DayType.Weekend,
    };

    struct BehaviorEvent
    {
        public string    action;
        public string    animation;
        public float     virtualHour;
        public Transform spot;
    }

    struct DayDiff
    {
        public int         dayIndex;
        public DayDiffType type;
        public string      targetAction;
        public string      replaceWith;
        public string      replaceAnim;
    }

    struct ExperimentSchedule
    {
        public ExperimentType expType;
        public string         collectionSuffix;
        public string         dbName;
        public string         systemMode;
    }

    static readonly ExperimentSchedule[] AllSchedule = new ExperimentSchedule[]
    {
        new ExperimentSchedule {
            expType          = ExperimentType.Baseline,
            collectionSuffix = "_semantic",
            dbName           = DB_BASELINE,
            systemMode       = "semantic"
        },
        new ExperimentSchedule {
            expType          = ExperimentType.Vlm,
            collectionSuffix = "_vlm",
            dbName           = DB_BASELINE,
            systemMode       = "vlm"
        },
        new ExperimentSchedule {
            expType          = ExperimentType.CorruptionLight,
            collectionSuffix = "_corruption_light_semantic",
            dbName           = DB_CORRUPTION,
            systemMode       = "semantic"
        },
        new ExperimentSchedule {
            expType          = ExperimentType.CorruptionMedium,
            collectionSuffix = "_corruption_medium_semantic",
            dbName           = DB_CORRUPTION,
            systemMode       = "semantic"
        },
        new ExperimentSchedule {
            expType          = ExperimentType.CorruptionHeavy,
            collectionSuffix = "_corruption_heavy_semantic",
            dbName           = DB_CORRUPTION,
            systemMode       = "semantic"
        },
    };

    static readonly DayDiff[] MOM_WEEKDAY_DIFFS = new DayDiff[]
    {
        new DayDiff { dayIndex = 1, type = DayDiffType.Remove,
                      targetAction = "UsingPhone" },
        new DayDiff { dayIndex = 2, type = DayDiffType.Replace,
                      targetAction = "Drinking", replaceWith = "SeatedDrinking",
                      replaceAnim  = "SeatedDrinking" },
        new DayDiff { dayIndex = 3, type = DayDiffType.Remove,
                      targetAction = "Reading" },
        new DayDiff { dayIndex = 4, type = DayDiffType.Replace,
                      targetAction = "UsingPhone", replaceWith = "Reading",
                      replaceAnim  = "Reading" },
    };

    static readonly DayDiff[] DAD_WEEKDAY_DIFFS = new DayDiff[]
    {
        new DayDiff { dayIndex = 1, type = DayDiffType.Remove,
                      targetAction = "Drinking" },
        new DayDiff { dayIndex = 2, type = DayDiffType.Replace,
                      targetAction = "UsingPhone", replaceWith = "Watching",
                      replaceAnim  = "Watching" },
        new DayDiff { dayIndex = 3, type = DayDiffType.Remove,
                      targetAction = "UsingPhone" },
        new DayDiff { dayIndex = 4, type = DayDiffType.Replace,
                      targetAction = "Typing", replaceWith = "Drinking",
                      replaceAnim  = "Drinking" },
    };


[output truncated; dedicated artifact retains full output where applicable]
```

## 2026-08-19T09:13:59+08:00

- PWD: `/home/mochi`
- Command: `bash -lc rg\ -n\ \'\^def\ _process\|def\ process\|experiment_logs\|eval_logs\|insert_one\|_experiment_state\|start_experiment\|DB_NAME\|FLASK_PORT\|backendUrl\'\ /home/mochi/pros/pythonBackend3_mochi/app.py\ /home/mochi/pros/pythonBackend3_mochi/config.py\ /home/mochi/pros/env3_mochi/Assets/\*.cs\ \|\ sed\ -n\ \'1\,500p\'\;\ sed\ -n\ \'240\,330p\'\ /home/mochi/pros/pythonBackend3_mochi/app.py\;\ sed\ -n\ \'560\,790p\'\ /home/mochi/pros/pythonBackend3_mochi/app.py\;\ sed\ -n\ \'1\,160p\'\ /home/mochi/pros/pythonBackend3_mochi/config.py`
- Purpose: Locate exact backend job function, experiment state switching, and result schema fields for a minimally invasive aggregation hook
- Exit code: 0

```text
Failed to create stream fd: Operation not permitted
Failed to create stream fd: Operation not permitted
Failed to create stream fd: Operation not permitted
/home/mochi/pros/env3_mochi/Assets/UserEntity.cs:70:    public string backendUrl = "http://localhost:5000";
/home/mochi/pros/env3_mochi/Assets/UserEntity.cs:927:        using var req = new UnityWebRequest($"{backendUrl}/object_event", "POST");
/home/mochi/pros/env3_mochi/Assets/UserEntity.cs:956:        using var req = new UnityWebRequest($"{backendUrl}/object_event", "POST");
/home/mochi/pros/env3_mochi/Assets/UserEntity.cs:973:        using var req = new UnityWebRequest($"{backendUrl}/set_device_state", "POST");
/home/mochi/pros/env3_mochi/Assets/UserEntity.cs:1000:        using var req = new UnityWebRequest($"{backendUrl}/track_position", "POST");
/home/mochi/pros/pythonBackend3_mochi/config.py:6:    env_db = os.environ.get("DB_NAME", "").strip()
/home/mochi/pros/pythonBackend3_mochi/config.py:8:        print(f"[Config] DB_NAME from env: {env_db}")
/home/mochi/pros/pythonBackend3_mochi/config.py:24:    FLASK_PORT = 5000
/home/mochi/pros/pythonBackend3_mochi/config.py:31:    DB_NAME      = _resolve_db()
/home/mochi/pros/pythonBackend3_mochi/config.py:72:print(f"[Config] DB={Config.DB_NAME} | device={Config.DEVICE} "
/home/mochi/pros/env3_mochi/Assets/ExperimentRunner.cs:850:            using var req = new UnityWebRequest($"{BACKEND_URL}/start_experiment", "POST");
/home/mochi/pros/env3_mochi/Assets/ExperimentRunner.cs:865:                Debug.LogWarning($"[ExperimentRunner] start_experiment attempt {attempt+1} failed: {req.error}");
/home/mochi/pros/env3_mochi/Assets/ExperimentRunner.cs:872:            Debug.LogError($"[ExperimentRunner] start_experiment failed after {maxRetries} attempts, proceeding anyway");
/home/mochi/pros/pythonBackend3_mochi/app.py:130:db           = mongo_client[CONFIG.DB_NAME]
/home/mochi/pros/pythonBackend3_mochi/app.py:131:print(f"[App] DB={CONFIG.DB_NAME} | SBERT loaded")
/home/mochi/pros/pythonBackend3_mochi/app.py:196:                                 model_name=CONFIG.LLM_MODEL, db_name=CONFIG.DB_NAME)
/home/mochi/pros/pythonBackend3_mochi/app.py:216:_experiment_state = {"mode": "baseline", "ablation_mode": "full",
/home/mochi/pros/pythonBackend3_mochi/app.py:288:@app.route("/start_experiment", methods=["POST"])
/home/mochi/pros/pythonBackend3_mochi/app.py:289:def start_experiment():
/home/mochi/pros/pythonBackend3_mochi/app.py:291:    db_name = data.get("db_name", CONFIG.DB_NAME)
/home/mochi/pros/pythonBackend3_mochi/app.py:293:    _experiment_state["mode"]              = data.get("experiment_mode",   "baseline")
/home/mochi/pros/pythonBackend3_mochi/app.py:294:    _experiment_state["ablation_mode"]     = data.get("ablation_mode",     "full")
/home/mochi/pros/pythonBackend3_mochi/app.py:295:    _experiment_state["collection_suffix"] = data.get("collection_suffix", "")
/home/mochi/pros/pythonBackend3_mochi/app.py:296:    _experiment_state["active"]            = True
/home/mochi/pros/pythonBackend3_mochi/app.py:301:    print(f"[Experiment] START mode={_experiment_state['mode']} "
/home/mochi/pros/pythonBackend3_mochi/app.py:302:          f"db={db_name} suffix='{_experiment_state['collection_suffix']}'")
/home/mochi/pros/pythonBackend3_mochi/app.py:303:    return jsonify({"status": "ok", **_experiment_state}), 200
/home/mochi/pros/pythonBackend3_mochi/app.py:324:    _experiment_state["active"] = False
/home/mochi/pros/pythonBackend3_mochi/app.py:456:    doc = db.experiment_logs.find_one({}, sort=[("timestamp", -1)])
/home/mochi/pros/pythonBackend3_mochi/app.py:604:    suffix = _experiment_state.get("collection_suffix", "")
/home/mochi/pros/pythonBackend3_mochi/app.py:605:    col    = f"experiment_logs{suffix}" if suffix else "experiment_logs"
/home/mochi/pros/pythonBackend3_mochi/app.py:609:    data["experiment_mode"]   = _experiment_state.get("mode",              "baseline")
/home/mochi/pros/pythonBackend3_mochi/app.py:610:    data["ablation_mode"]     = _experiment_state.get("ablation_mode",     "full")
/home/mochi/pros/pythonBackend3_mochi/app.py:611:    data["collection_suffix"] = _experiment_state.get("collection_suffix", "")
/home/mochi/pros/pythonBackend3_mochi/app.py:637:def _process_predict(episode_id: str, data: dict):
/home/mochi/pros/pythonBackend3_mochi/app.py:691:    data["experiment_mode"]   = _experiment_state.get("mode",              "baseline")
/home/mochi/pros/pythonBackend3_mochi/app.py:692:    data["ablation_mode"]     = _experiment_state.get("ablation_mode",     "full")
/home/mochi/pros/pythonBackend3_mochi/app.py:693:    data["collection_suffix"] = _experiment_state.get("collection_suffix", "")
/home/mochi/pros/pythonBackend3_mochi/app.py:929:        db.object_events.insert_one({"user": user_id, "object": object_name,
/home/mochi/pros/pythonBackend3_mochi/app.py:984:        db.navigation_logs.insert_one({
/home/mochi/pros/pythonBackend3_mochi/app.py:1005:    port = int(getattr(CONFIG, "FLASK_PORT", 5000))
    with _vlm_lock:
        db = mongo_client[db_name]

        perception.db           = db
        perception.col_scene    = db.scene_snapshots
        perception.col_dynamic  = db.dynamic_objects
        perception.col_obs      = db.observation_logs
        perception.col_activity = db.activity_sequences
        perception.col_user_aff = db.user_spatial_affinity
        perception.col_aff_hist = db.affinity_history
        perception._bulk_buf    = perception._bulk_buf.__class__(db.dynamic_objects)

        scene_engine.db           = db
        scene_engine.col_scene    = db.scene_snapshots
        scene_engine.col_affinity = db.affinity_matrix
        scene_engine.col_hist     = db.affinity_history
        scene_engine.col_user_aff = db.user_spatial_affinity

        observation_store.db      = db
        observation_store.col_obs = db.observation_logs
        observation_store.col_seq = db.activity_sequences

        habit_learner.db              = db
        habit_learner.col_transitions = db.transition_counts
        habit_learner.col_obs         = db.observation_logs

        skill_manager.db = db

        proposal_manager.db  = db
        proposal_manager.col = db.service_proposals

        reactive_service.db  = db
        proactive_service.db = db

    print(f"[App] Switched DB → {db_name}")


@app.route("/ready", methods=["GET"])
def ready():
    status = scene_engine.status()
    return jsonify({
        "ready":          status["ready"],
        "zone_count":     status["zone_count"],
        "affinity_count": status["affinity_count"],
        "zones":          status["zones"],
    }), 200


@app.route("/start_experiment", methods=["POST"])
def start_experiment():
    data    = request.get_json() or {}
    db_name = data.get("db_name", CONFIG.DB_NAME)
    _switch_db(db_name)
    _experiment_state["mode"]              = data.get("experiment_mode",   "baseline")
    _experiment_state["ablation_mode"]     = data.get("ablation_mode",     "full")
    _experiment_state["collection_suffix"] = data.get("collection_suffix", "")
    _experiment_state["active"]            = True

    with _dynamic_sync_lock:
        _dynamic_sync_seen_labels.clear()

    print(f"[Experiment] START mode={_experiment_state['mode']} "
          f"db={db_name} suffix='{_experiment_state['collection_suffix']}'")
    return jsonify({"status": "ok", **_experiment_state}), 200




@app.route("/set_demo_mode", methods=["POST"])
def set_demo_mode():
    global _is_demo
    data     = request.get_json() or {}
    _is_demo = bool(data.get("is_demo", False))
    print(f"[App] Demo mode → {_is_demo}")
    return jsonify({"status": "ok", "is_demo": _is_demo}), 200

@app.route("/experiment_done", methods=["POST"])
def experiment_done():
    max_wait, poll, waited = 300.0, 1.0, 0.0
    while waited < max_wait:
        if _predict_queue.empty() and not _processing_event.is_set():
            break
        time.sleep(poll)
        waited += poll
    _experiment_state["active"] = False
    print(f"[Experiment] DONE waited={waited:.1f}s")
    return jsonify({"status": "done", "waited_seconds": round(waited, 1)}), 200


@app.route("/nav_target",  methods=["GET"])
def get_nav_target():
@app.route("/demo/current_scene", methods=["GET"])
def demo_current_scene():
    return jsonify(_demo_state), 200


@app.route("/demo/scene_done", methods=["POST"])
def demo_scene_done():
    _demo_state["scene_done"] = True
    return jsonify({"status": "ok"}), 200


@app.route("/demo/wait_scene_done", methods=["GET"])
def demo_wait_scene_done():
    return jsonify({"done":  _demo_state["scene_done"],
                    "scene": _demo_state["current_scene"]}), 200


@app.route("/demo/speaking", methods=["POST"])
def demo_speaking():
    _speaking_state["who"] = request.get_json().get("who", "none")
    return jsonify({"ok": True}), 200


@app.route("/demo/speaking_state", methods=["GET"])
def demo_speaking_state():
    return jsonify(_speaking_state), 200


@app.route("/demo/mami_status", methods=["GET"])
def demo_mami_status():
    return jsonify({
        "is_listening": _speaking_state["who"] == "user",
        "current_user": _demo_state.get("scene_user", ""),
    }), 200


@app.route("/predict", methods=["POST"])
def predict():
    data = request.get_json()
    if not data:
        return jsonify({"error": "No data received"}), 400

    episode_id = data.get("episode_id") or str(uuid.uuid4())

    suffix = _experiment_state.get("collection_suffix", "")
    col    = f"experiment_logs{suffix}" if suffix else "experiment_logs"
    if db[col].find_one({"episode_id": episode_id}, {"_id": 1}):
        return jsonify({"status": "ok", "episode_id": episode_id, "cached": True}), 200

    data["experiment_mode"]   = _experiment_state.get("mode",              "baseline")
    data["ablation_mode"]     = _experiment_state.get("ablation_mode",     "full")
    data["collection_suffix"] = _experiment_state.get("collection_suffix", "")

    print(f"[Predict] vday={data.get('virtual_day')} vhour={data.get('virtual_hour')} "
          f"user={data.get('userID')} mode={data['experiment_mode']}", flush=True)

    _predict_queue.put((episode_id, data))
    return jsonify({"status": "queued", "episode_id": episode_id}), 200


def _predict_worker():
    while True:
        try:
            episode_id, data = _predict_queue.get(timeout=1)
            _processing_event.set()
            try:
                _process_predict(episode_id, data)
            except Exception as e:
                import traceback
                print(f"[PredictWorker] {e}\n{traceback.format_exc()}")
            finally:
                _processing_event.clear()
                _predict_queue.task_done()
        except _queue.Empty:
            continue


def _process_predict(episode_id: str, data: dict):
    image_list   = data.get("image_list", [])
    hint_user_id = data.get("userID", "Unknown_User")
    activity     = data.get("activity", "")
    user_pos_raw = data.get("user_pos")
    user_fwd_raw = data.get("user_forward")
    source_nodes = data.get("source_nodes", [])
    room_name    = data.get("room_name", "")

    vt           = _parse_virtual_time(data)
    virtual_hour = vt["virtual_hour"]
    virtual_day  = vt["virtual_day"]
    time_slot    = vt["time_slot"]
    virtual_date = vt["virtual_date"]

    if not room_name and source_nodes:
        first_node = source_nodes[0].split("_b")[0]
        cam_idx    = first_node.rfind("_Cam")
        room_name  = first_node[:cam_idx] if cam_idx > 0 else first_node

    if not image_list:
        return

    est_pos = None
    if user_pos_raw:
        est_pos = {"x": float(user_pos_raw.get("x", 0)),
                   "z": float(user_pos_raw.get("z", 0))}


[output truncated; dedicated artifact retains full output where applicable]
```

## 2026-08-19T09:16:02+08:00

- PWD: `/home/mochi`
- Command: `bash -lc test\ -e\ /home/mochi/pros/pythonBackend3_mochi/modules/multi_person/scene_aggregator.py\ \&\&\ echo\ UNEXPECTED_PARTIAL\ \|\|\ echo\ NO_PARTIAL\;\ sed\ -n\ \'20\,45p\'\ /home/mochi/pros/pythonBackend3_mochi/app.py\;\ sed\ -n\ \'180\,215p\'\ /home/mochi/pros/pythonBackend3_mochi/app.py\;\ sed\ -n\ \'250\,280p\'\ /home/mochi/pros/pythonBackend3_mochi/app.py`
- Purpose: Verify failed atomic patch left no partial changes and inspect exact app initialization context
- Exit code: 0

```text
Failed to create stream fd: Operation not permitted
Failed to create stream fd: Operation not permitted
Failed to create stream fd: Operation not permitted
NO_PARTIAL
from sentence_transformers import SentenceTransformer

from config import Config

from modules.perception.perception_engine import PerceptionEngine
from modules.perception.scene_engine      import SceneEngine
from modules.memory.observation_store     import ObservationStore
from modules.memory.habit_learner         import HabitLearner
from modules.memory.skill_manager        import SkillManager
from modules.service.reactive_service     import ReactiveService
from modules.service.proactive_service    import ProactiveService
from modules.service.proposal_manager     import ProposalManager
from modules.utils.classifier             import ObjectClassifier, BASE_FURNITURE_KEYWORDS, OBJECT_CATEGORIES

try:
    import yaml as _yaml
    _YAML_OK = True
except ImportError:
    _YAML_OK = False


def _load_yaml(path: str) -> dict:
    if _YAML_OK and os.path.exists(path):
        with open(path) as f:
            return _yaml.safe_load(f) or {}
    return {}
scene_engine = SceneEngine(
    db=db, ollama_url=CONFIG.OLLAMA_URL,
    sbert_model=sbert_model,
    ontology=_ontology_compat,
    system_cfg=_sys_cfg_compat,
    behavior_labels=behavior_labels,
)

perception = PerceptionEngine(
    db=db, ollama_url=CONFIG.OLLAMA_URL,
    vlm_model=CONFIG.VLM_MODEL,
    sbert_model=sbert_model,
    scene_engine=scene_engine,
)

skill_manager     = SkillManager(db_client=mongo_client, ollama_url=CONFIG.OLLAMA_URL,
                                 model_name=CONFIG.LLM_MODEL, db_name=CONFIG.DB_NAME)
observation_store = ObservationStore(db=db)
habit_learner     = HabitLearner(db=db, skill_manager=skill_manager)
proposal_manager  = ProposalManager(db=db)
proactive_service = ProactiveService(db=db, habit_learner=habit_learner,
                                     proposal_manager=proposal_manager,
                                     ollama_url=CONFIG.OLLAMA_URL, llm_model=CONFIG.LLM_MODEL)
reactive_service  = ReactiveService(db=db, skill_manager=skill_manager,
                                    ollama_url=CONFIG.OLLAMA_URL, llm_model=CONFIG.LLM_MODEL)
classifier        = ObjectClassifier(db)
classifier.start()
atexit.register(perception.shutdown)

_vlm_lock         = threading.Lock()
_predict_queue    = _queue.Queue()
_processing_event = threading.Event()

_robot_state      = {"nav_target": None, "nav_label": "", "last_answer": "", "highlight": ""}
_demo_state       = {"current_scene": 0, "scene_done": False, "scene_user": ""}
_speaking_state   = {"who": "none"}
        perception._bulk_buf    = perception._bulk_buf.__class__(db.dynamic_objects)

        scene_engine.db           = db
        scene_engine.col_scene    = db.scene_snapshots
        scene_engine.col_affinity = db.affinity_matrix
        scene_engine.col_hist     = db.affinity_history
        scene_engine.col_user_aff = db.user_spatial_affinity

        observation_store.db      = db
        observation_store.col_obs = db.observation_logs
        observation_store.col_seq = db.activity_sequences

        habit_learner.db              = db
        habit_learner.col_transitions = db.transition_counts
        habit_learner.col_obs         = db.observation_logs

        skill_manager.db = db

        proposal_manager.db  = db
        proposal_manager.col = db.service_proposals

        reactive_service.db  = db
        proactive_service.db = db

    print(f"[App] Switched DB → {db_name}")


@app.route("/ready", methods=["GET"])
def ready():
    status = scene_engine.status()
    return jsonify({
```

## 2026-08-19T09:17:16+08:00

- PWD: `/home/mochi`
- Command: `rg -n localhost:5000\|127\\.0\\.0\\.1:5000 /home/mochi/pros/env3_mochi/Assets --glob \*.cs`
- Purpose: Enumerate every hard-coded Wenny port reference in the Mochi Unity copy before replacement
- Exit code: 0

```text
/home/mochi/pros/env3_mochi/Assets/VirtualCameraBrain.cs:9:    const string PREDICT_URL    = "http://127.0.0.1:5000/predict";
/home/mochi/pros/env3_mochi/Assets/SceneSyncManager.cs:11:    public string apiEndpoint = "http://localhost:5000/scene";
/home/mochi/pros/env3_mochi/Assets/ExperimentRunner.cs:102:    const string BACKEND_URL           = "http://localhost:5000";
/home/mochi/pros/env3_mochi/Assets/DynamicSyncManager.cs:20:    const string BACKEND_URL          = "http://localhost:5000";
/home/mochi/pros/env3_mochi/Assets/UserEntity.cs:70:    public string backendUrl = "http://localhost:5000";
/home/mochi/pros/env3_mochi/Assets/ui and nav/HighlightManager.cs:14:    public string backendUrl   = "http://localhost:5000";
/home/mochi/pros/env3_mochi/Assets/ui and nav/RobotBubble.cs:9:    public string backendUrl   = "http://localhost:5000";
/home/mochi/pros/env3_mochi/Assets/ui and nav/DialogueInput.cs:10:    public string backendUrl = "http://localhost:5000";
/home/mochi/pros/env3_mochi/Assets/ui and nav/PickupController.cs:29:    public string backendUrl = "http://localhost:5000";
```

## 2026-08-19T09:18:42+08:00

- PWD: `/home/mochi`
- Command: `bash -lc git\ -C\ /home/mochi/pros/env3\ rev-parse\ HEAD\ \>\ /home/mochi/pros/MOCHI_MULTI_PERSON_001/00_environment/wenny_unity_commit.txt\;\ git\ -C\ /home/mochi/pros/env3\ status\ --short\ \>\ /home/mochi/pros/MOCHI_MULTI_PERSON_001/00_environment/wenny_unity_status_before.txt\;\ git\ -C\ /home/mochi/pros/pythonBackend3\ rev-parse\ HEAD\ \>\ /home/mochi/pros/MOCHI_MULTI_PERSON_001/00_environment/wenny_backend_commit.txt\;\ git\ -C\ /home/mochi/pros/pythonBackend3\ status\ --short\ \>\ /home/mochi/pros/MOCHI_MULTI_PERSON_001/00_environment/wenny_backend_status_before.txt\;\ date\ --iso-8601=seconds\ \>\ /home/mochi/pros/MOCHI_MULTI_PERSON_001/00_environment/copy_timestamp.txt`
- Purpose: Save immutable pre-copy Wenny commit and dirty-state evidence into Mochi environment records
- Exit code: 0

```text
Failed to create stream fd: Operation not permitted
Failed to create stream fd: Operation not permitted
Failed to create stream fd: Operation not permitted
```

## 2026-08-19T09:19:36+08:00

- PWD: `/home/mochi`
- Command: `bash -lc chmod\ +x\ /home/mochi/pros/start_backend3_mochi.sh\ /home/mochi/pros/start_env3_mochi.sh\ /home/mochi/pros/mochi_logged_command.sh\;\ cd\ /home/mochi/pros/pythonBackend3_mochi\;\ /home/mochi/miniconda3/envs/backend3/bin/python\ -m\ py_compile\ config.py\ app.py\ modules/multi_person/scene_aggregator.py\;\ /home/mochi/miniconda3/envs/backend3/bin/python\ -m\ unittest\ -v\ tests.test_scene_aggregator`
- Purpose: Run Mochi backend syntax checks and deterministic multi-person aggregator unit tests
- Exit code: 1

```text
Failed to create stream fd: Operation not permitted
Failed to create stream fd: Operation not permitted
Failed to create stream fd: Operation not permitted
test_scene_aggregator (unittest.loader._FailedTest.test_scene_aggregator) ... ERROR

======================================================================
ERROR: test_scene_aggregator (unittest.loader._FailedTest.test_scene_aggregator)
----------------------------------------------------------------------
ImportError: Failed to import test module: test_scene_aggregator
Traceback (most recent call last):
  File "/home/mochi/miniconda3/envs/backend3/lib/python3.11/unittest/loader.py", line 162, in loadTestsFromName
    module = __import__(module_name)
             ^^^^^^^^^^^^^^^^^^^^^^^
ModuleNotFoundError: No module named 'tests.test_scene_aggregator'


----------------------------------------------------------------------
Ran 1 test in 0.000s

FAILED (errors=1)
```

## 2026-08-19T09:19:46+08:00

- PWD: `/home/mochi/pros/pythonBackend3_mochi`
- Command: `/home/mochi/miniconda3/envs/backend3/bin/python -m unittest -v tests.test_scene_aggregator`
- Purpose: Re-run deterministic aggregator unit tests after making the tests directory importable
- Exit code: 0

```text
test_different_room (tests.test_scene_aggregator.AggregatorTests.test_different_room) ... ok
test_does_not_pair_outside_window (tests.test_scene_aggregator.AggregatorTests.test_does_not_pair_outside_window) ... ok
test_pairs_within_window_and_preserves_identity (tests.test_scene_aggregator.AggregatorTests.test_pairs_within_window_and_preserves_identity) ... ok
test_same_action_same_room (tests.test_scene_aggregator.AggregatorTests.test_same_action_same_room) ... ok

----------------------------------------------------------------------
Ran 4 tests in 0.000s

OK
```

## 2026-08-19T09:20:56+08:00

- PWD: `/home/mochi/pros/pythonBackend3_mochi`
- Command: `Inspect\ evaluation\ logging\ keys\ before\ wiring\ scene\ metrics`
- Purpose: rg -n "episode_id|ground_truth" modules/perception_engine.py app.py
- Exit code: 127

```text
/home/mochi/pros/mochi_logged_command.sh: line 9: Inspect evaluation logging keys before wiring scene metrics: command not found
```

## 2026-08-19T09:21:04+08:00

- PWD: `/home/mochi/pros/pythonBackend3_mochi`
- Command: `rg -n episode_id\|ground_truth modules/perception_engine.py app.py`
- Purpose: Inspect evaluation logging keys before wiring scene metrics
- Exit code: 2

```text
rg: modules/perception_engine.py: No such file or directory (os error 2)
app.py:608:    episode_id = data.get("episode_id") or str(uuid.uuid4())
app.py:612:    if db[col].find_one({"episode_id": episode_id}, {"_id": 1}):
app.py:613:        return jsonify({"status": "ok", "episode_id": episode_id, "cached": True}), 200
app.py:622:    _predict_queue.put((episode_id, data))
app.py:623:    return jsonify({"status": "queued", "episode_id": episode_id}), 200
app.py:629:            episode_id, data = _predict_queue.get(timeout=1)
app.py:632:                _process_predict(episode_id, data)
app.py:643:def _process_predict(episode_id: str, data: dict):
app.py:723:        "episode_id": episode_id,
```

## 2026-08-19T09:21:10+08:00

- PWD: `/home/mochi/pros/pythonBackend3_mochi`
- Command: `rg -n class\ PerceptionEngine\|ground_truth\|episode_id . --glob \*.py`
- Purpose: Locate perception engine implementation and its evaluation fields
- Exit code: 0

```text
./tools/llm_reason.py:30:        {"ground_truth": {"$exists": True, "$ne": ""}},
./tools/llm_reason.py:31:        {"episode_id": 1, "user": 1, "ground_truth": 1, "spatial_action": 1,
./tools/llm_reason.py:39:    print(f"Total episodes with ground_truth: {len(docs)}")
./tools/llm_reason.py:44:        gt   = normalize_gt(d.get("ground_truth", ""))
./tools/llm_reason.py:65:    print("\nConfusion pairs (ground_truth -> predicted), sorted by frequency:")
./tools/llm_reason.py:77:            print(f"\n  [{i}] episode_id={d.get('episode_id','')} "
./tools/check_system.py:74:                   d.get("ground_truth", "")
./tools/check_system.py:79:                {}, {"spatial_action":1,"vlm_output":1,"ground_truth":1}
./tools/check_system.py:84:                   d.get("ground_truth", "")
./tools/check_system.py:104:                gt      = d.get("ground_truth", "?")
./tools/check_system.py:122:                   d.get("ground_truth", "")
./tools/check_system.py:132:                gt_cnt = Counter(d.get("ground_truth", "?") for d in wrong)
./tools/check_system.py:136:                        for d in wrong if d.get("ground_truth") == gt_l
./tools/check_system.py:242:            {"ground_truth": {"$exists": True, "$ne": ""}},
./tools/check_system.py:243:            {"ground_truth":1,"spatial_action":1,"vlm_output":1,
./tools/check_system.py:258:           d.get("ground_truth", "")
./tools/check_system.py:281:        docs_label = [d for d in all_docs_combined if d.get("ground_truth") == label]
./tools/check_system.py:382:            {}, {"spatial_action":1,"vlm_output":1,"ground_truth":1}
./tools/check_system.py:388:               d.get("ground_truth", "")
./analysis/exp3_modality_ablation.py:129:        gt      = normalize_gt(doc.get("ground_truth", ""))
./analysis/exp3_modality_ablation.py:134:        # ── Use insert_one instead of upsert to avoid episode_id collision ──
./analysis/exp3_modality_ablation.py:138:            "ground_truth":  gt,
./analysis/exp3_modality_ablation.py:150:            tot  = sum(1 for d in docs[:i+1] if d.get("ground_truth") in ADL_LABELS)
./analysis/exp3_modality_ablation.py:152:                       if normalize_gt(d.get("ground_truth", "")) == p
./analysis/exp3_modality_ablation.py:153:                       and d.get("ground_truth") in ADL_LABELS)
./analysis/exp3_modality_ablation.py:162:        {"ground_truth": {"$exists": True, "$ne": ""},
./analysis/exp3_modality_ablation.py:167:        d["ground_truth"] = normalize_gt(d.get("ground_truth", ""))
./analysis/exp4_behavior_pattern.py:88:        actual = d.get("ground_truth", "")  # DB field name; displayed as "Actual"
./analysis/exp2_har_corruption.py:34:        gt = d.get("ground_truth", "")
./analysis/exp1_har_baseline.py:25:    gt_labels   = [l for l in ADL_LABELS if any(d.get("ground_truth") == l for d in docs)]
./analysis/exp1_har_baseline.py:33:        gt   = d.get("ground_truth", "")
./analysis/exp1_har_baseline.py:90:    labels_a = [l for l in ADL_LABELS if any(d.get("ground_truth") == l for d in docs_a)]
./analysis/exp1_har_baseline.py:96:            ld = [d for d in docs if d.get("ground_truth") == label]
./analysis/exp_config.py:101:        {"ground_truth": {"$exists": True, "$ne": ""},
./analysis/exp_config.py:105:        d["ground_truth"] = normalize_gt(d.get("ground_truth", ""))
./analysis/exp_config.py:117:        gt = d.get("ground_truth", "")
./analysis/diagnose_laying_eating_confusion.py:23:# (ground_truth, predicted) pairs to investigate
./analysis/diagnose_laying_eating_confusion.py:34:        if d.get("ground_truth") == gt_label and d.get("_pred") == pred_label
./modules/multi_person/scene_aggregator.py:32:        event = {"episode_id": observation.get("episode_id", ""),
./modules/multi_person/scene_aggregator.py:40:                pending_id = observation.get("episode_id") or uuid.uuid4().hex
./modules/multi_person/scene_aggregator.py:87:        source_ids = sorted(x for x in (first["episode_id"], second["episode_id"]) if x)
./modules/multi_person/scene_aggregator.py:90:            "source_episode_ids": source_ids,
./modules/multi_person/scene_aggregator.py:99:            {"source_episode_ids": source_ids}, {"$setOnInsert": doc}, upsert=True)
./modules/perception/perception_engine.py:120:def normalize_ground_truth(label):
./modules/perception/perception_engine.py:260:class PerceptionEngine:
./modules/perception/perception_engine.py:355:    def _save_vlm_debug_image(self, img_b64, episode_id, ground_truth,
./modules/perception/perception_engine.py:362:            gt_clean  = (ground_truth or "Unknown").replace(" ", "")
./modules/perception/perception_engine.py:364:            fname     = f"{episode_id}_{gt_clean}_{uid_clean}_f{frame_idx}.jpg"
./modules/perception/perception_engine.py:722:                               interacting_items, ground_truth_raw,
./modules/perception/perception_engine.py:725:        ground_truth = normalize_ground_truth(ground_truth_raw)
./modules/perception/perception_engine.py:726:        predicted    = normalize_ground_truth(spatial_action)
./modules/perception/perception_engine.py:727:        correct      = (ground_truth == predicted) if ground_truth else None
./modules/perception/perception_engine.py:731:                "episode_id":         payload.get("episode_id", ""),
./modules/perception/perception_engine.py:735:                "ground_truth":       ground_truth,
./modules/perception/perception_engine.py:736:                "ground_truth_raw":   ground_truth_raw,
./modules/perception/perception_engine.py:802:        ground_truth_activity = payload.get("activity", None)
./modules/perception/perception_engine.py:803:        episode_id            = payload.get("episode_id", "unknown")
./modules/perception/perception_engine.py:842:                        img_b64, episode_id=episode_id,
./modules/perception/perception_engine.py:843:                        ground_truth=ground_truth_activity,
./modules/perception/perception_engine.py:901:        if ground_truth_activity:
./modules/perception/perception_engine.py:908:                ground_truth_raw=ground_truth_activity,
./app.py:608:    episode_id = data.get("episode_id") or str(uuid.uuid4())
./app.py:612:    if db[col].find_one({"episode_id": episode_id}, {"_id": 1}):
./app.py:613:        return jsonify({"status": "ok", "episode_id": episode_id, "cached": True}), 200
./app.py:622:    _predict_queue.put((episode_id, data))
./app.py:623:    return jsonify({"status": "queued", "episode_id": episode_id}), 200
./app.py:629:            episode_id, data = _predict_queue.get(timeout=1)
./app.py:632:                _process_predict(episode_id, data)
./app.py:643:def _process_predict(episode_id: str, data: dict):
./app.py:723:        "episode_id": episode_id,
./tests/test_scene_aggregator.py:24:    return {"episode_id": episode, "user_id": user, "virtual_day": 1,
```

## 2026-08-19T09:21:14+08:00

- PWD: `/home/mochi/pros/pythonBackend3_mochi`
- Command: `sed -n 600\,750p app.py`
- Purpose: Review prediction and aggregation integration before minimal patch
- Exit code: 0

```text


@app.route("/predict", methods=["POST"])
def predict():
    data = request.get_json()
    if not data:
        return jsonify({"error": "No data received"}), 400

    episode_id = data.get("episode_id") or str(uuid.uuid4())

    suffix = _experiment_state.get("collection_suffix", "")
    col    = f"experiment_logs{suffix}" if suffix else "experiment_logs"
    if db[col].find_one({"episode_id": episode_id}, {"_id": 1}):
        return jsonify({"status": "ok", "episode_id": episode_id, "cached": True}), 200

    data["experiment_mode"]   = _experiment_state.get("mode",              "baseline")
    data["ablation_mode"]     = _experiment_state.get("ablation_mode",     "full")
    data["collection_suffix"] = _experiment_state.get("collection_suffix", "")

    print(f"[Predict] vday={data.get('virtual_day')} vhour={data.get('virtual_hour')} "
          f"user={data.get('userID')} mode={data['experiment_mode']}", flush=True)

    _predict_queue.put((episode_id, data))
    return jsonify({"status": "queued", "episode_id": episode_id}), 200


def _predict_worker():
    while True:
        try:
            episode_id, data = _predict_queue.get(timeout=1)
            _processing_event.set()
            try:
                _process_predict(episode_id, data)
            except Exception as e:
                import traceback
                print(f"[PredictWorker] {e}\n{traceback.format_exc()}")
            finally:
                _processing_event.clear()
                _predict_queue.task_done()
        except _queue.Empty:
            continue


def _process_predict(episode_id: str, data: dict):
    image_list   = data.get("image_list", [])
    hint_user_id = data.get("userID", "Unknown_User")
    activity     = data.get("activity", "")
    user_pos_raw = data.get("user_pos")
    user_fwd_raw = data.get("user_forward")
    source_nodes = data.get("source_nodes", [])
    room_name    = data.get("room_name", "")

    vt           = _parse_virtual_time(data)
    virtual_hour = vt["virtual_hour"]
    virtual_day  = vt["virtual_day"]
    time_slot    = vt["time_slot"]
    virtual_date = vt["virtual_date"]

    if not room_name and source_nodes:
        first_node = source_nodes[0].split("_b")[0]
        cam_idx    = first_node.rfind("_Cam")
        room_name  = first_node[:cam_idx] if cam_idx > 0 else first_node

    if not image_list:
        return

    est_pos = None
    if user_pos_raw:
        est_pos = {"x": float(user_pos_raw.get("x", 0)),
                   "y": float(user_pos_raw.get("y", 0)),
                   "z": float(user_pos_raw.get("z", 0))}

    est_forward = None
    if user_fwd_raw:
        est_forward = {"x": float(user_fwd_raw.get("x", 0)),
                       "y": float(user_fwd_raw.get("y", 0)),
                       "z": float(user_fwd_raw.get("z", 0))}

    if est_forward is None and hint_user_id:
        pos_doc = db.user_positions.find_one({"user_id": hint_user_id})
        if pos_doc and pos_doc.get("forward"):
            fwd = pos_doc["forward"]
            if isinstance(fwd, list) and len(fwd) >= 3:
                est_forward = {"x": fwd[0], "y": 0.0, "z": fwd[2]}
            elif isinstance(fwd, dict):
                est_forward = {"x": float(fwd.get("x", 0)), "y": 0.0,
                               "z": float(fwd.get("z", 0))}

    if est_pos and hint_user_id:
        db.user_positions.update_one(
            {"user_id": hint_user_id},
            {"$set": {"user_id": hint_user_id, "x": est_pos["x"], "z": est_pos["z"],
                      "room": room_name, "forward": est_forward,
                      "updated_at": datetime.datetime.utcnow()}},
            upsert=True)

    data["room_name"]         = room_name
    data["user_forward"]      = est_forward
    data["experiment_mode"]   = _experiment_state.get("mode",              "baseline")
    data["ablation_mode"]     = _experiment_state.get("ablation_mode",     "full")
    data["collection_suffix"] = _experiment_state.get("collection_suffix", "")

    _wait_for_scene(max_wait=12.0)

    with _vlm_lock:
        t0     = time.time()
        result = perception.analyze_action_burst(data)
        vlm_ms = int((time.time() - t0) * 1000)

    _user_id       = result.get("user", "") or hint_user_id
    _exp_mode      = result.get("experiment_mode", "baseline")
    spatial_action = result.get("spatial_action") or result.get("action", "Unknown")
    zone_label     = result.get("zone_label") or ""

    print(f"[VLM] spatial={spatial_action} | {vlm_ms}ms "
          f"day={virtual_day} slot={time_slot} mode={_exp_mode}")

    if spatial_action in ("none", "", "Unknown"):
        return

    held_doc = db.object_events.find_one(
        {"user": _user_id, "putdown_time": None}, sort=[("pickup_time", -1)])
    multi_person_aggregator.ingest({
        "episode_id": episode_id,
        "user_id": _user_id,
        "action": spatial_action,
        "confidence": (result.get("confidence") or result.get("spatial_confidence")
                       or result.get("vlm_confidence") or 0.0),
        "virtual_day": virtual_day,
        "virtual_hour": virtual_hour,
        "timestamp": data.get("t_capture") or datetime.datetime.utcnow(),
        "room": result.get("room") or room_name,
        "zone": zone_label,
        "position": est_pos or {},
        "forward": est_forward or {},
        "held_object": held_doc.get("object", "none") if held_doc else "none",
    })

    NO_RECORD = {"Walking", "Standing", "StandUp", "PickingUp", "PuttingDown"}

    if zone_label and spatial_action not in NO_RECORD and _exp_mode == "baseline" and not _is_demo:
        pos_xy = [(est_pos["x"] if est_pos else 0) / 10.0,
                  (est_pos["z"] if est_pos else 0) / 10.0]
        observation_store.record(
            user_id=_user_id, action=spatial_action,
            zone_name=zone_label, instance=zone_label,
            time_slot=time_slot,
            interacting_items=result.get("items", []),
            spatial_relations=result.get("spatial_relations", {}),
            pos_xy=pos_xy, room=result.get("room", ""),
            raw_desc=result.get("result", {}).get("context", ""),
```

## 2026-08-19T09:21:25+08:00

- PWD: `/home/mochi/pros/pythonBackend3_mochi`
- Command: `sed -n 105\,155p modules/multi_person/scene_aggregator.py`
- Purpose: Inspect normalized person schema for metric metadata patch
- Exit code: 0

```text
            "action": obs.get("action") or obs.get("spatial_action") or "Unknown",
            "confidence": float(obs.get("confidence", 0.0) or 0.0),
            "room": obs.get("room") or obs.get("room_name") or "",
            "zone": obs.get("zone") or obs.get("zone_label") or "",
            "position": self._vector(obs.get("position") or obs.get("user_pos") or {}),
            "forward": self._vector(obs.get("forward") or obs.get("user_forward") or {}),
            "held_object": obs.get("held_object") or obs.get("held_event") or "none",
        }

    @staticmethod
    def _vector(value):
        if isinstance(value, (list, tuple)):
            return {"x": float(value[0]) if len(value) else 0.0,
                    "y": float(value[1]) if len(value) > 2 else 0.0,
                    "z": float(value[2] if len(value) > 2 else value[1]) if len(value) > 1 else 0.0}
        return {"x": float(value.get("x", 0.0)), "y": float(value.get("y", 0.0)),
                "z": float(value.get("z", 0.0))}

    def _relations(self, p1, p2):
        delta = {axis: p2["position"][axis] - p1["position"][axis]
                 for axis in ("x", "y", "z")}
        distance = math.sqrt(sum(v * v for v in delta.values()))
        p1_facing = self._faces(p1["forward"], delta)
        p2_facing = self._faces(p2["forward"], {k: -v for k, v in delta.items()})
        facing = {p1["user_id"]: p1_facing, p2["user_id"]: p2_facing}
        return {"same_room": bool(p1["room"] and p1["room"] == p2["room"]),
                "same_zone": bool(p1["zone"] and p1["zone"] == p2["zone"]),
                "euclidean_distance": round(distance, 4), "facing": facing,
                "mom_facing_dad": facing.get("User_Mom", False),
                "dad_facing_mom": facing.get("User_Dad", False),
                "facing_each_other": p1_facing and p2_facing}

    def _faces(self, forward, target):
        fx, fz, tx, tz = forward["x"], forward["z"], target["x"], target["z"]
        fn, tn = math.hypot(fx, fz), math.hypot(tx, tz)
        return bool(fn >= 1e-6 and tn >= 1e-6 and
                    (fx * tx + fz * tz) / (fn * tn) >= self.facing_cosine_threshold)

    @staticmethod
    def _summary(people, relations):
        a, b = people
        if relations["same_room"]:
            return f"{a['user_id']} is {a['action']} and {b['user_id']} is {b['action']} in {a['room']}."
        return f"{a['user_id']} is {a['action']} in {a['room']}; {b['user_id']} is {b['action']} in {b['room']}."
```

## 2026-08-19T09:21:38+08:00

- PWD: `/home/mochi/pros/pythonBackend3_mochi`
- Command: `bash -lc find\ /home/mochi/pros/MOCHI_MULTI_PERSON_001\ -maxdepth\ 2\ -type\ f\ -printf\ \"%P\\n\"\ \|\ sort\;\ printf\ \"\\nBackend\ changed\ paths:\\n\"\;\ PATH=/home/mochi/pros/shared/tools/git-lfs/usr/bin:\$PATH\ git\ status\ --short\;\ printf\ \"\\nUnity\ changed\ paths:\\n\"\;\ cd\ /home/mochi/pros/env3_mochi\;\ PATH=/home/mochi/pros/shared/tools/git-lfs/usr/bin:\$PATH\ git\ status\ --short`
- Purpose: Inventory Mochi implementation and report artifacts before documentation pass
- Exit code: 0

```text
Failed to create stream fd: Operation not permitted
Failed to create stream fd: Operation not permitted
Failed to create stream fd: Operation not permitted
.mochi_active
00_environment/copy_timestamp.txt
00_environment/wenny_backend_commit.txt
00_environment/wenny_backend_status_before.txt
00_environment/wenny_unity_commit.txt
00_environment/wenny_unity_status_before.txt
COMMAND_HISTORY.md
COMMAND_HISTORY.sh

Backend changed paths:
 M analysis/results/exp1_confusion_matrix_semantic.png
 M analysis/results/exp1_confusion_matrix_vlm.png
 M analysis/results/exp1_system_comparison.png
 M analysis/results/exp2_accuracy_drop.png
 M analysis/results/exp2_summary.txt
 M analysis/results/exp3_ablation_bar.png
 M analysis/results/exp3_summary.txt
 M analysis/results/exp4_actual_scheduled.png
 M analysis/results/exp4_shared_vs_exclusive.png
 M analysis/results/exp4_stacked_eating_highlight.png
 M analysis/results/exp4_summary.txt
 M app.py
 M config.py
 M debug_images/unknown_Cleaning_User_Mom_f0.jpg
 M debug_images/unknown_Cleaning_User_Mom_f1.jpg
 M debug_images/unknown_Cleaning_User_Mom_f2.jpg
 M debug_images/unknown_Cooking_User_Mom_f0.jpg
 M debug_images/unknown_Cooking_User_Mom_f1.jpg
 M debug_images/unknown_Drinking_User_Dad_f0.jpg
 M debug_images/unknown_Drinking_User_Dad_f1.jpg
 M debug_images/unknown_Drinking_User_Dad_f2.jpg
 M debug_images/unknown_Drinking_User_Mom_f0.jpg
 M debug_images/unknown_Drinking_User_Mom_f1.jpg
 M debug_images/unknown_Drinking_User_Mom_f2.jpg
 M debug_images/unknown_Eating_User_Dad_f0.jpg
 M debug_images/unknown_Eating_User_Dad_f1.jpg
 M debug_images/unknown_Eating_User_Dad_f2.jpg
 M debug_images/unknown_Eating_User_Mom_f0.jpg
 M debug_images/unknown_Eating_User_Mom_f1.jpg
 M debug_images/unknown_Eating_User_Mom_f2.jpg
 M debug_images/unknown_Laying_User_Dad_f0.jpg
 M debug_images/unknown_Laying_User_Dad_f1.jpg
 M debug_images/unknown_Laying_User_Mom_f0.jpg
 M debug_images/unknown_Laying_User_Mom_f1.jpg
 M debug_images/unknown_Opening_User_Mom_f0.jpg
 M debug_images/unknown_Opening_User_Mom_f1.jpg
 M debug_images/unknown_Opening_User_Mom_f2.jpg
 M debug_images/unknown_Reading_User_Mom_f0.jpg
 M debug_images/unknown_Reading_User_Mom_f1.jpg
 M debug_images/unknown_Reading_User_Mom_f2.jpg
 M debug_images/unknown_Typing_User_Dad_f0.jpg
 M debug_images/unknown_Typing_User_Dad_f1.jpg
 M debug_images/unknown_Typing_User_Dad_f2.jpg
 M debug_images/unknown_UsingPhone_User_Dad_f0.jpg
 M debug_images/unknown_UsingPhone_User_Dad_f1.jpg
 M debug_images/unknown_UsingPhone_User_Dad_f2.jpg
 M debug_images/unknown_UsingPhone_User_Mom_f0.jpg
 M debug_images/unknown_UsingPhone_User_Mom_f1.jpg
 M debug_images/unknown_UsingPhone_User_Mom_f2.jpg
 M debug_images/unknown_Watching_User_Dad_f0.jpg
 M debug_images/unknown_Watching_User_Dad_f1.jpg
 M debug_images/unknown_Watching_User_Dad_f2.jpg
 M debug_images/unknown_Watching_User_Mom_f0.jpg
 M debug_images/unknown_Watching_User_Mom_f1.jpg
 M debug_images/unknown_Watching_User_Mom_f2.jpg
?? MOCHI_BASELINE.md
?? environment.hpz2.yml
?? modules/multi_person/
?? requirements.hpz2.lock.txt
?? tests/

Unity changed paths:
 M Assets/DynamicSyncManager.cs
 M Assets/ExperimentRunner.cs
 M Assets/SceneSyncManager.cs
 M Assets/Scenes/SampleScene.unity
 M Assets/UserEntity.cs
 M Assets/VirtualCameraBrain.cs
 M "Assets/ui and nav/DialogueInput.cs"
 M "Assets/ui and nav/HighlightManager.cs"
 M "Assets/ui and nav/PickupController.cs"
 M "Assets/ui and nav/RobotBubble.cs"
?? Assets/Editor.meta
?? Assets/Editor/
?? Assets/ExperimentConfigs.meta
?? Assets/ExperimentConfigs/
?? CAMERA_FIX_REPORT.md
?? CAMERA_INSPECTION.txt
?? GAME_VIEW_VALIDATION.png
?? GAME_VIEW_VALIDATION.txt
?? MOCHI_BASELINE.md
```

## 2026-08-19T09:21:44+08:00

- PWD: `/home/mochi/pros/env3_mochi`
- Command: `rg -n MochiMom\|MochiDad\|momSpot_\|dadSpot_ Assets/ExperimentRunner.cs`
- Purpose: Extract Mochi schedules and spot definitions for schedule documentation
- Exit code: 0

```text
76:    public Transform momSpot_OpenKitchen;
77:    public Transform momSpot_CookKitchen;
78:    public Transform momSpot_EatDining;
79:    public Transform momSpot_EatSofa;
80:    public Transform momSpot_CleanKitchen;
81:    public Transform momSpot_CleanLiving;
82:    public Transform momSpot_ReadSofa;
83:    public Transform momSpot_ReadBedroom;
84:    public Transform momSpot_DrinkKitchen;
85:    public Transform momSpot_SeatedDrinkSofa;
86:    public Transform momSpot_LaySofa;
87:    public Transform momSpot_LayBed;
88:    public Transform momSpot_WatchSofa;
89:    public Transform momSpot_PhoneSofa;
92:    public Transform dadSpot_EatDining;
93:    public Transform dadSpot_EatSofa;
94:    public Transform dadSpot_TypingDesk;
95:    public Transform dadSpot_DrinkDesk;
96:    public Transform dadSpot_SeatedDrinkSofa;
97:    public Transform dadSpot_PhoneDesk;
98:    public Transform dadSpot_PhoneSofa;
99:    public Transform dadSpot_LaySofa;
100:    public Transform dadSpot_LayBed;
101:    public Transform dadSpot_WatchSofa;
286:        new BehaviorEvent { action="Opening",   animation="Opening",        virtualHour=7.0f,  spot=momSpot_OpenKitchen    },
287:        new BehaviorEvent { action="Cooking",   animation="Cooking",        virtualHour=7.3f,  spot=momSpot_CookKitchen    },
288:        new BehaviorEvent { action="Eating",    animation="Eating",         virtualHour=7.5f,  spot=momSpot_EatDining      },
289:        new BehaviorEvent { action="Cleaning",  animation="Cleaning",       virtualHour=8.0f,  spot=momSpot_CleanKitchen   },
290:        new BehaviorEvent { action="Reading",   animation="Reading",        virtualHour=10.0f, spot=momSpot_ReadSofa       },
291:        new BehaviorEvent { action="Drinking",  animation="Drinking",       virtualHour=10.5f, spot=momSpot_DrinkKitchen   },
292:        new BehaviorEvent { action="Eating",    animation="Eating",         virtualHour=12.0f, spot=momSpot_EatSofa        },
293:        new BehaviorEvent { action="Laying",    animation="Laying",         virtualHour=13.0f, spot=momSpot_LaySofa        },
294:        new BehaviorEvent { action="Cleaning",  animation="Cleaning",       virtualHour=15.0f, spot=momSpot_CleanLiving    },
295:        new BehaviorEvent { action="UsingPhone",animation="UsingPhone",     virtualHour=16.0f, spot=momSpot_PhoneSofa      },
296:        new BehaviorEvent { action="Cooking",   animation="Cooking",        virtualHour=18.0f, spot=momSpot_CookKitchen    },
297:        new BehaviorEvent { action="Eating",    animation="Eating",         virtualHour=18.5f, spot=momSpot_EatDining      },
298:        new BehaviorEvent { action="Watching",  animation="Watching",       virtualHour=19.5f, spot=momSpot_WatchSofa      },
299:        new BehaviorEvent { action="Drinking",  animation="SeatedDrinking", virtualHour=20.0f, spot=momSpot_SeatedDrinkSofa},
300:        new BehaviorEvent { action="Reading",   animation="Reading",        virtualHour=21.5f, spot=momSpot_ReadBedroom    },
301:        new BehaviorEvent { action="Laying",    animation="Laying",         virtualHour=23.0f, spot=momSpot_LayBed         },
306:        new BehaviorEvent { action="Eating",    animation="Eating",         virtualHour=8.5f,  spot=momSpot_EatDining      },
307:        new BehaviorEvent { action="Opening",   animation="Opening",        virtualHour=9.0f,  spot=momSpot_OpenKitchen    },
308:        new BehaviorEvent { action="Cooking",   animation="Cooking",        virtualHour=10.0f, spot=momSpot_CookKitchen    },
309:        new BehaviorEvent { action="Eating",    animation="Eating",         virtualHour=10.5f, spot=momSpot_EatSofa        },
310:        new BehaviorEvent { action="Reading",   animation="Reading",        virtualHour=11.5f, spot=momSpot_ReadSofa       },
311:        new BehaviorEvent { action="UsingPhone",animation="UsingPhone",     virtualHour=12.5f, spot=momSpot_PhoneSofa      },
312:        new BehaviorEvent { action="Eating",    animation="Eating",         virtualHour=13.0f, spot=momSpot_EatDining      },
313:        new BehaviorEvent { action="Laying",    animation="Laying",         virtualHour=14.0f, spot=momSpot_LaySofa        },
314:        new BehaviorEvent { action="Watching",  animation="Watching",       virtualHour=16.0f, spot=momSpot_WatchSofa      },
315:        new BehaviorEvent { action="Drinking",  animation="SeatedDrinking", virtualHour=17.0f, spot=momSpot_SeatedDrinkSofa},
316:        new BehaviorEvent { action="Cooking",   animation="Cooking",        virtualHour=18.5f, spot=momSpot_CookKitchen    },
317:        new BehaviorEvent { action="Eating",    animation="Eating",         virtualHour=19.0f, spot=momSpot_EatDining      },
318:        new BehaviorEvent { action="Watching",  animation="Watching",       virtualHour=20.0f, spot=momSpot_WatchSofa      },
319:        new BehaviorEvent { action="Reading",   animation="Reading",        virtualHour=22.0f, spot=momSpot_ReadBedroom    },
320:        new BehaviorEvent { action="Laying",    animation="Laying",         virtualHour=23.5f, spot=momSpot_LayBed         },
325:        new BehaviorEvent { action="Eating",    animation="Eating",         virtualHour=7.0f,  spot=dadSpot_EatDining      },
326:        new BehaviorEvent { action="Typing",    animation="Typing",         virtualHour=8.0f,  spot=dadSpot_TypingDesk     },
327:        new BehaviorEvent { action="Drinking",  animation="Drinking",       virtualHour=9.0f,  spot=dadSpot_DrinkDesk      },
328:        new BehaviorEvent { action="Typing",    animation="Typing",         virtualHour=9.5f,  spot=dadSpot_TypingDesk     },
329:        new BehaviorEvent { action="UsingPhone",animation="UsingPhone",     virtualHour=10.5f, spot=dadSpot_PhoneDesk      },
330:        new BehaviorEvent { action="Eating",    animation="Eating",         virtualHour=12.0f, spot=dadSpot_EatSofa        },
331:        new BehaviorEvent { action="Laying",    animation="Laying",         virtualHour=13.0f, spot=dadSpot_LaySofa        },
332:        new BehaviorEvent { action="Typing",    animation="Typing",         virtualHour=14.0f, spot=dadSpot_TypingDesk     },
333:        new BehaviorEvent { action="UsingPhone",animation="UsingPhone",     virtualHour=16.0f, spot=dadSpot_PhoneDesk      },
334:        new BehaviorEvent { action="Eating",    animation="Eating",         virtualHour=18.5f, spot=dadSpot_EatDining      },
335:        new BehaviorEvent { action="Watching",  animation="Watching",       virtualHour=19.5f, spot=dadSpot_WatchSofa      },
336:        new BehaviorEvent { action="UsingPhone",animation="UsingPhone",     virtualHour=21.0f, spot=dadSpot_PhoneSofa      },
337:        new BehaviorEvent { action="Laying",    animation="Laying",         virtualHour=23.0f, spot=dadSpot_LayBed         },
342:        new BehaviorEvent { action="Laying",    animation="Laying",         virtualHour=9.0f,  spot=dadSpot_LayBed         },
343:        new BehaviorEvent { action="Eating",    animation="Eating",         virtualHour=10.0f, spot=dadSpot_EatDining      },
344:        new BehaviorEvent { action="Watching",  animation="Watching",       virtualHour=11.0f, spot=dadSpot_WatchSofa      },
345:        new BehaviorEvent { action="UsingPhone",animation="UsingPhone",     virtualHour=12.0f, spot=dadSpot_PhoneSofa      },
346:        new BehaviorEvent { action="Eating",    animation="Eating",         virtualHour=13.0f, spot=dadSpot_EatSofa        },
347:        new BehaviorEvent { action="Laying",    animation="Laying",         virtualHour=14.5f, spot=dadSpot_LaySofa        },
348:        new BehaviorEvent { action="Watching",  animation="Watching",       virtualHour=16.0f, spot=dadSpot_WatchSofa      },
349:        new BehaviorEvent { action="Drinking",  animation="SeatedDrinking", virtualHour=17.5f, spot=dadSpot_SeatedDrinkSofa},
350:        new BehaviorEvent { action="Eating",    animation="Eating",         virtualHour=19.0f, spot=dadSpot_EatDining      },
351:        new BehaviorEvent { action="Watching",  animation="Watching",       virtualHour=20.0f, spot=dadSpot_WatchSofa      },
352:        new BehaviorEvent { action="UsingPhone",animation="UsingPhone",     virtualHour=21.5f, spot=dadSpot_PhoneSofa      },
353:        new BehaviorEvent { action="Laying",    animation="Laying",         virtualHour=23.5f, spot=dadSpot_LayBed         },
356:    BehaviorEvent[] MochiMomWeekday() => new BehaviorEvent[]
358:        new BehaviorEvent { action="Opening",    animation="Opening",        virtualHour=7.0f,  spot=momSpot_OpenKitchen     },
359:        new BehaviorEvent { action="Cleaning",   animation="Cleaning",       virtualHour=8.0f,  spot=momSpot_CleanKitchen    },
360:        new BehaviorEvent { action="Reading",    animation="Reading",        virtualHour=10.0f, spot=momSpot_ReadSofa        },
361:        new BehaviorEvent { action="Eating",     animation="Eating",         virtualHour=12.0f, spot=momSpot_EatDining       },
362:        new BehaviorEvent { action="Cleaning",   animation="Cleaning",       virtualHour=15.0f, spot=momSpot_CleanLiving     },
363:        new BehaviorEvent { action="Cooking",    animation="Cooking",        virtualHour=18.0f, spot=momSpot_CookKitchen     },
364:        new BehaviorEvent { action="Watching",   animation="Watching",       virtualHour=20.0f, spot=momSpot_WatchSofa       },
365:        new BehaviorEvent { action="Reading",    animation="Reading",        virtualHour=22.0f, spot=momSpot_ReadBedroom     },
368:    BehaviorEvent[] MochiDadWeekday() => new BehaviorEvent[]
370:        new BehaviorEvent { action="Typing",     animation="Typing",         virtualHour=7.0f,  spot=dadSpot_TypingDesk      },
371:        new BehaviorEvent { action="Drinking",   animation="Drinking",       virtualHour=8.5f,  spot=dadSpot_DrinkDesk       },
372:        new BehaviorEvent { action="UsingPhone", animation="UsingPhone",     virtualHour=10.0f, spot=dadSpot_PhoneSofa       },
373:        new BehaviorEvent { action="Eating",     animation="Eating",         virtualHour=12.0f, spot=dadSpot_EatDining       },
374:        new BehaviorEvent { action="Watching",   animation="Watching",       virtualHour=15.5f, spot=dadSpot_WatchSofa       },
375:        new BehaviorEvent { action="Eating",     animation="Eating",         virtualHour=18.0f, spot=dadSpot_EatDining       },
376:        new BehaviorEvent { action="Watching",   animation="Watching",       virtualHour=20.0f, spot=dadSpot_WatchSofa       },
377:        new BehaviorEvent { action="Laying",     animation="Laying",         virtualHour=22.5f, spot=dadSpot_LayBed          },
380:    BehaviorEvent[] MochiMomWeekend() => new BehaviorEvent[]
382:        new BehaviorEvent { action="Eating",     animation="Eating",         virtualHour=9.0f,  spot=momSpot_EatDining       },
383:        new BehaviorEvent { action="Cooking",    animation="Cooking",        virtualHour=10.5f, spot=momSpot_CookKitchen     },
384:        new BehaviorEvent { action="Reading",    animation="Reading",        virtualHour=12.0f, spot=momSpot_ReadSofa        },
385:        new BehaviorEvent { action="Laying",     animation="Laying",         virtualHour=14.0f, spot=momSpot_LaySofa         },
386:        new BehaviorEvent { action="UsingPhone", animation="UsingPhone",     virtualHour=16.0f, spot=momSpot_PhoneSofa       },
387:        new BehaviorEvent { action="Eating",     animation="Eating",         virtualHour=19.0f, spot=momSpot_EatDining       },
388:        new BehaviorEvent { action="Watching",   animation="Watching",       virtualHour=20.5f, spot=momSpot_WatchSofa       },
389:        new BehaviorEvent { action="Laying",     animation="Laying",         virtualHour=23.0f, spot=momSpot_LayBed          },
392:    BehaviorEvent[] MochiDadWeekend() => new BehaviorEvent[]
394:        new BehaviorEvent { action="Laying",     animation="Laying",         virtualHour=9.0f,  spot=dadSpot_LayBed          },
395:        new BehaviorEvent { action="Eating",     animation="Eating",         virtualHour=11.0f, spot=dadSpot_EatDining       },
396:        new BehaviorEvent { action="UsingPhone", animation="UsingPhone",     virtualHour=12.0f, spot=dadSpot_PhoneSofa       },
397:        new BehaviorEvent { action="Watching",   animation="Watching",       virtualHour=14.5f, spot=dadSpot_WatchSofa       },
398:        new BehaviorEvent { action="UsingPhone", animation="UsingPhone",     virtualHour=16.0f, spot=dadSpot_PhoneSofa       },
399:        new BehaviorEvent { action="Eating",     animation="Eating",         virtualHour=19.0f, spot=dadSpot_EatDining       },
400:        new BehaviorEvent { action="Watching",   animation="Watching",       virtualHour=20.5f, spot=dadSpot_WatchSofa       },
401:        new BehaviorEvent { action="Reading",    animation="Reading",        virtualHour=23.5f, spot=dadSpot_PhoneSofa       },
681:            BehaviorEvent[] momSchedule = weekday ? MochiMomWeekday() : MochiMomWeekend();
682:            BehaviorEvent[] dadSchedule = weekday ? MochiDadWeekday() : MochiDadWeekend();
```

## 2026-08-19T09:22:51+08:00

- PWD: `/home/mochi`
- Command: `sed -n 1\,160p /home/mochi/pros/start_env3_mochi.sh`
- Purpose: Review Mochi Unity startup script before adding isolated editor logging
- Exit code: 0

```text
#!/usr/bin/env bash
set -e

UNITY="/home/mochi/Unity/Hub/Editor/2022.3.62f3/Editor/Unity"
PROJECT="/home/mochi/pros/env3_mochi"
COMPAT="/home/mochi/unity-compat-libs"

test -x "$UNITY" || { echo "Unity executable not found: $UNITY"; exit 1; }
test -f "$COMPAT/libxml2.so.2" || { echo "Unity compatibility libxml2.so.2 not found"; exit 1; }
test -d "$PROJECT" || { echo "Mochi Unity project not found: $PROJECT"; exit 1; }

export LD_LIBRARY_PATH="$COMPAT${LD_LIBRARY_PATH:+:$LD_LIBRARY_PATH}"
exec "$UNITY" -projectPath "$PROJECT"
```

## 2026-08-19T09:23:01+08:00

- PWD: `/home/mochi/pros/pythonBackend3_mochi`
- Command: `bash -lc python\ -m\ py_compile\ app.py\ config.py\ modules/multi_person/scene_aggregator.py\ analysis/mochi_multi_metrics.py\;\ python\ -m\ unittest\ -v\ tests.test_scene_aggregator\;\ if\ rg\ -n\ \"127\\.0\\.0\\.1:5000\|localhost:5000\"\ /home/mochi/pros/env3_mochi/Assets\ --glob\ \"\*.cs\"\;\ then\ exit\ 7\;\ else\ echo\ \"No\ port-5000\ C#\ endpoint\ remains\ in\ Mochi\ Assets\"\;\ fi`
- Purpose: Run backend syntax tests, aggregation unit tests, and verify all Mochi Unity endpoints use port 5001
- Exit code: 0

```text
Failed to create stream fd: Operation not permitted
Failed to create stream fd: Operation not permitted
Failed to create stream fd: Operation not permitted
test_different_room (tests.test_scene_aggregator.AggregatorTests.test_different_room) ... /home/mochi/pros/pythonBackend3_mochi/modules/multi_person/scene_aggregator.py:34: DeprecationWarning: datetime.datetime.utcnow() is deprecated and scheduled for removal in a future version. Use timezone-aware objects to represent datetimes in UTC: datetime.datetime.now(datetime.UTC).
  "timestamp": observation.get("timestamp") or datetime.datetime.utcnow(),
/home/mochi/pros/pythonBackend3_mochi/modules/multi_person/scene_aggregator.py:96: DeprecationWarning: datetime.datetime.utcnow() is deprecated and scheduled for removal in a future version. Use timezone-aware objects to represent datetimes in UTC: datetime.datetime.now(datetime.UTC).
  "created_at": datetime.datetime.utcnow(),
ok
test_does_not_pair_outside_window (tests.test_scene_aggregator.AggregatorTests.test_does_not_pair_outside_window) ... ok
test_pairs_within_window_and_preserves_identity (tests.test_scene_aggregator.AggregatorTests.test_pairs_within_window_and_preserves_identity) ... ok
test_same_action_same_room (tests.test_scene_aggregator.AggregatorTests.test_same_action_same_room) ... ok

----------------------------------------------------------------------
Ran 4 tests in 0.000s

OK
No port-5000 C# endpoint remains in Mochi Assets
```

## 2026-08-19T09:23:09+08:00

- PWD: `/home/mochi`
- Command: `bash -lc echo\ \"Unity\ processes:\"\;\ pgrep\ -af\ \"Unity.\*\(env3\|env3_mochi\)\"\ \|\|\ true\;\ echo\ \"Port\ 5001:\"\;\ ss\ -ltnp\ \|\ rg\ \":5001\"\ \|\|\ true\;\ echo\ \"Mochi\ DB\ names:\"\;\ docker\ exec\ backend3-mongodb\ mongosh\ --quiet\ --eval\ \"db.adminCommand\(\{listDatabases:1\}\).databases.filter\(x=\>x.name.startsWith\(\\\"robot_exp_mochi\\\"\)\).map\(x=\>x.name\)\"`
- Purpose: Preflight Mochi ports, processes, Mongo database namespace, and original Wenny process isolation
- Exit code: 1

```text
Failed to create stream fd: Operation not permitted
Failed to create stream fd: Operation not permitted
Failed to create stream fd: Operation not permitted
Unity processes:
1 bwrap --new-session --die-with-parent --ro-bind / / --dev /dev --bind /tmp /tmp --perms 555 --tmpfs /tmp/.git --remount-ro /tmp/.git --perms 555 --tmpfs /tmp/.agents --remount-ro /tmp/.agents --perms 555 --tmpfs /tmp/.codex --remount-ro /tmp/.codex --bind /home/mochi /home/mochi --perms 555 --tmpfs /home/mochi/.git --remount-ro /home/mochi/.git --perms 555 --tmpfs /home/mochi/.agents --remount-ro /home/mochi/.agents --ro-bind /home/mochi/.codex /home/mochi/.codex --unshare-user --unshare-pid --unshare-net --proc /proc --argv0 codex-linux-sandbox -- /home/mochi/.codex/packages/standalone/releases/0.147.0-x86_64-unknown-linux-musl/bin/codex --sandbox-policy-cwd /home/mochi --command-cwd /home/mochi --permission-profile {"type":"managed","file_system":{"type":"restricted","entries":[{"path":{"type":"special","value":{"kind":"root"}},"access":"read"},{"path":{"type":"path","path":"/home/mochi"},"access":"write"},{"path":{"type":"special","value":{"kind":"slash_tmp"}},"access":"write"},{"path":{"type":"special","value":{"kind":"tmpdir"}},"access":"write"},{"path":{"type":"path","path":"/home/mochi/.git"},"access":"read","missing_path_behavior":"skip"},{"path":{"type":"path","path":"/home/mochi/.agents"},"access":"read","missing_path_behavior":"skip"},{"path":{"type":"path","path":"/home/mochi/.codex"},"access":"read","missing_path_behavior":"skip"}]},"network":"restricted"} --apply-seccomp-then-exec -- /bin/bash -c __CODEX_SNAPSHOT_OVERRIDE_SET_0="${CODEX_PERMISSION_PROFILE+x}" __CODEX_SNAPSHOT_OVERRIDE_0="${CODEX_PERMISSION_PROFILE-}" __CODEX_SNAPSHOT_OVERRIDE_SET_1="${CODEX_THREAD_ID+x}" __CODEX_SNAPSHOT_OVERRIDE_1="${CODEX_THREAD_ID-}" __CODEX_SNAPSHOT_PROXY_OVERRIDE_SET_0="${ALL_PROXY+x}" __CODEX_SNAPSHOT_PROXY_OVERRIDE_0="${ALL_PROXY-}" __CODEX_SNAPSHOT_PROXY_OVERRIDE_SET_1="${BUNDLE_HTTPS_PROXY+x}" __CODEX_SNAPSHOT_PROXY_OVERRIDE_1="${BUNDLE_HTTPS_PROXY-}" __CODEX_SNAPSHOT_PROXY_OVERRIDE_SET_2="${BUNDLE_HTTP_PROXY+x}" __CODEX_SNAPSHOT_PROXY_OVERRIDE_2="${BUNDLE_HTTP_PROXY-}" __CODEX_SNAPSHOT_PROXY_OVERRIDE_SET_3="${BUNDLE_NO_PROXY+x}" __CODEX_SNAPSHOT_PROXY_OVERRIDE_3="${BUNDLE_NO_PROXY-}" __CODEX_SNAPSHOT_PROXY_OVERRIDE_SET_4="${BUNDLE_SSL_CA_CERT+x}" __CODEX_SNAPSHOT_PROXY_OVERRIDE_4="${BUNDLE_SSL_CA_CERT-}" __CODEX_SNAPSHOT_PROXY_OVERRIDE_SET_5="${CARGO_HTTP_CAINFO+x}" __CODEX_SNAPSHOT_PROXY_OVERRIDE_5="${CARGO_HTTP_CAINFO-}" __CODEX_SNAPSHOT_PROXY_OVERRIDE_SET_6="${CODEX_CA_CERTIFICATE+x}" __CODEX_SNAPSHOT_PROXY_OVERRIDE_6="${CODEX_CA_CERTIFICATE-}" __CODEX_SNAPSHOT_PROXY_OVERRIDE_SET_7="${CODEX_NETWORK_ALLOW_LOCAL_BINDING+x}" __CODEX_SNAPSHOT_PROXY_OVERRIDE_7="${CODEX_NETWORK_ALLOW_LOCAL_BINDING-}" __CODEX_SNAPSHOT_PROXY_OVERRIDE_SET_8="${CODEX_NETWORK_PROXY_ACTIVE+x}" __CODEX_SNAPSHOT_PROXY_OVERRIDE_8="${CODEX_NETWORK_PROXY_ACTIVE-}" __CODEX_SNAPSHOT_PROXY_OVERRIDE_SET_9="${CODEX_NETWORK_PROXY_ATTRIBUTION+x}" __CODEX_SNAPSHOT_PROXY_OVERRIDE_9="${CODEX_NETWORK_PROXY_ATTRIBUTION-}" __CODEX_SNAPSHOT_PROXY_OVERRIDE_SET_10="${CODEX_NETWORK_PROXY_BROKERED_CREDENTIALS+x}" __CODEX_SNAPSHOT_PROXY_OVERRIDE_10="${CODEX_NETWORK_PROXY_BROKERED_CREDENTIALS-}" __CODEX_SNAPSHOT_PROXY_OVERRIDE_SET_11="${CODEX_NETWORK_PROXY_CREDENTIAL_BROKER_ACTIVE+x}" __CODEX_SNAPSHOT_PROXY_OVERRIDE_11="${CODEX_NETWORK_PROXY_CREDENTIAL_BROKER_ACTIVE-}" __CODEX_SNAPSHOT_PROXY_OVERRIDE_SET_12="${CURL_CA_BUNDLE+x}" __CODEX_SNAPSHOT_PROXY_OVERRIDE_12="${CURL_CA_BUNDLE-}" __CODEX_SNAPSHOT_PROXY_OVERRIDE_SET_13="${DOCKER_HTTPS_PROXY+x}" __CODEX_SNAPSHOT_PROXY_OVERRIDE_13="${DOCKER_HTTPS_PROXY-}" __CODEX_SNAPSHOT_PROXY_OVERRIDE_SET_14="${DOCKER_HTTP_PROXY+x}" __CODEX_SNAPSHOT_PROXY_OVERRIDE_14="${DOCKER_HTTP_PROXY-}" __CODEX_SNAPSHOT_PROXY_OVERRIDE_SET_15="${ELECTRON_GET_USE_PROXY+x}" __CODEX_SNAPSHOT_PROXY_OVERRIDE_15="${ELECTRON_GET_USE_PROXY-}" __CODEX_SNAPSHOT_PROXY_OVERRIDE_SET_16="${FTP_PROXY+x}" __CODEX_SNAPSHOT_PROXY_OVERRIDE_16="${FTP_PROXY-}" __CODEX_SNAPSHOT_PROXY_OVERRIDE_SET_17="${GIT_SSL_CAINFO+x}" __CODEX_SNAPSHOT_PROXY_OVERRIDE_17="${GIT_SSL_CAINFO-}" __CODEX_SNAPSHOT_PROXY_OVERRIDE_SET_18="${HTTPS_PROXY+x}" __CODEX_SNAPSHOT_PROXY_OVERRIDE_18="${HTTPS_PROXY-}" __CODEX_SNAPSHOT_PROXY_OVERRIDE_SET_19="${HTTP_PROXY+x}" __CODEX_SNAPSHOT_PROXY_OVERRIDE_19="${HTTP_PROXY-}" __CODEX_SNAPSHOT_PROXY_OVERRIDE_SET_20="${NODE_EXTRA_CA_CERTS+x}" __CODEX_SNAPSHOT_PROXY_OVERRIDE_20="${NODE_EXTRA_CA_CERTS-}" __CODEX_SNAPSHOT_PROXY_OVERRIDE_SET_21="${NODE_USE_ENV_PROXY+x}" __CODEX_SNAPSHOT_PROXY_OVERRIDE_21="${NODE_USE_ENV_PROXY-}" __CODEX_SNAPSHOT_PROXY_OVERRIDE_SET_22="${NO_PROXY+x}" __CODEX_SNAPSHOT_PROXY_OVERRIDE_22="${NO_PROXY-}" __CODEX_SNAPSHOT_PROXY_OVERRIDE_SET_23="${NPM_CONFIG_CAFILE+x}" __CODEX_SNAPSHOT_PROXY_OVERRIDE_23="${NPM_CONFIG_CAFILE-}" __CODEX_SNAPSHOT_PROXY_OVERRIDE_SET_24="${NPM_CONFIG_HTTPS_PROXY+x}" __CODEX_SNAPSHOT_PROXY_OVERRIDE_24="${NPM_CONFIG_HTTPS_PROXY-}" __CODEX_SNAPSHOT_PROXY_OVERRIDE_SET_25="${NPM_CONFIG_HTTP_PROXY+x}" __CODEX_SNAPSHOT_PROXY_OVERRIDE_25="${NPM_CONFIG_HTTP_PROXY-}" __CODEX_SNAPSHOT_PROXY_OVERRIDE_SET_26="${NPM_CONFIG_NOPROXY+x}" __CODEX_SNAPSHOT_PROXY_OVERRIDE_26="${NPM_CONFIG_NOPROXY-}" __CODEX_SNAPSHOT_PROXY_OVERRIDE_SET_27="${NPM_CONFIG_PROXY+x}" __CODEX_SNAPSHOT_PROXY_OVERRIDE_27="${NPM_CONFIG_PROXY-}" __CODEX_SNAPSHOT_PROXY_OVERRIDE_SET_28="${PIP_CERT+x}" __CODEX_SNAPSHOT_PROXY_OVERRIDE_28="${PIP_CERT-}" __CODEX_SNAPSHOT_PROXY_OVERRIDE_SET_29="${PIP_PROXY+x}" __CODEX_SNAPSHOT_PROXY_OVERRIDE_29="${PIP_PROXY-}" __CODEX_SNAPSHOT_PROXY_OVERRIDE_SET_30="${REQUESTS_CA_BUNDLE+x}" __CODEX_SNAPSHOT_PROXY_OVERRIDE_30="${REQUESTS_CA_BUNDLE-}" __CODEX_SNAPSHOT_PROXY_OVERRIDE_SET_31="${SSL_CERT_FILE+x}" __CODEX_SNAPSHOT_PROXY_OVERRIDE_31="${SSL_CERT_FILE-}" __CODEX_SNAPSHOT_PROXY_OVERRIDE_SET_32="${WSS_PROXY+x}" __CODEX_SNAPSHOT_PROXY_OVERRIDE_32="${WSS_PROXY-}" __CODEX_SNAPSHOT_PROXY_OVERRIDE_SET_33="${WS_PROXY+x}" __CODEX_SNAPSHOT_PROXY_OVERRIDE_33="${WS_PROXY-}" __CODEX_SNAPSHOT_PROXY_OVERRIDE_SET_34="${YARN_HTTPS_PROXY+x}" __CODEX_SNAPSHOT_PROXY_OVERRIDE_34="${YARN_HTTPS_PROXY-}" __CODEX_SNAPSHOT_PROXY_OVERRIDE_SET_35="${YARN_HTTP_PROXY+x}" __CODEX_SNAPSHOT_PROXY_OVERRIDE_35="${YARN_HTTP_PROXY-}" __CODEX_SNAPSHOT_PROXY_OVERRIDE_SET_36="${YARN_NO_PROXY+x}" __CODEX_SNAPSHOT_PROXY_OVERRIDE_36="${YARN_NO_PROXY-}" __CODEX_SNAPSHOT_PROXY_OVERRIDE_SET_37="${all_proxy+x}" __CODEX_SNAPSHOT_PROXY_OVERRIDE_37="${all_proxy-}" __CODEX_SNAPSHOT_PROXY_OVERRIDE_SET_38="${ftp_proxy+x}" __CODEX_SNAPSHOT_PROXY_OVERRIDE_38="${ftp_proxy-}" __CODEX_SNAPSHOT_PROXY_OVERRIDE_SET_39="${http_proxy+x}" __CODEX_SNAPSHOT_PROXY_OVERRIDE_39="${http_proxy-}" __CODEX_SNAPSHOT_PROXY_OVERRIDE_SET_40="${https_proxy+x}" __CODEX_SNAPSHOT_PROXY_OVERRIDE_40="${https_proxy-}" __CODEX_SNAPSHOT_PROXY_OVERRIDE_SET_41="${no_proxy+x}" __CODEX_SNAPSHOT_PROXY_OVERRIDE_41="${no_proxy-}" __CODEX_SNAPSHOT_PROXY_OVERRIDE_SET_42="${npm_config_cafile+x}" __CODEX_SNAPSHOT_PROXY_OVERRIDE_42="${npm_config_cafile-}" __CODEX_SNAPSHOT_PROXY_OVERRIDE_SET_43="${npm_config_http_proxy+x}" __CODEX_SNAPSHOT_PROXY_OVERRIDE_43="${npm_config_http_proxy-}" __CODEX_SNAPSHOT_PROXY_OVERRIDE_SET_44="${npm_config_https_proxy+x}" __CODEX_SNAPSHOT_PROXY_OVERRIDE_44="${npm_config_https_proxy-}" __CODEX_SNAPSHOT_PROXY_OVERRIDE_SET_45="${npm_config_noproxy+x}" __CODEX_SNAPSHOT_PROXY_OVERRIDE_45="${npm_config_noproxy-}" __CODEX_SNAPSHOT_PROXY_OVERRIDE_SET_46="${npm_config_proxy+x}" __CODEX_SNAPSHOT_PROXY_OVERRIDE_46="${npm_config_proxy-}" __CODEX_SNAPSHOT_PROXY_OVERRIDE_SET_47="${ws_proxy+x}" __CODEX_SNAPSHOT_PROXY_OVERRIDE_47="${ws_proxy-}" __CODEX_SNAPSHOT_PROXY_OVERRIDE_SET_48="${wss_proxy+x}" __CODEX_SNAPSHOT_PROXY_OVERRIDE_48="${wss_proxy-}" __CODEX_SNAPSHOT_PROXY_ENV_SET="${CODEX_NETWORK_PROXY_ACTIVE+x}"  if . '/home/mochi/.codex/shell_snapshots/01a01567-18e2-7982-bb88-217a9d534bd0.1787065473251392720.sh' >/dev/null 2>&1; then :; fi  if [ -n "${__CODEX_SNAPSHOT_OVERRIDE_SET_0}" ]; then export CODEX_PERMISSION_PROFILE="${__CODEX_SNAPSHOT_OVERRIDE_0}"; else unset CODEX_PERMISSION_PROFILE; fi if [ -n "${__CODEX_SNAPSHOT_OVERRIDE_SET_1}" ]; then export CODEX_THREAD_ID="${__CODEX_SNAPSHOT_OVERRIDE_1}"; else unset CODEX_THREAD_ID; fi if [ -n "$__CODEX_SNAPSHOT_PROXY_ENV_SET" ] || [ -n "${CODEX_NETWORK_PROXY_ACTIVE+x}" ]; then if [ -n "${__CODEX_SNAPSHOT_PROXY_OVERRIDE_SET_0}" ]; then export ALL_PROXY="${__CODEX_SNAPSHOT_PROXY_OVERRIDE_0}"; else unset ALL_PROXY; fi if [ -n "${__CODEX_SNAPSHOT_PROXY_OVERRIDE_SET_1}" ]; then export BUNDLE_HTTPS_PROXY="${__CODEX_SNAPSHOT_PROXY_OVERRIDE_1}"; else unset BUNDLE_HTTPS_PROXY; fi if [ -n "${__CODEX_SNAPSHOT_PROXY_OVERRIDE_SET_2}" ]; then export BUNDLE_HTTP_PROXY="${__CODEX_SNAPSHOT_PROXY_OVERRIDE_2}"; else unset BUNDLE_HTTP_PROXY; fi if [ -n "${__CODEX_SNAPSHOT_PROXY_OVERRIDE_SET_3}" ]; then export BUNDLE_NO_PROXY="${__CODEX_SNAPSHOT_PROXY_OVERRIDE_3}"; else unset BUNDLE_NO_PROXY; fi if [ -n "${__CODEX_SNAPSHOT_PROXY_OVERRIDE_SET_4}" ]; then export BUNDLE_SSL_CA_CERT="${__CODEX_SNAPSHOT_PROXY_OVERRIDE_4}"; else unset BUNDLE_SSL_CA_CERT; fi if [ -n "${__CODEX_SNAPSHOT_PROXY_OVERRIDE_SET_5}" ]; then export CARGO_HTTP_CAINFO="${__CODEX_SNAPSHOT_PROXY_OVERRIDE_5}"; else unset CARGO_HTTP_CAINFO; fi if [ -n "${__CODEX_SNAPSHOT_PROXY_OVERRIDE_SET_6}" ]; then export CODEX_CA_CERTIFICATE="${__CODEX_SNAPSHOT_PROXY_OVERRIDE_6}"; else unset CODEX_CA_CERTIFICATE; fi if [ -n "${__CODEX_SNAPSHOT_PROXY_OVERRIDE_SET_7}" ]; then export CODEX_NETWORK_ALLOW_LOCAL_BINDING="${__CODEX_SNAPSHOT_PROXY_OVERRIDE_7}"; else unset CODEX_NETWORK_ALLOW_LOCAL_BINDING; fi if [ -n "${__CODEX_SNAPSHOT_PROXY_OVERRIDE_SET_8}" ]; then export CODEX_NETWORK_PROXY_ACTIVE="${__CODEX_SNAPSHOT_PROXY_OVERRIDE_8}"; else unset CODEX_NETWORK_PROXY_ACTIVE; fi if [ -n "${__CODEX_SNAPSHOT_PROXY_OVERRIDE_SET_9}" ]; then export CODEX_NETWORK_PROXY_ATTRIBUTION="${__CODEX_SNAPSHOT_PROXY_OVERRIDE_9}"; else unset CODEX_NETWORK_PROXY_ATTRIBUTION; fi if [ -n "${__CODEX_SNAPSHOT_PROXY_OVERRIDE_SET_10}" ]; then export CODEX_NETWORK_PROXY_BROKERED_CREDENTIALS="${__CODEX_SNAPSHOT_PROXY_OVERRIDE_10}"; else unset CODEX_NETWORK_PROXY_BROKERED_CREDENTIALS; fi if [ -n "${__CODEX_SNAPSHOT_PROXY_OVERRIDE_SET_11}" ]; then export CODEX_NETWORK_PROXY_CREDENTIAL_BROKER_ACTIVE="${__CODEX_SNAPSHOT_PROXY_OVERRIDE_11}"; else unset CODEX_NETWORK_PROXY_CREDENTIAL_BROKER_ACTIVE; fi if [ -n "${__CODEX_SNAPSHOT_PROXY_OVERRIDE_SET_12}" ]; then export CURL_CA_BUNDLE="${__CODEX_SNAPSHOT_PROXY_OVERRIDE_12}"; else unset CURL_CA_BUNDLE; fi if [ -n "${__CODEX_SNAPSHOT_PROXY_OVERRIDE_SET_13}" ]; then export DOCKER_HTTPS_PROXY="${__CODEX_SNAPSHOT_PROXY_OVERRIDE_13}"; else unset DOCKER_HTTPS_PROXY; fi if [ -n "${__CODEX_SNAPSHOT_PROXY_OVERRIDE_SET_14}" ]; then export DOCKER_HTTP_PROXY="${__CODEX_SNAPSHOT_PROXY_OVERRIDE_14}"; else unset DOCKER_HTTP_PROXY; fi if [ -n "${__CODEX_SNAPSHOT_PROXY_OVERRIDE_SET_15}" ]; then export ELECTRON_GET_USE_PROXY="${__CODEX_SNAPSHOT_PROXY_OVERRIDE_15}"; else unset ELECTRON_GET_USE_PROXY; fi if [ -n "${__CODEX_SNAPSHOT_PROXY_OVERRIDE_SET_16}" ]; then export FTP_PROXY="${__CODEX_SNAPSHOT_PROXY_OVERRIDE_16}"; else unset FTP_PROXY; fi if [ -n "${__CODEX_SNAPSHOT_PROXY_OVERRIDE_SET_17}" ]; then export GIT_SSL_CAINFO="${__CODEX_SNAPSHOT_PROXY_OVERRIDE_17}"; else unset GIT_SSL_CAINFO; fi if [ -n "${__CODEX_SNAPSHOT_PROXY_OVERRIDE_SET_18}" ]; then export HTTPS_PROXY="${__CODEX_SNAPSHOT_PROXY_OVERRIDE_18}"; else unset HTTPS_PROXY; fi if [ -n "${__CODEX_SNAPSHOT_PROXY_OVERRIDE_SET_19}" ]; then export HTTP_PROXY="${__CODEX_SNAPSHOT_PROXY_OVERRIDE_19}"; else unset HTTP_PROXY; fi if [ -n "${__CODEX_SNAPSHOT_PROXY_OVERRIDE_SET_20}" ]; then export NODE_EXTRA_CA_CERTS="${__CODEX_SNAPSHOT_PROXY_OVERRIDE_20}"; else unset NODE_EXTRA_CA_CERTS; fi if [ -n "${__CODEX_SNAPSHOT_PROXY_OVERRIDE_SET_21}" ]; then export NODE_USE_ENV_PROXY="${__CODEX_SNAPSHOT_PROXY_OVERRIDE_21}"; else unset NODE_USE_ENV_PROXY; fi if [ -n "${__CODEX_SNAPSHOT_PROXY_OVERRIDE_SET_22}" ]; then export NO_PROXY="${__CODEX_SNAPSHOT_PROXY_OVERRIDE_22}"; else unset NO_PROXY; fi if [ -n "${__CODEX_SNAPSHOT_PROXY_OVERRIDE_SET_23}" ]; then export NPM_CONFIG_CAFILE="${__CODEX_SNAPSHOT_PROXY_OVERRIDE_23}"; else unset NPM_CONFIG_CAFILE; fi if [ -n "${__CODEX_SNAPSHOT_PROXY_OVERRIDE_SET_24}" ]; then export NPM_CONFIG_HTTPS_PROXY="${__CODEX_SNAPSHOT_PROXY_OVERRIDE_24}"; else unset NPM_CONFIG_HTTPS_PROXY; fi if [ -n "${__CODEX_SNAPSHOT_PROXY_OVERRIDE_SET_25}" ]; then export NPM_CONFIG_HTTP_PROXY="${__CODEX_SNAPSHOT_PROXY_OVERRIDE_25}"; else unset NPM_CONFIG_HTTP_PROXY; fi if [ -n "${__CODEX_SNAPSHOT_PROXY_OVERRIDE_SET_26}" ]; then export NPM_CONFIG_NOPROXY="${__CODEX_SNAPSHOT_PROXY_OVERRIDE_26}"; else unset NPM_CONFIG_NOPROXY; fi if [ -n "${__CODEX_SNAPSHOT_PROXY_OVERRIDE_SET_27}" ]; then export NPM_CONFIG_PROXY="${__CODEX_SNAPSHOT_PROXY_OVERRIDE_27}"; else unset NPM_CONFIG_PROXY; fi if [ -n "${__CODEX_SNAPSHOT_PROXY_OVERRIDE_SET_28}" ]; then export PIP_CERT="${__CODEX_SNAPSHOT_PROXY_OVERRIDE_28}"; else unset PIP_CERT; fi if [ -n "${__CODEX_SNAPSHOT_PROXY_OVERRIDE_SET_29}" ]; then export PIP_PROXY="${__CODEX_SNAPSHOT_PROXY_OVERRIDE_29}"; else unset PIP_PROXY; fi if [ -n "${__CODEX_SNAPSHOT_PROXY_OVERRIDE_SET_30}" ]; then export REQUESTS_CA_BUNDLE="${__CODEX_SNAPSHOT_PROXY_OVERRIDE_30}"; else unset REQUESTS_CA_BUNDLE; fi if [ -n "${__CODEX_SNAPSHOT_PROXY_OVERRIDE_SET_31}" ]; then export SSL_CERT_FILE="${__CODEX_SNAPSHOT_PROXY_OVERRIDE_31}"; else unset SSL_CERT_FILE; fi if [ -n "${__CODEX_SNAPSHOT_PROXY_OVERRIDE_SET_32}" ]; then export WSS_PROXY="${__CODEX_SNAPSHOT_PROXY_OVERRIDE_32}"; else unset WSS_PROXY; fi if [ -n "${__CODEX_SNAPSHOT_PROXY_OVERRIDE_SET_33}" ]; then export WS_PROXY="${__CODEX_SNAPSHOT_PROXY_OVERRIDE_33}"; else unset WS_PROXY; fi if [ -n "${__CODEX_SNAPSHOT_PROXY_OVERRIDE_SET_34}" ]; then export YARN_HTTPS_PROXY="${__CODEX_SNAPSHOT_PROXY_OVERRIDE_34}"; else unset YARN_HTTPS_PROXY; fi if [ -n "${__CODEX_SNAPSHOT_PROXY_OVERRIDE_SET_35}" ]; then export YARN_HTTP_PROXY="${__CODEX_SNAPSHOT_PROXY_OVERRIDE_35}"; else unset YARN_HTTP_PROXY; fi if [ -n "${__CODEX_SNAPSHOT_PROXY_OVERRIDE_SET_36}" ]; then export YARN_NO_PROXY="${__CODEX_SNAPSHOT_PROXY_OVERRIDE_36}"; else unset YARN_NO_PROXY; fi if [ -n "${__CODEX_SNAPSHOT_PROXY_OVERRIDE_SET_37}" ]; then export all_proxy="${__CODEX_SNAPSHOT_PROXY_OVERRIDE_37}"; else unset all_proxy; fi if [ -n "${__CODEX_SNAPSHOT_PROXY_OVERRIDE_SET_38}" ]; then export ftp_proxy="${__CODEX_SNAPSHOT_PROXY_OVERRIDE_38}"; else unset ftp_proxy; fi if [ -n "${__CODEX_SNAPSHOT_PROXY_OVERRIDE_SET_39}" ]; then export http_proxy="${__CODEX_SNAPSHOT_PROXY_OVERRIDE_39}"; else unset http_proxy; fi if [ -n "${__CODEX_SNAPSHOT_PROXY_OVERRIDE_SET_40}" ]; then export https_proxy="${__CODEX_SNAPSHOT_PROXY_OVERRIDE_40}"; else unset https_proxy; fi if [ -n "${__CODEX_SNAPSHOT_PROXY_OVERRIDE_SET_41}" ]; then export no_proxy="${__CODEX_SNAPSHOT_PROXY_OVERRIDE_41}"; else unset no_proxy; fi if [ -n "${__CODEX_SNAPSHOT_PROXY_OVERRIDE_SET_42}" ]; then export npm_config_cafile="${__CODEX_SNAPSHOT_PROXY_OVERRIDE_42}"; else unset npm_config_cafile; fi if [ -n "${__CODEX_SNAPSHOT_PROXY_OVERRIDE_SET_43}" ]; then export npm_config_http_proxy="${__CODEX_SNAPSHOT_PROXY_OVERRIDE_43}"; else unset npm_config_http_proxy; fi if [ -n "${__CODEX_SNAPSHOT_PROXY_OVERRIDE_SET_44}" ]; then export npm_config_https_proxy="${__CODEX_SNAPSHOT_PROXY_OVERRIDE_44}"; else unset npm_config_https_proxy; fi if [ -n "${__CODEX_SNAPSHOT_PROXY_OVERRIDE_SET_45}" ]; then export npm_config_noproxy="${__CODEX_SNAPSHOT_PROXY_OVERRIDE_45}"; else unset npm_config_noproxy; fi if [ -n "${__CODEX_SNAPSHOT_PROXY_OVERRIDE_SET_46}" ]; then export npm_config_proxy="${__CODEX_SNAPSHOT_PROXY_OVERRIDE_46}"; else unset npm_config_proxy; fi if [ -n "${__CODEX_SNAPSHOT_PROXY_OVERRIDE_SET_47}" ]; then export ws_proxy="${__CODEX_SNAPSHOT_PROXY_OVERRIDE_47}"; else unset ws_proxy; fi if [ -n "${__CODEX_SNAPSHOT_PROXY_OVERRIDE_SET_48}" ]; then export wss_proxy="${__CODEX_SNAPSHOT_PROXY_OVERRIDE_48}"; else unset wss_proxy; fi fi if [ -n "${PATH:-}" ]; then export PATH='/home/mochi/.codex/packages/standalone/releases/0.147.0-x86_64-unknown-linux-musl/codex-path':"$PATH"; else export PATH='/home/mochi/.codex/packages/standalone/releases/0.147.0-x86_64-unknown-linux-musl/codex-path'; fi  exec '/bin/bash' -c '/home/mochi/pros/mochi_logged_command.sh '"'"'Preflight Mochi ports, processes, Mongo database namespace, and original Wenny process isolation'"'"' bash -lc '"'"'echo "Unity processes:"; pgrep -af "Unity.*(env3|env3_mochi)" || true; echo "Port 5001:"; ss -ltnp | rg ":5001" || true; echo "Mochi DB names:"; docker exec backend3-mongodb mongosh --quiet --eval "db.adminCommand({listDatabases:1}).databases.filter(x=>x.name.startsWith(\"robot_exp_mochi\")).map(x=>x.name)"'"'"''
2 bash /home/mochi/pros/mochi_logged_command.sh Preflight Mochi ports, processes, Mongo database namespace, and original Wenny process isolation bash -lc echo "Unity processes:"; pgrep -af "Unity.*(env3|env3_mochi)" || true; echo "Port 5001:"; ss -ltnp | rg ":5001" || true; echo "Mochi DB names:"; docker exec backend3-mongodb mongosh --quiet --eval "db.adminCommand({listDatabases:1}).databases.filter(x=>x.name.startsWith(\"robot_exp_mochi\")).map(x=>x.name)"
6 bash -lc echo "Unity processes:"; pgrep -af "Unity.*(env3|env3_mochi)" || true; echo "Port 5001:"; ss -ltnp | rg ":5001" || true; echo "Mochi DB names:"; docker exec backend3-mongodb mongosh --quiet --eval "db.adminCommand({listDatabases:1}).databases.filter(x=>x.name.startsWith(\"robot_exp_mochi\")).map(x=>x.name)"
Port 5001:
Cannot open netlink socket: Operation not permitted
Mochi DB names:
permission denied while trying to connect to the docker API at unix:///var/run/docker.sock
```

## 2026-08-19T09:26:07+08:00

- PWD: `/home/mochi`
- Command: `bash -lc echo\ \"Unity\ processes:\"\;\ pgrep\ -af\ \"/Unity\ .\*projectPath\ .\*/env3\(_mochi\)\?\"\ \|\|\ true\;\ echo\ \"Port\ 5001:\"\;\ ss\ -ltnp\ \|\ rg\ \":5001\"\ \|\|\ true\;\ echo\ \"Mochi\ DB\ names:\"\;\ docker\ exec\ backend3-mongodb\ mongosh\ --quiet\ --eval\ \"db.adminCommand\(\{listDatabases:1\}\).databases.filter\(x=\>x.name.startsWith\(\\\"robot_exp_mochi\\\"\)\).map\(x=\>x.name\)\"`
- Purpose: Preflight host Mochi processes, port, and Mongo namespace outside sandbox
- Exit code: 0

```text
Unity processes:
848043 bash /home/mochi/pros/mochi_logged_command.sh Preflight host Mochi processes, port, and Mongo namespace outside sandbox bash -lc echo "Unity processes:"; pgrep -af "/Unity .*projectPath .*/env3(_mochi)?" || true; echo "Port 5001:"; ss -ltnp | rg ":5001" || true; echo "Mochi DB names:"; docker exec backend3-mongodb mongosh --quiet --eval "db.adminCommand({listDatabases:1}).databases.filter(x=>x.name.startsWith(\"robot_exp_mochi\")).map(x=>x.name)"
848054 bash -lc echo "Unity processes:"; pgrep -af "/Unity .*projectPath .*/env3(_mochi)?" || true; echo "Port 5001:"; ss -ltnp | rg ":5001" || true; echo "Mochi DB names:"; docker exec backend3-mongodb mongosh --quiet --eval "db.adminCommand({listDatabases:1}).databases.filter(x=>x.name.startsWith(\"robot_exp_mochi\")).map(x=>x.name)"
1491486 /home/mochi/Unity/Hub/Editor/2022.3.62f3/Editor/Unity -projectPath /home/mochi/pros/env3
Port 5001:
Mochi DB names:
[]
```

## 2026-08-19T09:41:14+08:00

- PWD: `/home/mochi`
- Command: `bash -lc curl\ -sS\ http://127.0.0.1:5001/ready\;\ echo\;\ curl\ -sS\ http://127.0.0.1:5001/scene_multi_state\ \|\|\ true`
- Purpose: Verify independent Mochi backend readiness and active database
- Exit code: 0

```text
{"affinity_count":0,"ready":false,"zone_count":0,"zones":[]}

{"status":"no_paired_scene"}
```

## 2026-08-19T09:41:31+08:00

- PWD: `/home/mochi`
- Command: `bash -lc sleep\ 2\;\ tail\ -n\ 120\ /home/mochi/pros/MOCHI_MULTI_PERSON_001/03_source_diff/UNITY_EDITOR.log`
- Purpose: Inspect Mochi Unity first-import and compilation log
- Exit code: 0

```text
Failed to create stream fd: Operation not permitted
Failed to create stream fd: Operation not permitted
Failed to create stream fd: Operation not permitted
    com.unity.modules.unitywebrequest@1.0.0 (location: /home/mochi/pros/env3_mochi/Library/PackageCache/com.unity.modules.unitywebrequest@1.0.0)
    com.unity.modules.unitywebrequestassetbundle@1.0.0 (location: /home/mochi/pros/env3_mochi/Library/PackageCache/com.unity.modules.unitywebrequestassetbundle@1.0.0)
    com.unity.modules.unitywebrequestaudio@1.0.0 (location: /home/mochi/pros/env3_mochi/Library/PackageCache/com.unity.modules.unitywebrequestaudio@1.0.0)
    com.unity.modules.unitywebrequesttexture@1.0.0 (location: /home/mochi/pros/env3_mochi/Library/PackageCache/com.unity.modules.unitywebrequesttexture@1.0.0)
    com.unity.modules.unitywebrequestwww@1.0.0 (location: /home/mochi/pros/env3_mochi/Library/PackageCache/com.unity.modules.unitywebrequestwww@1.0.0)
    com.unity.modules.vehicles@1.0.0 (location: /home/mochi/pros/env3_mochi/Library/PackageCache/com.unity.modules.vehicles@1.0.0)
    com.unity.modules.video@1.0.0 (location: /home/mochi/pros/env3_mochi/Library/PackageCache/com.unity.modules.video@1.0.0)
    com.unity.modules.vr@1.0.0 (location: /home/mochi/pros/env3_mochi/Library/PackageCache/com.unity.modules.vr@1.0.0)
    com.unity.modules.wind@1.0.0 (location: /home/mochi/pros/env3_mochi/Library/PackageCache/com.unity.modules.wind@1.0.0)
    com.unity.modules.xr@1.0.0 (location: /home/mochi/pros/env3_mochi/Library/PackageCache/com.unity.modules.xr@1.0.0)
    com.unity.modules.subsystems@1.0.0 (location: /home/mochi/pros/env3_mochi/Library/PackageCache/com.unity.modules.subsystems@1.0.0)
    com.unity.render-pipelines.core@14.0.12 (location: /home/mochi/pros/env3_mochi/Library/PackageCache/com.unity.render-pipelines.core@14.0.12)
  Git packages:
    com.unity.robotics.urdf-importer@https://github.com/Unity-Technologies/URDF-Importer.git?path=/com.unity.robotics.urdf-importer#v0.5.2 (location: /home/mochi/pros/env3_mochi/Library/PackageCache/com.unity.robotics.urdf-importer@90f353e435)
[Subsystems] No new subsystems found in resolved package list.
Package Manager log level set to [2]
[Package Manager] Done registering packages in 0.03 seconds
Refreshing native plugins compatible for Editor in 0.00 ms, found 0 plugins.
Preloading 0 native plugins for Editor in 0.00 ms.
Initialize engine version: 2022.3.62f3 (96770f904ca7)
[Subsystems] Discovering subsystems at path /home/mochi/Unity/Hub/Editor/2022.3.62f3/Editor/Data/Resources/UnitySubsystems
[Subsystems] Discovering subsystems at path /home/mochi/pros/env3_mochi/Assets
GLX Extensions: GLX_ARB_get_proc_address GLX_ARB_multisample GLX_EXT_visual_info GLX_EXT_visual_rating GLX_SGIX_fbconfig GLX_SGIX_pbuffer GLX_SGI_swap_control GLX_EXT_swap_control GLX_EXT_buffer_age GLX_ARB_create_context GLX_ARB_create_context_profile GLX_ARB_fbconfig_float GLX_EXT_fbconfig_packed_float GLX_EXT_framebuffer_sRGB GLX_NV_copy_image GLX_NV_copy_buffer GLX_EXT_create_context_es_profile GLX_EXT_create_context_es2_profile GLX_ARB_create_context_no_error GLX_ARB_create_context_robustness GLX_ARB_context_flush_control 
Renderer: NVIDIA GeForce RTX 5090/PCIe/SSE2
Vendor:   NVIDIA Corporation
Version:  4.5.0 NVIDIA 595.84
GLES:     0
 GL_AMD_multi_draw_indirect GL_AMD_seamless_cubemap_per_texture GL_AMD_vertex_shader_viewport_index GL_AMD_vertex_shader_layer GL_ARB_arrays_of_arrays GL_ARB_base_instance GL_ARB_bindless_texture GL_ARB_blend_func_extended GL_ARB_buffer_storage GL_ARB_clear_buffer_object GL_ARB_clear_texture GL_ARB_clip_control GL_ARB_color_buffer_float GL_ARB_compressed_texture_pixel_storage GL_ARB_conservative_depth GL_ARB_compute_shader GL_ARB_compute_variable_group_size GL_ARB_conditional_render_inverted GL_ARB_copy_buffer GL_ARB_copy_image GL_ARB_cull_distance GL_ARB_debug_output GL_ARB_depth_buffer_float GL_ARB_depth_clamp GL_ARB_depth_texture GL_ARB_derivative_control GL_ARB_direct_state_access GL_ARB_draw_buffers GL_ARB_draw_buffers_blend GL_ARB_draw_indirect GL_ARB_draw_elements_base_vertex GL_ARB_draw_instanced GL_ARB_enhanced_layouts GL_ARB_ES2_compatibility GL_ARB_ES3_compatibility GL_ARB_ES3_1_compatibility GL_ARB_ES3_2_compatibility GL_ARB_explicit_attrib_location GL_ARB_explicit_uniform_location GL_ARB_fragmen
t_coord_conventions GL_ARB_fragment_layer_viewport GL_ARB_fragment_program GL_ARB_fragment_program_shadow GL_ARB_fragment_shader GL_ARB_fragment_shader_interlock GL_ARB_framebuffer_no_attachments GL_ARB_framebuffer_object GL_ARB_framebuffer_sRGB GL_ARB_geometry_shader4 GL_ARB_get_program_binary GL_ARB_get_texture_sub_image GL_ARB_gl_spirv GL_ARB_gpu_shader5 GL_ARB_gpu_shader_fp64 GL_ARB_gpu_shader_int64 GL_ARB_half_float_pixel GL_ARB_half_float_vertex GL_ARB_imaging GL_ARB_indirect_parameters GL_ARB_instanced_arrays GL_ARB_internalformat_query GL_ARB_internalformat_query2 GL_ARB_invalidate_subdata GL_ARB_map_buffer_alignment GL_ARB_map_buffer_range GL_ARB_multi_bind GL_ARB_multi_draw_indirect GL_ARB_multisample GL_ARB_multitexture GL_ARB_occlusion_query GL_ARB_occlusion_query2 GL_ARB_parallel_shader_compile GL_ARB_pipeline_statistics_query GL_ARB_pixel_buffer_object GL_ARB_point_parameters GL_ARB_point_sprite GL_ARB_polygon_offset_clamp GL_ARB_post_depth_coverage GL_ARB_program_interface_query GL_ARB_provoki
ng_vertex GL_ARB_query_buffer_object GL_ARB_robust_buffer_access_behavior GL_ARB_robustness GL_ARB_sample_locations GL_ARB_sample_shading GL_ARB_sampler_objects GL_ARB_seamless_cube_map GL_ARB_seamless_cubemap_per_texture GL_ARB_separate_shader_objects GL_ARB_shader_atomic_counter_ops GL_ARB_shader_atomic_counters GL_ARB_shader_ballot GL_ARB_shader_bit_encoding GL_ARB_shader_clock GL_ARB_shader_draw_parameters GL_ARB_shader_group_vote GL_ARB_shader_image_load_store GL_ARB_shader_image_size GL_ARB_shader_objects GL_ARB_shader_precision GL_ARB_shader_storage_buffer_object GL_ARB_shader_subroutine GL_ARB_shader_texture_image_samples GL_ARB_shader_texture_lod GL_ARB_shading_language_100 GL_ARB_shader_viewport_layer_array GL_ARB_shading_language_420pack GL_ARB_shading_language_include GL_ARB_shading_language_packing GL_ARB_shadow GL_ARB_sparse_buffer GL_ARB_sparse_texture GL_ARB_sparse_texture2 GL_ARB_sparse_texture_clamp GL_ARB_spirv_extensions GL_ARB_stencil_texturing GL_ARB_sync GL_ARB_tessellation_shader GL_A
RB_texture_barrier GL_ARB_texture_border_clamp GL_ARB_texture_buffer_object GL_ARB_texture_buffer_object_rgb32 GL_ARB_texture_buffer_range GL_ARB_texture_compression GL_ARB_texture_compression_bptc GL_ARB_texture_compression_rgtc GL_ARB_texture_cube_map GL_ARB_texture_cube_map_array GL_ARB_texture_env_add GL_ARB_texture_env_combine GL_ARB_texture_env_crossbar GL_ARB_texture_env_dot3 GL_ARB_texture_filter_anisotropic GL_ARB_texture_filter_minmax GL_ARB_texture_float GL_ARB_texture_gather GL_ARB_texture_mirror_clamp_to_edge GL_ARB_texture_mirrored_repeat GL_ARB_texture_multisample GL_ARB_texture_non_power_of_two GL_ARB_texture_query_levels GL_ARB_texture_query_lod GL_ARB_texture_rectangle GL_ARB_texture_rg GL_ARB_texture_rgb10_a2ui GL_ARB_texture_stencil8 GL_ARB_texture_storage GL_ARB_texture_storage_multisample GL_ARB_texture_swizzle GL_ARB_texture_view GL_ARB_timer_query GL_ARB_transform_feedback2 GL_ARB_transform_feedback3 GL_ARB_transform_feedback_instanced GL_ARB_transform_feedback_overflow_query GL_ARB_t
ranspose_matrix GL_ARB_uniform_buffer_object GL_ARB_vertex_array_bgra GL_ARB_vertex_array_object GL_ARB_vertex_attrib_64bit GL_ARB_vertex_attrib_binding GL_ARB_vertex_buffer_object GL_ARB_vertex_program GL_ARB_vertex_shader GL_ARB_vertex_type_10f_11f_11f_rev GL_ARB_vertex_type_2_10_10_10_rev GL_ARB_viewport_array GL_ARB_window_pos GL_ATI_draw_buffers GL_ATI_texture_float GL_ATI_texture_mirror_once GL_S3_s3tc GL_EXT_texture_env_add GL_EXT_abgr GL_EXT_bgra GL_EXT_bindable_uniform GL_EXT_blend_color GL_EXT_blend_equation_separate GL_EXT_blend_func_separate GL_EXT_blend_minmax GL_EXT_blend_subtract GL_EXT_compiled_vertex_array GL_EXT_Cg_shader GL_EXT_depth_bounds_test GL_EXT_direct_state_access GL_EXT_draw_buffers2 GL_EXT_draw_instanced GL_EXT_draw_range_elements GL_EXT_fog_coord GL_EXT_framebuffer_blit GL_EXT_framebuffer_multisample GL_EXTX_framebuffer_mixed_formats GL_EXT_framebuffer_multisample_blit_scaled GL_EXT_framebuffer_object GL_EXT_framebuffer_sRGB GL_EXT_geometry_shader4 GL_EXT_gpu_program_parameters 
GL_EXT_gpu_shader4 GL_EXT_multi_draw_arrays GL_EXT_multiview_texture_multisample GL_EXT_multiview_timer_query GL_EXT_packed_depth_stencil GL_EXT_packed_float GL_EXT_packed_pixels GL_EXT_pixel_buffer_object GL_EXT_point_parameters GL_EXT_polygon_offset_clamp GL_EXT_post_depth_coverage GL_EXT_provoking_vertex GL_EXT_raster_multisample GL_EXT_rescale_normal GL_EXT_secondary_color GL_EXT_separate_shader_objects GL_EXT_separate_specular_color GL_EXT_shader_image_load_formatted GL_EXT_shader_image_load_store GL_EXT_shader_integer_mix GL_EXT_shadow_funcs GL_EXT_sparse_texture2 GL_EXT_stencil_two_side GL_EXT_stencil_wrap GL_EXT_texture3D GL_EXT_texture_array GL_EXT_texture_buffer_object GL_EXT_texture_compression_dxt1 GL_EXT_texture_compression_latc GL_EXT_texture_compression_rgtc GL_EXT_texture_compression_s3tc GL_EXT_texture_cube_map GL_EXT_texture_edge_clamp GL_EXT_texture_env_combine GL_EXT_texture_env_dot3 GL_EXT_texture_filter_anisotropic GL_EXT_texture_filter_minmax GL_EXT_texture_integer GL_EXT_texture_lod G
L_EXT_texture_lod_bias GL_EXT_texture_mirror_clamp GL_EXT_texture_object GL_EXT_texture_shadow_lod GL_EXT_texture_shared_exponent GL_EXT_texture_sRGB GL_EXT_texture_sRGB_R8 GL_EXT_texture_sRGB_decode GL_EXT_texture_storage GL_EXT_texture_swizzle GL_EXT_timer_query GL_EXT_transform_feedback2 GL_EXT_vertex_array GL_EXT_vertex_array_bgra GL_EXT_vertex_attrib_64bit GL_EXT_window_rectangles GL_EXT_x11_sync_object GL_EXT_import_sync_object GL_NV_robustness_video_memory_purge GL_IBM_rasterpos_clip GL_IBM_texture_mirrored_repeat GL_KHR_context_flush_control GL_KHR_debug GL_EXT_memory_object GL_EXT_memory_object_fd GL_NV_memory_object_sparse GL_KHR_parallel_shader_compile GL_KHR_no_error GL_KHR_robust_buffer_access_behavior GL_KHR_robustness GL_EXT_semaphore GL_EXT_semaphore_fd GL_NV_timeline_semaphore GL_KHR_shader_subgroup GL_KTX_buffer_region GL_NV_alpha_to_coverage_dither_control GL_NV_bindless_multi_draw_indirect GL_NV_bindless_multi_draw_indirect_count GL_NV_bindless_texture GL_NV_blend_equation_advanced GL_NV_
blend_equation_advanced_coherent GL_NVX_blend_equation_advanced_multi_draw_buffers GL_NV_blend_minmax_factor GL_NV_blend_square GL_NV_clip_space_w_scaling GL_NV_command_list GL_NV_compute_program5 GL_NV_compute_shader_derivatives GL_NV_conditional_render GL_NV_conservative_raster GL_NV_conservative_raster_dilate GL_NV_conservative_raster_pre_snap GL_NV_conservative_raster_pre_snap_triangles GL_NV_conservative_raster_underestimation GL_NV_copy_depth_to_color GL_NV_copy_image GL_NV_depth_buffer_float GL_NV_depth_clamp GL_NV_draw_texture GL_NV_draw_vulkan_image GL_NV_ES1_1_compatibility GL_NV_ES3_1_compatibility GL_NV_explicit_multisample GL_NV_feature_query GL_NV_fence GL_NV_fill_rectangle GL_NV_float_buffer GL_NV_fog_distance GL_NV_fragment_coverage_to_color GL_NV_fragment_program GL_NV_fragment_program_option GL_NV_fragment_program2 GL_NV_fragment_shader_barycentric GL_NV_fragment_shader_interlock GL_NV_framebuffer_mixed_samples GL_NV_framebuffer_multisample_coverage GL_NV_geometry_shader4 GL_NV_geometry_sha
der_passthrough GL_NV_gpu_program4 GL_NV_internalformat_sample_query GL_NV_gpu_program4_1 GL_NV_gpu_program5 GL_NV_gpu_program5_mem_extended GL_NV_gpu_program_fp64 GL_NV_gpu_program_multiview GL_NV_gpu_shader5 GL_NV_half_float GL_NV_light_max_exponent GL_NV_memory_attachment GL_NV_mesh_shader GL_NV_multisample_coverage GL_NV_multisample_filter_hint GL_NV_occlusion_query GL_NV_packed_depth_stencil GL_NV_parameter_buffer_object GL_NV_parameter_buffer_object2 GL_NV_path_rendering GL_NV_path_rendering_shared_edge GL_NV_pixel_data_range GL_NV_point_sprite GL_NV_primitive_restart GL_NV_primitive_shading_rate GL_NV_query_resource GL_NV_query_resource_tag GL_NV_register_combiners GL_NV_register_combiners2 GL_NV_representative_fragment_test GL_NV_sample_locations GL_NV_sample_mask_override_coverage GL_NV_scissor_exclusive GL_NV_shader_atomic_counters GL_NV_shader_atomic_float GL_NV_shader_atomic_float64 GL_NV_shader_atomic_fp16_vector GL_NV_shader_atomic_int64 GL_NV_shader_buffer_load GL_NV_shader_storage_buffer_obje
ct GL_NV_shader_subgroup_partitioned GL_NV_shader_texture_footprint GL_NV_shading_rate_image GL_NV_stereo_view_rendering GL_NV_texgen_reflection GL_NV_texture_barrier GL_NV_texture_compression_vtc GL_NV_texture_dirty_tile_map GL_NV_texture_env_combine4 GL_NV_texture_multisample GL_NV_texture_rectangle GL_NV_texture_rectangle_compressed GL_NV_texture_shader GL_NV_texture_shader2 GL_NV_texture_shader3 GL_NV_transform_feedback GL_NV_transform_feedback2 GL_NV_uniform_buffer_unified_memory GL_NV_uniform_buffer_std430_layout GL_NV_vdpau_interop GL_NV_vdpau_interop2 GL_NV_vertex_array_range GL_NV_vertex_array_range2 GL_NV_vertex_attrib_integer_64bit GL_NV_vertex_buffer_unified_memory GL_NV_vertex_program GL_NV_vertex_program1_1 GL_NV_vertex_program2 GL_NV_vertex_program2_option GL_NV_vertex_program3 GL_NV_viewport_array2 GL_NV_viewport_swizzle GL_NVX_conditional_render GL_NV_gpu_multicast GL_NVX_progress_fence GL_NVX_gpu_memory_info GL_NVX_nvenc_interop GL_NV_shader_thread_group GL_NV_shader_thread_shuffle GL_KHR_b
lend_equation_advanced GL_KHR_blend_equation_advanced_coherent GL_OVR_multiview GL_OVR_multiview2 GL_SGIS_generate_mipmap GL_SGIS_texture_lod GL_SGIX_depth_texture GL_SGIX_shadow GL_SUN_slice_accum
OPENGL LOG: Creating OpenGL 4.5 graphics device ; Context level  <OpenGL 4.5> ; Context handle 78455320
[Licensing::Client] Successfully resolved entitlement details
Initialize mono
Mono path[0] = '/home/mochi/Unity/Hub/Editor/2022.3.62f3/Editor/Data/Managed'
Mono path[1] = '/home/mochi/Unity/Hub/Editor/2022.3.62f3/Editor/Data/MonoBleedingEdge/lib/mono/unityjit-linux'
Mono config path = '/home/mochi/Unity/Hub/Editor/2022.3.62f3/Editor/Data/MonoBleedingEdge/etc'
Using monoOptions --debugger-agent=transport=dt_socket,embedding=1,server=y,suspend=n,address=127.0.0.1:56031
Using cacheserver namespaces - metadata:defaultmetadata, artifacts:defaultartifacts
Using cacheserver namespaces - metadata:defaultmetadata, artifacts:defaultartifacts
ImportWorker Server TCP listen port: 0
Begin MonoManager ReloadAssembly
Registering precompiled unity dll's ...
Register platform support module: /home/mochi/Unity/Hub/Editor/2022.3.62f3/Editor/Data/PlaybackEngines/LinuxStandaloneSupport/UnityEditor.LinuxStandalone.Extensions.dll
Registered in 0.002066 seconds.
- Loaded All Assemblies, in  0.155 seconds
Native extension for LinuxStandalone target not found
Mono: successfully reloaded assembly
- Finished resetting the current domain, in  0.134 seconds
Domain Reload Profiling: 288ms
	BeginReloadAssembly (46ms)
		ExecutionOrderSort (0ms)
		DisableScriptedObjects (0ms)
		BackupInstance (0ms)
		ReleaseScriptingObjects (0ms)
		CreateAndSetChildDomain (0ms)
	RebuildCommonClasses (15ms)
	RebuildNativeTypeToScriptingClass (3ms)
	initialDomainReloadingComplete (28ms)
	LoadAllAssembliesAndSetupDomain (63ms)
		LoadAssemblies (45ms)
		RebuildTransferFunctionScriptingTraits (0ms)
		AnalyzeDomain (62ms)
			TypeCache.Refresh (62ms)
				TypeCache.ScanAssembly (54ms)
			ScanForSourceGeneratedMonoScriptInfo (0ms)
			ResolveRequiredComponents (0ms)
	FinalizeReload (134ms)
		ReleaseScriptCaches (0ms)
		RebuildScriptCaches (0ms)
		SetupLoadedEditorAssemblies (108ms)
			LogAssemblyErrors (0ms)
			InitializePlatformSupportModulesInManaged (5ms)
			SetLoadedEditorAssemblies (4ms)
			RefreshPlugins (0ms)
			BeforeProcessingInitializeOnLoad (1ms)
			ProcessInitializeOnLoadAttributes (70ms)
			ProcessInitializeOnLoadMethodAttributes (29ms)
			AfterProcessingInitializeOnLoad (0ms)
			EditorAssembliesLoaded (0ms)
		ExecutionOrderSort2 (0ms)
		AwakeInstancesAfterBackupRestoration (0ms)
[Licensing::Client] Successfully resolved entitlement details
Application.AssetDatabase Initial Refresh Start
[API Updater] Processing imported assemblies took 44 ms (0/0 assembly(ies)).
Assembly Updater Post Process Assets time: 0.045873s
[ScriptCompilation] Requested script compilation because: Assembly Definition File(s) changed
[ScriptCompilation] Requested script compilation because: Assetdatabase observed changes in script compilation related files
[40m[32minfo[39m[22m[49m: Microsoft.Hosting.Lifetime[14]
      Now listening on: http://unix:/tmp/ilpp.sock-fbc0bc3a19f700b5ee7a03e2a0dbddce
[40m[32minfo[39m[22m[49m: Microsoft.Hosting.Lifetime[0]
      Application started. Press Ctrl+C to shut down.
[40m[32minfo[39m[22m[49m: Microsoft.Hosting.Lifetime[0]
      Hosting environment: Production
[40m[32minfo[39m[22m[49m: Microsoft.Hosting.Lifetime[0]
      Content root path: /home/mochi/pros/env3_mochi/
[40m[32minfo[39m[22m[49m: Microsoft.AspNetCore.Hosting.Diagnostics[1]
      Request starting HTTP/2 POST http://ilpp/UnityILPP.PostProcessing/Ping application/grpc -
[40m[32minfo[39m[22m[49m: Microsoft.AspNetCore.Routing.EndpointMiddleware[0]
      Executing endpoint 'gRPC - /UnityILPP.PostProcessing/Ping'
[40m[32minfo[39m[22m[49m: Microsoft.AspNetCore.Routing.EndpointMiddleware[1]
      Executed endpoint 'gRPC - /UnityILPP.PostProcessing/Ping'
[40m[32minfo[39m[22m[49m: Microsoft.AspNetCore.Hosting.Diagnostics[2]
      Request finished HTTP/2 POST http://ilpp/UnityILPP.PostProcessing/Ping application/grpc - - 200 - application/grpc 29.6924ms
Starting: /home/mochi/Unity/Hub/Editor/2022.3.62f3/Editor/Data/bee_backend --ipc --defer-dag-verification --dagfile="Library/Bee/2400b0aE.dag" --continue-on-failure --profile="Library/Bee/backend1.traceevents" ScriptAssemblies
WorkingDir: /home/mochi/pros/env3_mochi
ExitCode: 4 Duration: 0s16ms
[             ] Require frontend run.  Library/Bee/2400b0aE.dag couldn't be loaded
Starting: /home/mochi/Unity/Hub/Editor/2022.3.62f3/Editor/Data/Tools/netcorerun/netcorerun "/home/mochi/Unity/Hub/Editor/2022.3.62f3/Editor/Data/Tools/BuildPipeline/ScriptCompilationBuildProgram.exe" "Library/Bee/2400b0aE.dag.json" "Library/Bee/2400b0aE-inputdata.json" "Library/Bee/buildprogram0.traceevents"
WorkingDir: /home/mochi/pros/env3_mochi
ExitCode: 0 Duration: 0s220ms
Starting: /home/mochi/Unity/Hub/Editor/2022.3.62f3/Editor/Data/bee_backend --ipc --defer-dag-verification --dagfile="Library/Bee/2400b0aE.dag" --continue-on-failure --dagfilejson="Library/Bee/2400b0aE.dag.json" --profile="Library/Bee/backend2.traceevents" ScriptAssemblies
WorkingDir: /home/mochi/pros/env3_mochi
```

## 2026-08-19T09:41:40+08:00

- PWD: `/home/mochi`
- Command: `bash -lc sleep\ 20\;\ echo\ \"Recent\ lifecycle:\"\;\ rg\ -n\ \"AssetDatabase\ Initial\ Refresh\|Application.AssetDatabase\ Initial\ Refresh\|Compiler\ errors\|error\ CS\|Compilation\ failed\|Refresh\ completed\|Application.AssetDatabase\ Initial\ Refresh\ End\"\ /home/mochi/pros/MOCHI_MULTI_PERSON_001/03_source_diff/UNITY_EDITOR.log\ \|\ tail\ -n\ 80\;\ echo\ \"Tail:\"\;\ tail\ -n\ 50\ /home/mochi/pros/MOCHI_MULTI_PERSON_001/03_source_diff/UNITY_EDITOR.log`
- Purpose: Check whether Mochi Unity import finished and extract compiler errors
- Exit code: 0

```text
Failed to create stream fd: Operation not permitted
Failed to create stream fd: Operation not permitted
Failed to create stream fd: Operation not permitted
Recent lifecycle:
225:Application.AssetDatabase Initial Refresh Start
Tail:
Start importing Assets/Low_poly_Kitchen_set/meshes/pan_2.fbx using Guid(41c90cc77d9705349a1d0eafb23b5914) Importer(-1,00000000000000000000000000000000) [PhysX] Initialized MultithreadedTaskDispatcher with 24 workers.
 -> (artifact id: '26b4ed79d4f2951bc67d5b2399ba35b1') in 0.006360 seconds
Start importing Assets/VanillaLoopStudio/FreeSampleAnimationSet/Art/Meshes/LadderSet/SM_Ladder_Top_Round.fbx using Guid(61dc2b274dadeb247bd6b5ab45d2d46e) Importer(-1,00000000000000000000000000000000) [PhysX] Initialized MultithreadedTaskDispatcher with 24 workers.
 -> (artifact id: '408be726704154f30d46b6c597836351') in 0.008435 seconds
Start importing Assets/book 1/source/Textbook.fbx using Guid(8106b170e9a41d64db62c58b6cd38c39) Importer(-1,00000000000000000000000000000000) [PhysX] Initialized MultithreadedTaskDispatcher with 24 workers.
 -> (artifact id: '6907bb126eaf3efd6ad1b2744f07810d') in 0.008801 seconds
Start importing Assets/kitchen props/models/china-plate.fbx using Guid(817905816aef5fb48a1e7cbf50582155) Importer(-1,00000000000000000000000000000000) [PhysX] Initialized MultithreadedTaskDispatcher with 24 workers.
 -> (artifact id: 'cca79d1b688ee78b5ad55a084da6667e') in 0.009148 seconds
Start importing Assets/VanillaLoopStudio/FreeSampleAnimationSet/Art/Meshes/StorageUnitsSet/LockerSingleKnob/100cm/Mesh/SKM_LockerSingleKnob_100cm.fbx using Guid(e1cdc26ce80bb884e9245fdc7832ef80) Importer(-1,00000000000000000000000000000000) [PhysX] Initialized MultithreadedTaskDispatcher with 24 workers.
 -> (artifact id: 'f49b3a2de16e047d2e4c52fd3cd3bf19') in 0.007741 seconds
Start importing Assets/dad/drinking/npc_casual_set_00/Mesh/npc_csl_00_character_01f.fbx using Guid(f14962bf8c2a50544b362f1694bf4149) Importer(-1,00000000000000000000000000000000) [PhysX] Initialized MultithreadedTaskDispatcher with 24 workers.
 -> (artifact id: '28b03e5dff0d6d006a7a43bc893b5b63') in 0.107157 seconds
Start importing Assets/GeniusCrate_Games/Kitchen_Set/Model/Kitchen_Dining_Set/Dining_Table.fbx using Guid(3213cc2c77169584fb06bb98f51bb06c) Importer(-1,00000000000000000000000000000000) [PhysX] Initialized MultithreadedTaskDispatcher with 24 workers.
 -> (artifact id: 'bd645fc0dbf126ef9c8fcd4d87aee260') in 0.048796 seconds
Start importing Assets/object_models/dining taable/source/Table and chair 4/Dining set 4_Vray.max using Guid(42fd372c7ae39ef5da5dcce83d205cb1) Importer(-1,00000000000000000000000000000000) [PhysX] Initialized MultithreadedTaskDispatcher with 24 workers.
Assets/object_models/dining taable/source/Table and chair 4/Dining set 4_Vray.max: 3ds '.max' file importing is only supported on Windows.
Please export to FBX in 3ds Max instead.
 -> (artifact id: '879afa7bfb572f345694ca23ef57e303') in 0.000575 seconds
Start importing Assets/Low_poly_Kitchen_set/meshes/bread_toaster.fbx using Guid(62ed9242478ad22469bf23bafc7aa750) Importer(-1,00000000000000000000000000000000) [PhysX] Initialized MultithreadedTaskDispatcher with 24 workers.
 -> (artifact id: '9619cc122e91caa9c0114a9632635548') in 0.006862 seconds
Start importing Assets/EEJANAI_Team/CookingAnimations/FBX/Plating Food (serving).fbx using Guid(82a39054341697d409216d92749573ad) Importer(-1,00000000000000000000000000000000) [PhysX] Initialized MultithreadedTaskDispatcher with 24 workers.
Keyframe reduction: Ratio: 2.072883%;
 -> (artifact id: 'dc1a350c1b750b4d28ca257ec5e4e58f') in 0.118350 seconds
Start importing Assets/GeniusCrate_Games/Kitchen_Set/Model/Kitchen_Dining_Set/Kitchen_Set_props.fbx using Guid(b2627dd9b6f483049bcaf167c074965f) Importer(-1,00000000000000000000000000000000) [PhysX] Initialized MultithreadedTaskDispatcher with 24 workers.
 -> (artifact id: 'e959b793e05f1dab81912f2182b98bba') in 0.037256 seconds
Start importing Assets/kitchen props/models/knife1.fbx using Guid(d2e2a853635ce0541a57bf54bb3b3249) Importer(-1,00000000000000000000000000000000) [PhysX] Initialized MultithreadedTaskDispatcher with 24 workers.
 -> (artifact id: '6c237ccfc847848e106dbebc4e6bbccb') in 0.006876 seconds
Start importing Assets/object_models/milk_demo/source/6edd6a7953c34780a12fc8483da6ec6a.fbx using Guid(139e5f01aba933407a3706bb95f49944) Importer(-1,00000000000000000000000000000000) [PhysX] Initialized MultithreadedTaskDispatcher with 24 workers.
 -> (artifact id: 'f630e1cefdd528c266f565b4c37ee66a') in 0.008369 seconds
Start importing Assets/object_models/salad/source/ConvenientSalad_LowpolyBake.fbx using Guid(23c53d3c6ec0c24c385af1ee9d8414c8) Importer(-1,00000000000000000000000000000000) [PhysX] Initialized MultithreadedTaskDispatcher with 24 workers.
 -> (artifact id: 'a396561be0af6ad51eab51b9d614c3e1') in 0.032076 seconds
Start importing Assets/Low_poly_Kitchen_set/meshes/pan.fbx using Guid(33afa9321a95db844ab2e3c8d04270e3) Importer(-1,00000000000000000000000000000000) [PhysX] Initialized MultithreadedTaskDispatcher with 24 workers.
 -> (artifact id: 'c821d822ff578cdfa353adbc5a9d2f01') in 0.006752 seconds
Start importing Assets/dad/drinking/npc_casual_set_00/Mesh/npc_hmn_01m.fbx using Guid(4350b309aa35d8241b5a918441629bdc) Importer(-1,00000000000000000000000000000000) [PhysX] Initialized MultithreadedTaskDispatcher with 24 workers.
 -> (artifact id: '958210460c358d420a7a2a22f6d90cb7') in 0.090050 seconds
Start importing Assets/VanillaLoopStudio/FreeSampleAnimationSet/Art/Meshes/StorageUnitsSet/SchoolLockerFullSize/Animations/RightHand/A_Schoo_01_Open_R.fbx using Guid(435d2051994fb6e4c81ecf1eebca3a8a) Importer(-1,00000000000000000000000000000000) [PhysX] Initialized MultithreadedTaskDispatcher with 24 workers.
Keyframe reduction: Ratio: 5.191257%;
 -> (artifact id: 'deabbd7539640fa29d5b444eb45ad2df') in 0.007501 seconds
Start importing Assets/Low_poly_Kitchen_set/meshes/drawer_1.fbx using Guid(7331de611aaf82f488810dc7cfd0f7f7) Importer(-1,00000000000000000000000000000000) [PhysX] Initialized MultithreadedTaskDispatcher with 24 workers.
 -> (artifact id: 'ba14b71d24ac25a177d642dd86336b4e') in 0.008648 seconds
Start importing Assets/animation/PuttingDown.fbx using Guid(732e1f0788cd6c2e3885f7b25cd38f62) Importer(-1,00000000000000000000000000000000) [PhysX] Initialized MultithreadedTaskDispatcher with 24 workers.
Keyframe reduction: Ratio: 17.603308%;
 -> (artifact id: 'f0c86eb4859edf810c6fd130b2c9e36c') in 0.030732 seconds
Start importing Assets/object_models/dad bottle/source/BotellaCoca/Botella.fbx using Guid(93b5f75de119d1cd98f5657f574d4ad2) Importer(-1,00000000000000000000000000000000) [PhysX] Initialized MultithreadedTaskDispatcher with 24 workers.
 -> (artifact id: '5c92a84a89aab5bae003c4c0783c6340') in 0.198333 seconds
Start importing Assets/object_models/dining taable/source/Table and chair 4/Dining set 4.fbx using Guid(93b6e34319f481d7597c222a3714546d) Importer(-1,00000000000000000000000000000000) [PhysX] Initialized MultithreadedTaskDispatcher with 24 workers.
 -> (artifact id: '38abefff3f9def5246c5d7becfeb9a6f') in 0.083798 seconds
Start importing Assets/Low_poly_Kitchen_set/meshes/plate_3.fbx using Guid(93281ea028446a04396ad7292150db97) Importer(-1,00000000000000000000000000000000) [PhysX] Initialized MultithreadedTaskDispatcher with 24 workers.
 -> (artifact id: '62b2a8313c095b3c86dc4795331e28d6') in 0.006831 seconds
Start importing Assets/VanillaLoopStudio/FreeSampleAnimationSet/Art/Meshes/Robot Kyle.fbx using Guid(f3d078323ab376940b6fc44e737c09ac) Importer(-1,00000000000000000000000000000000) [PhysX] Initialized MultithreadedTaskDispatcher with 24 workers.
```

## 2026-08-19T09:42:07+08:00

- PWD: `/home/mochi`
- Command: `bash -lc for\ i\ in\ \$\(seq\ 1\ 12\)\;\ do\ if\ rg\ -q\ \"Application.AssetDatabase\ Initial\ Refresh\ End\|Asset\ Pipeline\ Refresh.\*completed\"\ /home/mochi/pros/MOCHI_MULTI_PERSON_001/03_source_diff/UNITY_EDITOR.log\;\ then\ break\;\ fi\;\ sleep\ 5\;\ done\;\ echo\ \"Compiler\ diagnostics:\"\;\ rg\ -n\ \"error\ CS\[0-9\]+\|Scripts\ have\ compiler\ errors\|Compilation\ failed\"\ /home/mochi/pros/MOCHI_MULTI_PERSON_001/03_source_diff/UNITY_EDITOR.log\ \|\ tail\ -n\ 80\ \|\|\ true\;\ echo\ \"Completion\ markers:\"\;\ rg\ -n\ \"Initial\ Refresh\ End\|Refresh.\*completed\|Total\ AssetImport\"\ /home/mochi/pros/MOCHI_MULTI_PERSON_001/03_source_diff/UNITY_EDITOR.log\ \|\ tail\ -n\ 20\ \|\|\ true\;\ tail\ -n\ 20\ /home/mochi/pros/MOCHI_MULTI_PERSON_001/03_source_diff/UNITY_EDITOR.log`
- Purpose: Wait for Mochi Unity first import, then report compiler status
- Exit code: 0

```text
Failed to create stream fd: Operation not permitted
Failed to create stream fd: Operation not permitted
Failed to create stream fd: Operation not permitted
Compiler diagnostics:
Completion markers:
15414:Application.AssetDatabase Initial Refresh End
gi::BakeBackendSwitch: switching bake backend from 3 to 1.
[00:00:00] Builtin Sky manager started.
Couldn't find a readme
UnityEngine.StackTraceUtility:ExtractStackTrace () (at /home/bokken/build/output/unity/unity/Runtime/Export/Scripting/StackTrace.cs:37)
UnityEngine.DebugLogHandler:LogFormat (UnityEngine.LogType,UnityEngine.Object,string,object[])
UnityEngine.Logger:Log (UnityEngine.LogType,object)
UnityEngine.Debug:Log (object)
ReadmeEditor:SelectReadme () (at Assets/TutorialInfo/Scripts/Editor/ReadmeEditor.cs:90)
ReadmeEditor:SelectReadmeAutomatically () (at Assets/TutorialInfo/Scripts/Editor/ReadmeEditor.cs:58)
UnityEditor.EditorApplication:Internal_CallDelayFunctions () (at /home/bokken/build/output/unity/unity/Editor/Mono/EditorApplication.cs:395)

(Filename: Assets/TutorialInfo/Scripts/Editor/ReadmeEditor.cs Line: 90)

[00:00:00] Finished 1 Bake Ambient Probe job (0.00s execute, 0.00s integrate, 0.07s wallclock)
[Licensing::Client] Successfully updated the access token
[Licensing::Module] Successfully updated access token: "b7XBZw36"... (expires: 2027-08-19T01:42:11Z)
EditorUpdateCheck: Failed The requested URL returned error: 404
Project ID request failed, Reason: The requested URL returned error: 404 (404).
Unknown Unity Connect error (400). Please contact support at support@unity.com while processing request "https://core.cloud.unity3d.com/api/projects/41f90b00-063e-4bac-a7ce-29339534e415", HTTP error code 404
.```

## 2026-08-19T09:42:37+08:00

- PWD: `/home/mochi`
- Command: `bash -lc xwininfo\ -root\ -tree\ \|\ rg\ -i\ \"env3_mochi\|Unity\ 2022\|SampleScene\"\ \|\ tail\ -n\ 40`
- Purpose: Identify the Mochi Unity editor window without touching original Wenny editor
- Exit code: 0

```text
     0xa006a5 "Unity - env3_mochi - Untitled - Windows, Mac, Linux - Unity 2022.3.62f3 <OpenGL 4.5>": ("mutter-x11-frames" "mutter-x11-frames")  1256x807+661+143  +661+143
        0x220060c "Unity - env3_mochi - Untitled - Windows, Mac, Linux - Unity 2022.3.62f3 <OpenGL 4.5>": ("Unity" "Unity")  1206x720+25+62  +686+205
```

## 2026-08-19T09:42:44+08:00

- PWD: `/home/mochi`
- Command: `/home/mochi/pros/wenny_x11_key`
- Purpose: Inspect available X11 key helper usage for safe Mochi editor automation
- Exit code: 2

```text
```

## 2026-08-19T09:42:53+08:00

- PWD: `/home/mochi`
- Command: `sed -n 1\,200p /home/mochi/pros/wenny_x11_key.c`
- Purpose: Inspect X11 helper source to determine exact safe invocation
- Exit code: 0

```text
#include <X11/Xlib.h>
#include <X11/keysym.h>
#include <stdio.h>
#include <stdlib.h>
#include <unistd.h>

extern int XTestFakeKeyEvent(Display *, unsigned int, Bool, unsigned long);

int main(int argc, char **argv) {
    if (argc != 3) return 2;
    Window window = (Window)strtoul(argv[1], NULL, 0);
    char key = argv[2][0];
    Display *display = XOpenDisplay(NULL);
    if (!display) { fprintf(stderr, "cannot open display\n"); return 3; }
    XRaiseWindow(display, window);
    XSetInputFocus(display, window, RevertToParent, CurrentTime);
    XFlush(display);
    usleep(500000);
    KeyCode ctrl = XKeysymToKeycode(display, XK_Control_L);
    KeySym sym = (key >= 'a' && key <= 'z') ? XK_a + (key - 'a') : NoSymbol;
    KeyCode code = XKeysymToKeycode(display, sym);
    XTestFakeKeyEvent(display, ctrl, True, CurrentTime);
    XTestFakeKeyEvent(display, code, True, CurrentTime);
    XTestFakeKeyEvent(display, code, False, CurrentTime);
    XTestFakeKeyEvent(display, ctrl, False, CurrentTime);
    XFlush(display);
    XCloseDisplay(display);
    printf("sent Ctrl+%c to window 0x%lx\n", key, window);
    return 0;
}
```

## 2026-08-19T09:42:59+08:00

- PWD: `/home/mochi/pros/env3_mochi`
- Command: `find Assets/Editor -maxdepth 2 -type f -print`
- Purpose: Inspect copied editor automation before adding Mochi-only scene launcher
- Exit code: 0

```text
Assets/Editor/CameraFixTool.cs
Assets/Editor/CameraFixTool.cs.meta
```

## 2026-08-19T09:43:13+08:00

- PWD: `/home/mochi`
- Command: `bash -lc sleep\ 8\;\ rg\ -n\ \"error\ CS\[0-9\]+\|Scripts\ have\ compiler\ errors\|Compilation\ failed\"\ /home/mochi/pros/MOCHI_MULTI_PERSON_001/03_source_diff/UNITY_EDITOR.log\ \|\ tail\ -n\ 50\ \|\|\ true\;\ tail\ -n\ 20\ /home/mochi/pros/MOCHI_MULTI_PERSON_001/03_source_diff/UNITY_EDITOR.log`
- Purpose: Wait for Mochi editor launcher compilation and verify no C# errors
- Exit code: 0

```text
Failed to create stream fd: Operation not permitted
Failed to create stream fd: Operation not permitted
Failed to create stream fd: Operation not permitted
UnityEngine.Logger:Log (UnityEngine.LogType,object)
UnityEngine.Debug:Log (object)
ReadmeEditor:SelectReadme () (at Assets/TutorialInfo/Scripts/Editor/ReadmeEditor.cs:90)
ReadmeEditor:SelectReadmeAutomatically () (at Assets/TutorialInfo/Scripts/Editor/ReadmeEditor.cs:58)
UnityEditor.EditorApplication:Internal_CallDelayFunctions () (at /home/bokken/build/output/unity/unity/Editor/Mono/EditorApplication.cs:395)

(Filename: Assets/TutorialInfo/Scripts/Editor/ReadmeEditor.cs Line: 90)

[00:00:00] Finished 1 Bake Ambient Probe job (0.00s execute, 0.00s integrate, 0.07s wallclock)
[Licensing::Client] Successfully updated the access token
[Licensing::Module] Successfully updated access token: "b7XBZw36"... (expires: 2027-08-19T01:42:11Z)
EditorUpdateCheck: Failed The requested URL returned error: 404
Project ID request failed, Reason: The requested URL returned error: 404 (404).
Unknown Unity Connect error (400). Please contact support at support@unity.com while processing request "https://core.cloud.unity3d.com/api/projects/41f90b00-063e-4bac-a7ce-29339534e415", HTTP error code 404
.[Licensing::Client] Successfully updated the access token
[Licensing::Module] Successfully updated access token: "b7XBZw36"... (expires: 2027-08-19T01:42:12Z)
Project ID request failed, Reason: The requested URL returned error: 404 (404).
Unknown Unity Connect error (400). Please contact support at support@unity.com while processing request "https://core.cloud.unity3d.com/api/projects/41f90b00-063e-4bac-a7ce-29339534e415", HTTP error code 404
.Asset Pipeline Refresh (id=b915aeebe1728dab5b8e7a9ab6529106): Total: 0.056 seconds - Initiated by RefreshV2(AllowForceSynchronousImport)
TrimDiskCacheJob: Current cache size 0mb
```

## 2026-08-19T09:43:46+08:00

- PWD: `/home/mochi`
- Command: `/home/mochi/pros/wenny_x11_key 0x220060c m`
- Purpose: Invoke Mochi-only Ctrl+M experiment launcher on the exact env3_mochi Unity window
- Exit code: 0

```text
sent Ctrl+m to window 0x220060c
```

## 2026-08-19T09:45:56+08:00

- PWD: `/home/mochi`
- Command: `bash -lc sleep\ 8\;\ echo\ \"Unity\ markers:\"\;\ rg\ -n\ \"MochiLauncher\|Experiment\|Mochi\|StartExperiment\|error\ CS\|NullReferenceException\"\ /home/mochi/pros/MOCHI_MULTI_PERSON_001/03_source_diff/UNITY_EDITOR.log\ \|\ tail\ -n\ 100\;\ echo\ \"Backend\ readiness:\"\;\ curl\ -sS\ http://127.0.0.1:5001/ready`
- Purpose: Verify SampleScene play mode and MOCHI_DUAL_001 startup in Unity/backend logs
- Exit code: 0

```text
Unity markers:
906:Start importing Assets/ExperimentConfigs using Guid(04b2cf3d8ac94f8c84d1c01db4001001) Importer(-1,00000000000000000000000000000000) [PhysX] Initialized MultithreadedTaskDispatcher with 24 workers.
9532:Start importing Assets/ExperimentRunner.cs using Guid(ec3eec881a531a94ca3baa8e92f469d7) Importer(-1,00000000000000000000000000000000) [PhysX] Initialized MultithreadedTaskDispatcher with 24 workers.
14667:Start importing Assets/ExperimentConfigs/calendar_CAL_EXP_001.json using Guid(ca1e0001000100010001000100010001) Importer(-1,00000000000000000000000000000000) [PhysX] Initialized MultithreadedTaskDispatcher with 24 workers.
15522:Start importing Assets/Editor/MochiExperimentLauncher.cs using Guid(1489c3fe679228c66a42c1f39fca0714) Importer(-1,00000000000000000000000000000000) [PhysX] Initialized MultithreadedTaskDispatcher with 24 workers.
Backend readiness:
{"affinity_count":0,"ready":false,"zone_count":0,"zones":[]}
```

## 2026-08-19T09:46:44+08:00

- PWD: `/home/mochi`
- Command: `bash -lc xwininfo\ -root\ -tree\ \|\ rg\ -i\ \"env3_mochi\"\;\ tail\ -n\ 80\ /home/mochi/pros/MOCHI_MULTI_PERSON_001/03_source_diff/UNITY_EDITOR.log`
- Purpose: Re-identify Mochi Unity window and inspect editor state after shortcut
- Exit code: 0

```text
     0xa006a5 "Unity - env3_mochi - Untitled - Windows, Mac, Linux - Unity 2022.3.62f3 <OpenGL 4.5>": ("mutter-x11-frames" "mutter-x11-frames")  1256x807+661+143  +661+143
        0x220060c "Unity - env3_mochi - Untitled - Windows, Mac, Linux - Unity 2022.3.62f3 <OpenGL 4.5>": ("Unity" "Unity")  1206x720+25+62  +686+205
Native extension for LinuxStandalone target not found
[MODES] ModeService[none].Initialize
[MODES] ModeService[none].LoadModes
[MODES] Loading mode Default (0) for mode-current-id-env
[PhysX] Initialized MultithreadedTaskDispatcher with 24 workers.
Mono: successfully reloaded assembly
- Finished resetting the current domain, in  0.642 seconds
Domain Reload Profiling: 997ms
	BeginReloadAssembly (181ms)
		ExecutionOrderSort (0ms)
		DisableScriptedObjects (22ms)
		BackupInstance (0ms)
		ReleaseScriptingObjects (1ms)
		CreateAndSetChildDomain (67ms)
	RebuildCommonClasses (16ms)
	RebuildNativeTypeToScriptingClass (3ms)
	initialDomainReloadingComplete (15ms)
	LoadAllAssembliesAndSetupDomain (139ms)
		LoadAssemblies (152ms)
		RebuildTransferFunctionScriptingTraits (0ms)
		AnalyzeDomain (18ms)
			TypeCache.Refresh (7ms)
				TypeCache.ScanAssembly (0ms)
			ScanForSourceGeneratedMonoScriptInfo (7ms)
			ResolveRequiredComponents (3ms)
	FinalizeReload (642ms)
		ReleaseScriptCaches (0ms)
		RebuildScriptCaches (0ms)
		SetupLoadedEditorAssemblies (228ms)
			LogAssemblyErrors (0ms)
			InitializePlatformSupportModulesInManaged (5ms)
			SetLoadedEditorAssemblies (2ms)
			RefreshPlugins (0ms)
			BeforeProcessingInitializeOnLoad (83ms)
			ProcessInitializeOnLoadAttributes (104ms)
			ProcessInitializeOnLoadMethodAttributes (33ms)
			AfterProcessingInitializeOnLoad (2ms)
			EditorAssembliesLoaded (0ms)
		ExecutionOrderSort2 (0ms)
		AwakeInstancesAfterBackupRestoration (189ms)
Refreshing native plugins compatible for Editor in 0.40 ms, found 2 plugins.
Preloading 0 native plugins for Editor in 0.00 ms.
Asset Pipeline Refresh (id=3b3040562af968d7cae3490dfe7e9933): Total: 2.253 seconds - Initiated by RefreshV2(AllowForceSynchronousImport)
	Summary:
		Imports: total=1 (actual=1, local cache=0, cache server=0)
		Asset DB Process Time: managed=1 ms, native=402 ms
		Asset DB Callback time: managed=16 ms, native=4 ms
		Scripting: domain reloads=1, domain reload time=1011 ms, compile time=816 ms, other=0 ms
		Project Asset Count: scripts=5115, non-scripts=1994
		Asset File Changes: new=1, changed=1, moved=0, deleted=0
		Scan Filter Count: 1
	InvokeBeforeRefreshCallbacks: 0.080ms
	ApplyChangesToAssetFolders: 0.070ms
	Scan: 163.377ms
	OnSourceAssetsModified: 1.060ms
	GetAllGuidsForCategorization: 0.388ms
	CategorizeAssets: 63.818ms
	ImportOutOfDateAssets: 668.969ms (-159.776ms without children)
		ImportManagerImport: 9.516ms (3.073ms without children)
			ImportInProcess: 6.436ms
			UpdateCategorizedAssets: 0.007ms
		CompileScripts: 816.315ms
		CollectScriptTypesHashes: 0.008ms
		ReloadNativeAssets: 0.000ms
		UnloadImportedAssets: 0.428ms
		ReloadImportedAssets: 0.000ms
		EnsureUptoDateAssetsAreRegisteredWithGuidPM: 1.054ms
		InitializingProgressBar: 0.000ms
		PostProcessAllAssetNotificationsAddChangedAssets: 0.000ms
		OnDemandSchedulerStart: 1.424ms
	PostProcessAllAssets: 15.140ms
	Hotreload: 4.824ms
	GatherAllCurrentPrimaryArtifactRevisions: 0.997ms
	UnloadStreamsBegin: 0.195ms
	PersistCurrentRevisions: 0.290ms
	UnloadStreamsEnd: 0.041ms
	GenerateScriptTypeHashes: 0.619ms
	Untracked: 1333.660ms
[Licensing::Client] Successfully resolved entitlement details
Asset Pipeline Refresh (id=d3e889c1fc706af319cd17d63b6c65a9): Total: 0.048 seconds - Initiated by RefreshV2(AllowForceSynchronousImport)
```

## 2026-08-19T09:47:39+08:00

- PWD: `/home/mochi`
- Command: `bash -lc ls\ -l\ /home/mochi/pros/MOCHI_MULTI_PERSON_001/RUN_MOCHI_DUAL_001\*\;\ tail\ -n\ 100\ /home/mochi/pros/MOCHI_MULTI_PERSON_001/03_source_diff/UNITY_EDITOR.log`
- Purpose: Inspect request marker and newest Mochi Unity log entries
- Exit code: 0

```text
Failed to create stream fd: Operation not permitted
Failed to create stream fd: Operation not permitted
Failed to create stream fd: Operation not permitted
-rw-rw-r-- 1 mochi mochi 15 Aug 19 09:46 /home/mochi/pros/MOCHI_MULTI_PERSON_001/RUN_MOCHI_DUAL_001.request
WorkingDir: /home/mochi/pros/env3_mochi
ExitCode: 0 Duration: 0s347ms
Starting: /home/mochi/Unity/Hub/Editor/2022.3.62f3/Editor/Data/bee_backend --ipc --defer-dag-verification --dagfile="Library/Bee/2400b0aE.dag" --continue-on-failure --dagfilejson="Library/Bee/2400b0aE.dag.json" --profile="Library/Bee/backend2.traceevents" ScriptAssemblies
WorkingDir: /home/mochi/pros/env3_mochi
ExitCode: 0 Duration: 0s215ms
Finished compiling graph: 523 nodes, 6926 flattened edges (6068 ToBuild, 96 ToUse), maximum node priority 398
[283/520    0s] WriteText Library/Bee/artifacts/2400b0aE.dag/Assembly-CSharp-Editor.rsp
[517/520    0s] Csc Library/Bee/artifacts/2400b0aE.dag/Assembly-CSharp-Editor.dll (+2 others)
[518/520    0s] CopyFiles Library/ScriptAssemblies/Assembly-CSharp-Editor.pdb
[519/520    0s] CopyFiles Library/ScriptAssemblies/Assembly-CSharp-Editor.dll
*** Tundra build success (0.17 seconds), 4 items updated, 520 evaluated
Reloading assemblies after forced synchronous recompile.
Begin MonoManager ReloadAssembly
Total cache size 15584216
Total cache size after purge 15584216
Symbol file LoadedFromMemory is not a mono symbol file
- Loaded All Assemblies, in  0.352 seconds
Start importing Assets/Editor/MochiExperimentLauncher.cs using Guid(1489c3fe679228c66a42c1f39fca0714) Importer(-1,00000000000000000000000000000000) [PhysX] Initialized MultithreadedTaskDispatcher with 24 workers.
 -> (artifact id: 'a363604d117eeababde94a6a2c74cc8f') in 0.006350 seconds
Refreshing native plugins compatible for Editor in 0.40 ms, found 2 plugins.
Native extension for LinuxStandalone target not found
[MODES] ModeService[none].Initialize
[MODES] ModeService[none].LoadModes
[MODES] Loading mode Default (0) for mode-current-id-env
[PhysX] Initialized MultithreadedTaskDispatcher with 24 workers.
Mono: successfully reloaded assembly
- Finished resetting the current domain, in  0.642 seconds
Domain Reload Profiling: 997ms
	BeginReloadAssembly (181ms)
		ExecutionOrderSort (0ms)
		DisableScriptedObjects (22ms)
		BackupInstance (0ms)
		ReleaseScriptingObjects (1ms)
		CreateAndSetChildDomain (67ms)
	RebuildCommonClasses (16ms)
	RebuildNativeTypeToScriptingClass (3ms)
	initialDomainReloadingComplete (15ms)
	LoadAllAssembliesAndSetupDomain (139ms)
		LoadAssemblies (152ms)
		RebuildTransferFunctionScriptingTraits (0ms)
		AnalyzeDomain (18ms)
			TypeCache.Refresh (7ms)
				TypeCache.ScanAssembly (0ms)
			ScanForSourceGeneratedMonoScriptInfo (7ms)
			ResolveRequiredComponents (3ms)
	FinalizeReload (642ms)
		ReleaseScriptCaches (0ms)
		RebuildScriptCaches (0ms)
		SetupLoadedEditorAssemblies (228ms)
			LogAssemblyErrors (0ms)
			InitializePlatformSupportModulesInManaged (5ms)
			SetLoadedEditorAssemblies (2ms)
			RefreshPlugins (0ms)
			BeforeProcessingInitializeOnLoad (83ms)
			ProcessInitializeOnLoadAttributes (104ms)
			ProcessInitializeOnLoadMethodAttributes (33ms)
			AfterProcessingInitializeOnLoad (2ms)
			EditorAssembliesLoaded (0ms)
		ExecutionOrderSort2 (0ms)
		AwakeInstancesAfterBackupRestoration (189ms)
Refreshing native plugins compatible for Editor in 0.40 ms, found 2 plugins.
Preloading 0 native plugins for Editor in 0.00 ms.
Asset Pipeline Refresh (id=3b3040562af968d7cae3490dfe7e9933): Total: 2.253 seconds - Initiated by RefreshV2(AllowForceSynchronousImport)
	Summary:
		Imports: total=1 (actual=1, local cache=0, cache server=0)
		Asset DB Process Time: managed=1 ms, native=402 ms
		Asset DB Callback time: managed=16 ms, native=4 ms
		Scripting: domain reloads=1, domain reload time=1011 ms, compile time=816 ms, other=0 ms
		Project Asset Count: scripts=5115, non-scripts=1994
		Asset File Changes: new=1, changed=1, moved=0, deleted=0
		Scan Filter Count: 1
	InvokeBeforeRefreshCallbacks: 0.080ms
	ApplyChangesToAssetFolders: 0.070ms
	Scan: 163.377ms
	OnSourceAssetsModified: 1.060ms
	GetAllGuidsForCategorization: 0.388ms
	CategorizeAssets: 63.818ms
	ImportOutOfDateAssets: 668.969ms (-159.776ms without children)
		ImportManagerImport: 9.516ms (3.073ms without children)
			ImportInProcess: 6.436ms
			UpdateCategorizedAssets: 0.007ms
		CompileScripts: 816.315ms
		CollectScriptTypesHashes: 0.008ms
		ReloadNativeAssets: 0.000ms
		UnloadImportedAssets: 0.428ms
		ReloadImportedAssets: 0.000ms
		EnsureUptoDateAssetsAreRegisteredWithGuidPM: 1.054ms
		InitializingProgressBar: 0.000ms
		PostProcessAllAssetNotificationsAddChangedAssets: 0.000ms
		OnDemandSchedulerStart: 1.424ms
	PostProcessAllAssets: 15.140ms
	Hotreload: 4.824ms
	GatherAllCurrentPrimaryArtifactRevisions: 0.997ms
	UnloadStreamsBegin: 0.195ms
	PersistCurrentRevisions: 0.290ms
	UnloadStreamsEnd: 0.041ms
	GenerateScriptTypeHashes: 0.619ms
	Untracked: 1333.660ms
[Licensing::Client] Successfully resolved entitlement details
Asset Pipeline Refresh (id=d3e889c1fc706af319cd17d63b6c65a9): Total: 0.048 seconds - Initiated by RefreshV2(AllowForceSynchronousImport)
```

## 2026-08-19T09:47:04+08:00

- PWD: `/home/mochi`
- Command: `bash -lc for\ i\ in\ \$\(seq\ 1\ 12\)\;\ do\ if\ rg\ -q\ \"\\\[MochiLauncher\\\]\"\ /home/mochi/pros/MOCHI_MULTI_PERSON_001/03_source_diff/UNITY_EDITOR.log\;\ then\ break\;\ fi\;\ sleep\ 3\;\ done\;\ rg\ -n\ \"MochiLauncher\|MOCHI\|ExperimentRunner\|NullReferenceException\|error\ CS\"\ /home/mochi/pros/MOCHI_MULTI_PERSON_001/03_source_diff/UNITY_EDITOR.log\ \|\ tail\ -n\ 120\;\ ls\ -1\ /home/mochi/pros/MOCHI_MULTI_PERSON_001/RUN_MOCHI_DUAL_001\*`
- Purpose: Wait for Mochi request-driven scene launch and report startup state
- Exit code: 0

```text
Failed to create stream fd: Operation not permitted
Failed to create stream fd: Operation not permitted
Failed to create stream fd: Operation not permitted
40:/home/mochi/pros/MOCHI_MULTI_PERSON_001/03_source_diff/UNITY_EDITOR.log
9532:Start importing Assets/ExperimentRunner.cs using Guid(ec3eec881a531a94ca3baa8e92f469d7) Importer(-1,00000000000000000000000000000000) [PhysX] Initialized MultithreadedTaskDispatcher with 24 workers.
/home/mochi/pros/MOCHI_MULTI_PERSON_001/RUN_MOCHI_DUAL_001.request
```

## 2026-08-19T09:48:47+08:00

- PWD: `/home/mochi`
- Command: `/home/mochi/pros/wenny_x11_key 0x220060c r`
- Purpose: Force Mochi Unity asset refresh so request-aware launcher recompiles
- Exit code: 0

```text
sent Ctrl+r to window 0x220060c
```

## 2026-08-19T09:48:59+08:00

- PWD: `/home/mochi`
- Command: `bash -lc for\ i\ in\ \$\(seq\ 1\ 12\)\;\ do\ if\ rg\ -q\ \"\\\[MochiLauncher\\\]\"\ /home/mochi/pros/MOCHI_MULTI_PERSON_001/03_source_diff/UNITY_EDITOR.log\;\ then\ break\;\ fi\;\ sleep\ 3\;\ done\;\ rg\ -n\ \"MochiLauncher\|MOCHI\|Start\ exp\|Running\|NullReferenceException\|error\ CS\"\ /home/mochi/pros/MOCHI_MULTI_PERSON_001/03_source_diff/UNITY_EDITOR.log\ \|\ tail\ -n\ 160\;\ ls\ -1\ /home/mochi/pros/MOCHI_MULTI_PERSON_001/RUN_MOCHI_DUAL_001\*`
- Purpose: Confirm request consumption, SampleScene opening, and experiment play start
- Exit code: 0

```text
Failed to create stream fd: Operation not permitted
Failed to create stream fd: Operation not permitted
Failed to create stream fd: Operation not permitted
40:/home/mochi/pros/MOCHI_MULTI_PERSON_001/03_source_diff/UNITY_EDITOR.log
/home/mochi/pros/MOCHI_MULTI_PERSON_001/RUN_MOCHI_DUAL_001.request
```

## 2026-08-19T09:49:41+08:00

- PWD: `/home/mochi/pros/env3_mochi`
- Command: `strings Library/ScriptAssemblies/Assembly-CSharp-Editor.dll`
- Purpose: Verify compiled editor assembly contains the Mochi request-aware launcher
- Exit code: 0

```text
!This program cannot be run in DOS mode.
.text
`.rsrc
@.reloc
+%~&
4Dsa
prP	
@@["
-9rh
*.s"
*.s.
BSJB
v4.0.30319
#Strings
#GUID
#Blob
<>9__3_0
<Update>b__3_0
<>c__DisplayClass5_0
<>c__DisplayClass6_0
<Inspect>b__0
<ApplyFix>b__0
__StaticArrayInitTypeSize=161
<>9__3_1
<Update>b__3_1
<>9__5_1
<Inspect>b__5_1
<>9__6_1
<ApplyFix>b__6_1
IEnumerable`1
IOrderedEnumerable`1
IEnumerator`1
Request`1
UnitySourceGeneratedAssemblyMonoScriptTypes_v1
Color32
GetPixels32
Int32
<>9__3_2
<Update>b__3_2
<>9__6_2
<ApplyFix>b__6_2
<Inspect>b__2
Func`2
__StaticArrayInitTypeSize=213
<>9__3_3
<Update>b__3_3
<>9__5_3
<Inspect>b__5_3
Vector3
60923304EAEC15C46EE4D6ED8C15E050856C4B44B4E004C3DBC662733CC3A364
<>9__3_4
<Update>b__3_4
<>9__5_4
<Inspect>b__5_4
<Module>
<PrivateImplementationDetails>
Texture2D
C9021F79904C7CFC156CCC8D2E91B2EFBC52431944601E7F5D87A98176DBD9AD
EncodeToPNG
EndGUI
BeginGUI
OnHeaderGUI
OnInspectorGUI
OpenURL
System.IO
Camera
TypesData
FilePathsData
MonoScriptData
mscorlib
System.Collections.Generic
get_enabled
set_enabled
get_IsCompleted
m_Initialized
SerializeField
GetMethod
k_Space
FlexibleSpace
StatusCode
OpenSceneMode
get_isPlayingOrWillChangePlaymode
EnterPlaymode
get_magnitude
get_message
Take
Invoke
Enumerable
IDisposable
Double
RuntimeFieldHandle
RuntimeTypeHandle
GetTypeFromHandle
File
title
UnityEngine.IMGUIModule
UnityEngine.CoreModule
UnityEditor.CoreModule
UnityEngine.JSONSerializeModule
UnityEngine.TextRenderingModule
UnityEngine.ImageConversionModule
GUIStyle
m_TitleStyle
get_TitleStyle
m_HeadingStyle
get_HeadingStyle
m_LinkStyle
get_LinkStyle
m_ButtonStyle
get_ButtonStyle
FontStyle
set_fontStyle
m_BodyStyle
get_BodyStyle
s_ShowedReadmeSessionStateName
get_name
SelectReadme
DateTime
get_nearClipPlane
get_farClipPlane
SaveScene
OpenScene
get_scene
AppendLine
DrawLine
Combine
UnityEngine
ValueType
FindObjectsOfType
GetType
Where
System.Core
RenderTexture
get_targetTexture
set_targetTexture
MethodBase
AssetDatabase
Dispose
TryParse
Update
update
Delegate
DestroyImmediate
Encapsulate
CameraState
EditorBrowsableState
GUIStyleState
SessionState
get_white
InitializeOnLoadAttribute
CompilerGeneratedAttribute
GeneratedCodeAttribute
DebuggableAttribute
EditorBrowsableAttribute
CompilationRelaxationsAttribute
ParamArrayAttribute
RuntimeCompatibilityAttribute
Byte
SetActive
get_active
set_active
Move
Remove
set_fontSize
get_size
PathOf
Mathf
get_activeSelf
CompareTag
get_tag
heading
OrderByDescending
LogWarning
ToString
GetString
SetString
get_isPlaying
set_isPlaying
DisplayDialog
Debug
Refresh
get_dataPath
ImagePath
ScenePath
InspectionPath
LoadMainAssetAtPath
GUIDToAssetPath
GetAssetPath
ResultPath
RequestPath
hierarchyPath
set_stretchWidth
get_currentViewWidth
get_depth
get_cullingMask
set_cullingMask
EndVertical
BeginVertical
RemoveTutorial
get_normal
EndHorizontal
BeginHorizontal
LinkLabel
get_label
System.ComponentModel
FileUtil
FindObjectsOfTypeAll
delayCall
Assembly-CSharp-Editor.dll
GetBool
SetBool
CameraFixTool
EEjanaiTeam
MenuItem
System
Transform
get_transform
Boolean
get_xMin
get_main
get_min
Join
icon
ImageConversion
EditorApplication
BeginPlayModeValidation
Section
Selection
System.Reflection
PackageCollection
CallbackFunction
get_position
GUILayoutOption
InvalidOperationException
ToJson
get_miniButton
MethodInfo
PackageInfo
get_zero
set_wordWrap

[output truncated; dedicated artifact retains full output where applicable]
```

## 2026-08-19T09:51:59+08:00

- PWD: `/home/mochi`
- Command: `/home/mochi/pros/wenny_x11_key 0x220060c m`
- Purpose: Invoke recompiled Mochi experiment launcher on exact editor window
- Exit code: 0

```text
sent Ctrl+m to window 0x220060c
```

## 2026-08-19T09:53:16+08:00

- PWD: `/home/mochi`
- Command: `/home/mochi/pros/wenny_x11_key 0x220060c r`
- Purpose: Refresh env3_mochi after reliable InitializeOnLoadMethod launcher change
- Exit code: 0

```text
sent Ctrl+r to window 0x220060c
```

## 2026-08-19T09:58:05+08:00

- PWD: `/home/mochi`
- Command: `bash -lc echo\ \"Unity\ experiment\ markers:\"\;\ rg\ -n\ \"MOCHI\|MochiDual\|StartExperiment\|Start\ exp\|ExperimentRunner\|RunMochi\|Exception\"\ /home/mochi/pros/MOCHI_MULTI_PERSON_001/03_source_diff/UNITY_EDITOR.log\ \|\ tail\ -n\ 160\;\ echo\ \"Ready:\"\;\ curl\ -sS\ http://127.0.0.1:5001/ready\;\ echo\;\ echo\ \"DB\ collections:\"\;\ docker\ exec\ backend3-mongodb\ mongosh\ --quiet\ robot_exp_mochi_multi\ --eval\ \"db.getCollectionNames\(\).sort\(\)\"`
- Purpose: Verify MOCHI_DUAL_001 play-mode startup, backend scene sync, and database creation
- Exit code: 0

```text
Unity experiment markers:
40:/home/mochi/pros/MOCHI_MULTI_PERSON_001/03_source_diff/UNITY_EDITOR.log
1994:Start importing Packages/com.unity.visualscripting/Editor/VisualScripting.Core/Exceptions using Guid(7261815fb7b1c4aeb899c8f9cc18d5d8) Importer(-1,00000000000000000000000000000000) [PhysX] Initialized MultithreadedTaskDispatcher with 24 workers.
2466:Start importing Packages/com.unity.visualscripting/Runtime/VisualScripting.Core/Exceptions using Guid(de71607b17af64bd6905e93e93a2f11c) Importer(-1,00000000000000000000000000000000) [PhysX] Initialized MultithreadedTaskDispatcher with 24 workers.
3778:Start importing Packages/com.unity.visualscripting/Runtime/VisualScripting.Core/Ensure/ExceptionMessages.cs using Guid(516936d95362a47c1bbf1eae0077d930) Importer(-1,00000000000000000000000000000000) [PhysX] Initialized MultithreadedTaskDispatcher with 24 workers.
3914:Start importing Packages/com.unity.ide.visualstudio/Editor/Messaging/ExceptionEventArgs.cs using Guid(917a51fff055ce547b4ad1215321f3da) Importer(-1,00000000000000000000000000000000) [PhysX] Initialized MultithreadedTaskDispatcher with 24 workers.
4026:Start importing Packages/com.unity.visualscripting/Editor/VisualScripting.Core/Exceptions/EditorDebugUtility.cs using Guid(d1e7d8b131d284028b03a61759279d37) Importer(-1,00000000000000000000000000000000) [PhysX] Initialized MultithreadedTaskDispatcher with 24 workers.
4168:Start importing Packages/com.unity.visualscripting/Editor/VisualScripting.Core/Exceptions/UnityEditorInternalException.cs using Guid(225941bd29e0f467386bc14f662d7839) Importer(-1,00000000000000000000000000000000) [PhysX] Initialized MultithreadedTaskDispatcher with 24 workers.
4250:Start importing Packages/com.unity.visualscripting/Runtime/VisualScripting.Core/Dependencies/FullSerializer/fsExceptions.cs using Guid(521bba425c159452e902b0b73f80e68c) Importer(-1,00000000000000000000000000000000) [PhysX] Initialized MultithreadedTaskDispatcher with 24 workers.
4330:Start importing Packages/com.unity.visualscripting/Runtime/VisualScripting.Core/Reflection/GenericClosingException.cs using Guid(82f21756470a44b4a9e0bb6021481946) Importer(-1,00000000000000000000000000000000) [PhysX] Initialized MultithreadedTaskDispatcher with 24 workers.
4436:Start importing Packages/com.unity.visualscripting/Runtime/VisualScripting.Core/Graphs/GraphPointerException.cs using Guid(b217cb060732b439ab2575423ca7eb5d) Importer(-1,00000000000000000000000000000000) [PhysX] Initialized MultithreadedTaskDispatcher with 24 workers.
4798:Start importing Packages/com.unity.test-framework/UnityEditor.TestRunner/CommandLineTest/SetupException.cs using Guid(63572993f2104574099a48392460b211) Importer(-1,00000000000000000000000000000000) [PhysX] Initialized MultithreadedTaskDispatcher with 24 workers.
5160:Start importing Packages/com.unity.visualscripting/Runtime/VisualScripting.Core/Reflection/Operators/AmbiguousOperatorException.cs using Guid(440712d4b1f8a4163805ea5af7bca155) Importer(-1,00000000000000000000000000000000) [PhysX] Initialized MultithreadedTaskDispatcher with 24 workers.
5222:Start importing Packages/com.unity.visualscripting/Runtime/VisualScripting.Flow/Dependencies/NCalc/EvaluationException.cs using Guid(6499d38cb236f4d369ab2ce0e0585ecc) Importer(-1,00000000000000000000000000000000) [PhysX] Initialized MultithreadedTaskDispatcher with 24 workers.
5558:Start importing Packages/com.unity.visualscripting/Runtime/VisualScripting.Core/Exceptions/InvalidConversionException.cs using Guid(052fca7ced5fd4e419bc11f7627bbfc0) Importer(-1,00000000000000000000000000000000) [PhysX] Initialized MultithreadedTaskDispatcher with 24 workers.
6148:Start importing Packages/com.unity.visualscripting/Runtime/VisualScripting.Core/Reflection/Operators/OperatorException.cs using Guid(46d4b046e765e4eeb8d73bbf9f5470ec) Importer(-1,00000000000000000000000000000000) [PhysX] Initialized MultithreadedTaskDispatcher with 24 workers.
6300:Start importing Packages/com.unity.test-framework/UnityEngine.TestRunner/Assertions/InvalidSignatureException.cs using Guid(9650d910fcaefb34cb45f121c1993892) Importer(-1,00000000000000000000000000000000) [PhysX] Initialized MultithreadedTaskDispatcher with 24 workers.
7028:Start importing Packages/com.unity.collab-proxy/Editor/UI/CheckUnityException.cs using Guid(f79c84772bc81844fb9e662249f1e400) Importer(-1,00000000000000000000000000000000) [PhysX] Initialized MultithreadedTaskDispatcher with 24 workers.
7374:Start importing Packages/com.unity.test-framework/UnityEngine.TestRunner/Assertions/UnhandledLogMessageException.cs using Guid(a8ed4063f2beecd41a234a582202f3c4) Importer(-1,00000000000000000000000000000000) [PhysX] Initialized MultithreadedTaskDispatcher with 24 workers.
7438:Start importing Packages/com.unity.visualscripting/Runtime/VisualScripting.Flow/Ports/MissingValuePortInputException.cs using Guid(c897ea0941856453697b4618f9c9d0fc) Importer(-1,00000000000000000000000000000000) [PhysX] Initialized MultithreadedTaskDispatcher with 24 workers.
8068:Start importing Packages/com.unity.visualscripting/Runtime/VisualScripting.Core/Exceptions/InvalidImplementationException.cs using Guid(0a69171d7129543bf9453c8c22067cfe) Importer(-1,00000000000000000000000000000000) [PhysX] Initialized MultithreadedTaskDispatcher with 24 workers.
8134:Start importing Packages/com.unity.visualscripting/Runtime/VisualScripting.Core/Exceptions/UnexpectedEnumValueException.cs using Guid(2aa3ea0a99d074d89ac71b6156691ea1) Importer(-1,00000000000000000000000000000000) [PhysX] Initialized MultithreadedTaskDispatcher with 24 workers.
8226:Start importing Packages/com.unity.visualscripting/Runtime/VisualScripting.Core/Reflection/Operators/InvalidOperatorException.cs using Guid(4a6c6829dd03e4750a1bd7107faa4730) Importer(-1,00000000000000000000000000000000) [PhysX] Initialized MultithreadedTaskDispatcher with 24 workers.
8404:Start importing Packages/com.unity.visualscripting/Runtime/VisualScripting.Core/Graphs/GraphsExceptionUtility.cs using Guid(ba39e771494a542fb9f11fafe2479f54) Importer(-1,00000000000000000000000000000000) [PhysX] Initialized MultithreadedTaskDispatcher with 24 workers.
8542:Start importing Packages/com.unity.ugui/Tests/Runtime/Util/ExceptionUtils.cs using Guid(0b2706df6fdff50448f84a3f6629b40f) Importer(-1,00000000000000000000000000000000) [PhysX] Initialized MultithreadedTaskDispatcher with 24 workers.
8712:Start importing Packages/com.unity.test-framework/UnityEngine.TestRunner/Assertions/UnexpectedLogMessageException.cs using Guid(5b2eeca598284bd4abb4a15c30df1576) Importer(-1,00000000000000000000000000000000) [PhysX] Initialized MultithreadedTaskDispatcher with 24 workers.
9252:Start importing Packages/com.unity.visualscripting/Runtime/VisualScripting.Core/Exceptions/DebugUtility.cs using Guid(5cff42b146c644392b254ff4cd35f1db) Importer(-1,00000000000000000000000000000000) [PhysX] Initialized MultithreadedTaskDispatcher with 24 workers.
9532:Start importing Assets/ExperimentRunner.cs using Guid(ec3eec881a531a94ca3baa8e92f469d7) Importer(-1,00000000000000000000000000000000) [PhysX] Initialized MultithreadedTaskDispatcher with 24 workers.
9604:Start importing Packages/com.unity.test-framework/UnityEditor.TestRunner/TestRun/TestRunCanceledException.cs using Guid(1d45b9d3cf85bee4f99c1492fca8438a) Importer(-1,00000000000000000000000000000000) [PhysX] Initialized MultithreadedTaskDispatcher with 24 workers.
9822:Start importing Packages/com.unity.visualscripting/Runtime/VisualScripting.Core/Connections/InvalidConnectionException.cs using Guid(8dc2791b3a1a24557addbdc57a45b5bd) Importer(-1,00000000000000000000000000000000) [PhysX] Initialized MultithreadedTaskDispatcher with 24 workers.
10608:Start importing Packages/com.unity.test-framework/UnityEngine.TestRunner/Assertions/OutOfOrderExpectedLogMessageException.cs using Guid(2fcdb9402e0a4427bd5bd01f71ecf6d5) Importer(-1,00000000000000000000000000000000) [PhysX] Initialized MultithreadedTaskDispatcher with 24 workers.
10756:Start importing Packages/com.unity.visualscripting/Runtime/VisualScripting.Core/Utilities/ExceptionUtility.cs using Guid(7f804b6c44a294916b0052bae34a42b7) Importer(-1,00000000000000000000000000000000) [PhysX] Initialized MultithreadedTaskDispatcher with 24 workers.
10986:Start importing Packages/com.unity.test-framework/UnityEngine.TestRunner/Assertions/UnityTestTimeoutException.cs using Guid(ffb335140c799c4408411d81789fb05c) Importer(-1,00000000000000000000000000000000) [PhysX] Initialized MultithreadedTaskDispatcher with 24 workers.
14293:Start importing Packages/com.unity.ai.navigation/ValidationExceptions.json using Guid(203bedb65db239c4aa5d9cf073cd3b73) Importer(-1,00000000000000000000000000000000) [PhysX] Initialized MultithreadedTaskDispatcher with 24 workers.
14437:Start importing Packages/com.unity.timeline/ValidationExceptions.json using Guid(7481ef521526b8a41ad9f2d4815ce087) Importer(-1,00000000000000000000000000000000) [PhysX] Initialized MultithreadedTaskDispatcher with 24 workers.
14489:Start importing Packages/com.unity.textmeshpro/ValidationExceptions.json using Guid(c5aeade3b36c0b246936762b3673d9bf) Importer(-1,00000000000000000000000000000000) [PhysX] Initialized MultithreadedTaskDispatcher with 24 workers.
14517:Start importing Packages/com.unity.ide.rider/ValidationExceptions.json using Guid(b6029123aa4ab4e0481a4b3ad8a15af9) Importer(-1,00000000000000000000000000000000) [PhysX] Initialized MultithreadedTaskDispatcher with 24 workers.
14583:Start importing Packages/com.unity.visualscripting/ValidationExceptions.json using Guid(28daaf27186926745a8e1ebf5539c5f8) Importer(-1,00000000000000000000000000000000) [PhysX] Initialized MultithreadedTaskDispatcher with 24 workers.
14595:Start importing Packages/com.unity.ide.visualstudio/ValidationExceptions.json using Guid(788fbcfc0abc6c54b9504cfee3176c22) Importer(-1,00000000000000000000000000000000) [PhysX] Initialized MultithreadedTaskDispatcher with 24 workers.
14709:Start importing Packages/com.unity.settings-manager/ValidationExceptions.json using Guid(4cd118ee0ff29c4488694a444550f59e) Importer(-1,00000000000000000000000000000000) [PhysX] Initialized MultithreadedTaskDispatcher with 24 workers.
14731:Start importing Packages/com.unity.ide.vscode/ValidationExceptions.json using Guid(fc368c32d6432ff4bb374d520000749c) Importer(-1,00000000000000000000000000000000) [PhysX] Initialized MultithreadedTaskDispatcher with 24 workers.
16067:[MochiLauncher] Opened SampleScene; entering Play Mode for MOCHI_DUAL_001.
Ready:
{"affinity_count":0,"ready":false,"zone_count":0,"zones":[]}

DB collections:
[]
```

## 2026-08-19T10:00:22+08:00

- PWD: `/home/mochi`
- Command: `bash -lc echo\ \"Scene\ title:\"\;\ xwininfo\ -root\ -tree\ \|\ rg\ -i\ \"env3_mochi\"\;\ echo\ \"Ready:\"\;\ curl\ -sS\ http://127.0.0.1:5001/ready\;\ echo\;\ echo\ \"Scene\ runner\ config:\"\;\ rg\ -n\ -A20\ -B5\ \"runOnStart:\|scheduleMode:\|autoRunAll:\"\ /home/mochi/pros/env3_mochi/Assets/Scenes/SampleScene.unity\ \|\ head\ -n\ 100\;\ echo\ \"Recent\ log:\"\;\ tail\ -n\ 100\ /home/mochi/pros/MOCHI_MULTI_PERSON_001/03_source_diff/UNITY_EDITOR.log`
- Purpose: Check active Mochi scene, readiness, and ExperimentRunner serialized auto-start flags
- Exit code: 0

```text
Scene title:
     0xa006a5 "Unity - env3_mochi - SampleScene - Windows, Mac, Linux - Unity 2022.3.62f3 <OpenGL 4.5>": ("mutter-x11-frames" "mutter-x11-frames")  1256x807+661+143  +661+143
        0x220060c "Unity - env3_mochi - SampleScene - Windows, Mac, Linux - Unity 2022.3.62f3 <OpenGL 4.5>": ("Unity" "Unity")  1206x720+25+62  +686+205
Ready:
{"affinity_count":0,"ready":false,"zone_count":0,"zones":[]}

Scene runner config:
12132-  m_EditorHideFlags: 0
12133-  m_Script: {fileID: 11500000, guid: ec3eec881a531a94ca3baa8e92f469d7, type: 3}
12134-  m_Name: 
12135-  m_EditorClassIdentifier: 
12136-  mode: 0
12137:  autoRunAll: 1
12138-  experimentType: 0
12139:  scheduleMode: 1
12140-  userMom: {fileID: 1464156698}
12141-  userDad: {fileID: 426001001}
12142-  cameraManager: {fileID: 921712171}
12143-  virtualCameraBrain: {fileID: 1982473817}
12144-  demoCameraController: {fileID: 684579920}
12145-  livingRoomNodes:
12146-  - {fileID: 55496496}
12147-  - {fileID: 1871381808}
12148-  - {fileID: 1625648085}
12149-  - {fileID: 1183909642}
12150-  kitchenNodes:
12151-  - {fileID: 1203532556}
12152-  - {fileID: 977725252}
12153-  - {fileID: 963603337}
12154-  - {fileID: 1503849965}
12155-  dadRoomNodes:
12156-  - {fileID: 1798282032}
12157-  - {fileID: 1603672535}
12158-  - {fileID: 267607256}
12159-  - {fileID: 1074887085}
--
12192-  dadSpot_PhoneDesk: {fileID: 1434620827}
12193-  dadSpot_PhoneSofa: {fileID: 545758892}
12194-  dadSpot_LaySofa: {fileID: 566902054}
12195-  dadSpot_LayBed: {fileID: 175477716}
12196-  dadSpot_WatchSofa: {fileID: 278638933}
12197:  runOnStart: 1
12198-  calendarOverride: {fileID: 0}
12199-  experimentOutputDirectory: /home/mochi/pros/experiments/calendar_exp_001
12200---- !u!1 &1738125032
12201-GameObject:
12202-  m_ObjectHideFlags: 0
12203-  m_CorrespondingSourceObject: {fileID: 0}
12204-  m_PrefabInstance: {fileID: 0}
12205-  m_PrefabAsset: {fileID: 0}
12206-  serializedVersion: 6
12207-  m_Component:
12208-  - component: {fileID: 1738125033}
12209-  m_Layer: 0
12210-  m_Name: Cooking Spot 1
12211-  m_TagString: Untagged
12212-  m_Icon: {fileID: 0}
12213-  m_NavMeshLayer: 0
12214-  m_StaticEditorFlags: 0
12215-  m_IsActive: 1
12216---- !u!4 &1738125033
12217-Transform:
Recent log:
  at Assimp.Unmanaged.UnmanagedLibrary.LoadLibrary () [0x00012] in <d40f2b0ad6814d4c8094142d8473733f>:0 
  at Assimp.AssimpUnity.InitializePlugin () [0x00206] in ./Library/PackageCache/com.unity.robotics.urdf-importer@90f353e435/Runtime/UnityMeshImporter/Plugins/AssimpNet/AssimpUnity.cs:147 

(Filename: ./Library/PackageCache/com.unity.robotics.urdf-importer@90f353e435/Runtime/UnityMeshImporter/Plugins/AssimpNet/AssimpUnity.cs Line: 147)

Loaded scene 'Temp/__Backupscenes/0.backup'
	Deserialize:            9.110 ms
	Integration:            33.850 ms
	Integration of assets:  0.299 ms
	Thread Wait Time:       0.011 ms
	Total Operation Time:   43.270 ms
[RoomArea] 'DadRoom' — cached 4 node(s).
UnityEngine.StackTraceUtility:ExtractStackTrace () (at /home/bokken/build/output/unity/unity/Runtime/Export/Scripting/StackTrace.cs:37)
UnityEngine.DebugLogHandler:LogFormat (UnityEngine.LogType,UnityEngine.Object,string,object[])
UnityEngine.Logger:Log (UnityEngine.LogType,object)
UnityEngine.Debug:Log (object)
RoomArea:Start () (at Assets/RoomArea.cs:31)

(Filename: Assets/RoomArea.cs Line: 31)

[RoomArea] 'LivingRoom' — cached 4 node(s).
UnityEngine.StackTraceUtility:ExtractStackTrace () (at /home/bokken/build/output/unity/unity/Runtime/Export/Scripting/StackTrace.cs:37)
UnityEngine.DebugLogHandler:LogFormat (UnityEngine.LogType,UnityEngine.Object,string,object[])
UnityEngine.Logger:Log (UnityEngine.LogType,object)
UnityEngine.Debug:Log (object)
RoomArea:Start () (at Assets/RoomArea.cs:31)

(Filename: Assets/RoomArea.cs Line: 31)

[DemoCam] Ready
UnityEngine.StackTraceUtility:ExtractStackTrace () (at /home/bokken/build/output/unity/unity/Runtime/Export/Scripting/StackTrace.cs:37)
UnityEngine.DebugLogHandler:LogFormat (UnityEngine.LogType,UnityEngine.Object,string,object[])
UnityEngine.Logger:Log (UnityEngine.LogType,object)
UnityEngine.Debug:Log (object)
DemoCameraController:Start () (at Assets/DemoCameraController.cs:42)

(Filename: Assets/DemoCameraController.cs Line: 42)

[SCM] Registered 'Kitchen': 4 node(s)
UnityEngine.StackTraceUtility:ExtractStackTrace () (at /home/bokken/build/output/unity/unity/Runtime/Export/Scripting/StackTrace.cs:37)
UnityEngine.DebugLogHandler:LogFormat (UnityEngine.LogType,UnityEngine.Object,string,object[])
UnityEngine.Logger:Log (UnityEngine.LogType,object)
UnityEngine.Debug:Log (object)
StaticCameraManager:RegisterRoomCameras (string,System.Collections.Generic.List`1<CameraNode>) (at Assets/StaticCameraManager.cs:72)
ExperimentRunner:InitCamera () (at Assets/ExperimentRunner.cs:1105)
ExperimentRunner:Start () (at Assets/ExperimentRunner.cs:438)

(Filename: Assets/StaticCameraManager.cs Line: 72)

[SCM] Registered 'LivingRoom': 4 node(s)
UnityEngine.StackTraceUtility:ExtractStackTrace () (at /home/bokken/build/output/unity/unity/Runtime/Export/Scripting/StackTrace.cs:37)
UnityEngine.DebugLogHandler:LogFormat (UnityEngine.LogType,UnityEngine.Object,string,object[])
UnityEngine.Logger:Log (UnityEngine.LogType,object)
UnityEngine.Debug:Log (object)
StaticCameraManager:RegisterRoomCameras (string,System.Collections.Generic.List`1<CameraNode>) (at Assets/StaticCameraManager.cs:72)
ExperimentRunner:InitCamera () (at Assets/ExperimentRunner.cs:1106)
ExperimentRunner:Start () (at Assets/ExperimentRunner.cs:438)

(Filename: Assets/StaticCameraManager.cs Line: 72)

[SCM] Registered 'DadRoom': 4 node(s)
UnityEngine.StackTraceUtility:ExtractStackTrace () (at /home/bokken/build/output/unity/unity/Runtime/Export/Scripting/StackTrace.cs:37)
UnityEngine.DebugLogHandler:LogFormat (UnityEngine.LogType,UnityEngine.Object,string,object[])
UnityEngine.Logger:Log (UnityEngine.LogType,object)
UnityEngine.Debug:Log (object)
StaticCameraManager:RegisterRoomCameras (string,System.Collections.Generic.List`1<CameraNode>) (at Assets/StaticCameraManager.cs:72)
ExperimentRunner:InitCamera () (at Assets/ExperimentRunner.cs:1107)
ExperimentRunner:Start () (at Assets/ExperimentRunner.cs:438)

(Filename: Assets/StaticCameraManager.cs Line: 72)

[RoomArea] 'Kitchen' — cached 4 node(s).
UnityEngine.StackTraceUtility:ExtractStackTrace () (at /home/bokken/build/output/unity/unity/Runtime/Export/Scripting/StackTrace.cs:37)
UnityEngine.DebugLogHandler:LogFormat (UnityEngine.LogType,UnityEngine.Object,string,object[])
UnityEngine.Logger:Log (UnityEngine.LogType,object)
UnityEngine.Debug:Log (object)
RoomArea:Start () (at Assets/RoomArea.cs:31)

(Filename: Assets/RoomArea.cs Line: 31)

[Licensing::Client] Successfully resolved entitlement details
[SceneSync] Scan started | 09:59:15
UnityEngine.StackTraceUtility:ExtractStackTrace () (at /home/bokken/build/output/unity/unity/Runtime/Export/Scripting/StackTrace.cs:37)
UnityEngine.DebugLogHandler:LogFormat (UnityEngine.LogType,UnityEngine.Object,string,object[])
UnityEngine.Logger:Log (UnityEngine.LogType,object)
UnityEngine.Debug:Log (object)
SceneSyncManager:StartGlobalScan () (at Assets/SceneSyncManager.cs:41)

(Filename: Assets/SceneSyncManager.cs Line: 41)

[SceneSync] Sync succeeded | 09:59:15
UnityEngine.StackTraceUtility:ExtractStackTrace () (at /home/bokken/build/output/unity/unity/Runtime/Export/Scripting/StackTrace.cs:37)
UnityEngine.DebugLogHandler:LogFormat (UnityEngine.LogType,UnityEngine.Object,string,object[])
UnityEngine.Logger:Log (UnityEngine.LogType,object)
UnityEngine.Debug:Log (object)
SceneSyncManager/<PostToBackend>d__12:MoveNext () (at Assets/SceneSyncManager.cs:110)
UnityEngine.SetupCoroutine:InvokeMoveNext (System.Collections.IEnumerator,intptr) (at /home/bokken/build/output/unity/unity/Runtime/Export/Scripting/Coroutines.cs:17)

(Filename: Assets/SceneSyncManager.cs Line: 110)

```

## 2026-08-19T10:00:39+08:00

- PWD: `/home/mochi/pros/env3_mochi`
- Command: `sed -n 410\,530p Assets/ExperimentRunner.cs`
- Purpose: Inspect ExperimentRunner startup ordering and backend database switch readiness behavior
- Exit code: 0

```text

        if (todayDiffs.Count == 0) return baseSchedule;

        var result = new List<BehaviorEvent>(baseSchedule.Length);
        foreach (var ev in baseSchedule)
        {
            BehaviorEvent current = ev;
            bool removed = false;
            foreach (var diff in todayDiffs)
            {
                if (current.action != diff.targetAction) continue;
                if (diff.type == DayDiffType.Remove) { removed = true; break; }
                else
                {
                    current.action    = diff.replaceWith;
                    current.animation = string.IsNullOrEmpty(diff.replaceAnim)
                                       ? diff.replaceWith : diff.replaceAnim;
                }
            }
            if (!removed) result.Add(current);
        }
        return result.ToArray();
    }

    void Start()
    {
        WarpUserToSpot(userMom);
        WarpUserToSpot(userDad);
        InitCamera();
        if (userMom != null) userMom.gameObject.SetActive(true);
        if (userDad != null) userDad.gameObject.SetActive(true);

        if (mode == RunMode.Demo)
        {
            if (demoEgg         != null) demoEgg.SetActive(false);
            if (demoMiniPCLight != null) demoMiniPCLight.SetActive(false);
            if (demoWater       != null) demoWater.SetActive(false);
            if (demoBowl        != null) demoBowl.SetActive(false);
            StartCoroutine(KeepDemoWaterHidden());
            StartCoroutine(RunDemoScan());
        }
        else
        {
            StartCoroutine(PollUntilReady());
        }
    }

    void Update()
    {
        if (mode == RunMode.Demo) return;
        if (flaskReady && !runOnStart && !isRunning &&
            Input.GetKeyDown(KeyCode.Space))
            StartExperiment();
        if (Input.GetKeyDown(KeyCode.Escape) && isRunning)
        {
            StopAllCoroutines();
            CurrentExperimentMode = "";
            CurrentSystemMode     = "";
            isRunning = false;
        }
    }

    IEnumerator PollUntilReady()
    {
        while (true)
        {
            using var req = UnityWebRequest.Get($"{BACKEND_URL}/ready");
            req.timeout = 5;
            yield return req.SendWebRequest();
            if (req.result == UnityWebRequest.Result.Success)
            {
                var data = req.downloadHandler.text;
                if (data.Contains("\"ready\": true") || data.Contains("\"ready\":true"))
                {
                    flaskReady = true;
                    if (runOnStart) { yield return new WaitForSeconds(2f); StartExperiment(); }
                    else Debug.Log("[ExperimentRunner] Press Space to start.");
                    yield break;
                }
            }
            yield return new WaitForSeconds(3f);
        }
    }

    public void StartExperiment()
    {
        if (mode == RunMode.Demo || isRunning) return;
        isRunning = true;
        if (scheduleMode == ScheduleMode.MochiDualUser)
        {
            StartCoroutine(RunSingleExperiment(
                ExperimentType.Baseline,
                "_mochi_multi_semantic",
                "robot_exp_mochi_multi",
                "semantic"));
            return;
        }
        if (calendarOverride != null)
        {
            _calendarConfig = JsonUtility.FromJson<CalendarExperimentConfig>(calendarOverride.text);
            if (_calendarConfig == null || _calendarConfig.events == null || _calendarConfig.events.Length == 0)
                throw new InvalidOperationException("External calendar is empty or invalid.");
            StartCoroutine(RunSingleExperiment(
                ExperimentType.Baseline,
                _calendarConfig.collectionSuffix,
                _calendarConfig.database,
                _calendarConfig.systemMode));
            return;
        }
        if (autoRunAll)
            StartCoroutine(RunAllScheduled());
        else
            StartCoroutine(RunSingleExperiment(
                experimentType,
                SuffixFor(experimentType),
                DbNameFor(experimentType),
                SystemModeFor(experimentType)));
    }

    IEnumerator RunAllScheduled()
    {
```

## 2026-08-19T10:01:37+08:00

- PWD: `/home/mochi/pros/pythonBackend3_mochi`
- Command: `rg -n -A60 -B10 def\ ready\|route\\\(\"/ready\|route\\\(\"/scene app.py`
- Purpose: Inspect backend readiness criteria and scene ingestion collections
- Exit code: 0

```text
273-        proposal_manager.db  = db
274-        proposal_manager.col = db.service_proposals
275-
276-        reactive_service.db  = db
277-        proactive_service.db = db
278-        multi_person_aggregator.switch_db(db)
279-
280-    print(f"[App] Switched DB → {db_name}")
281-
282-
283:@app.route("/ready", methods=["GET"])
284:def ready():
285-    status = scene_engine.status()
286-    return jsonify({
287-        "ready":          status["ready"],
288-        "zone_count":     status["zone_count"],
289-        "affinity_count": status["affinity_count"],
290-        "zones":          status["zones"],
291-    }), 200
292-
293-
294-@app.route("/start_experiment", methods=["POST"])
295-def start_experiment():
296-    data    = request.get_json() or {}
297-    db_name = data.get("db_name", CONFIG.DB_NAME)
298-    _switch_db(db_name)
299-    _experiment_state["mode"]              = data.get("experiment_mode",   "baseline")
300-    _experiment_state["ablation_mode"]     = data.get("ablation_mode",     "full")
301-    _experiment_state["collection_suffix"] = data.get("collection_suffix", "")
302-    _experiment_state["active"]            = True
303-
304-    with _dynamic_sync_lock:
305-        _dynamic_sync_seen_labels.clear()
306-
307-    print(f"[Experiment] START mode={_experiment_state['mode']} "
308-          f"db={db_name} suffix='{_experiment_state['collection_suffix']}'")
309-    return jsonify({"status": "ok", **_experiment_state}), 200
310-
311-
312-
313-
314-@app.route("/set_demo_mode", methods=["POST"])
315-def set_demo_mode():
316-    global _is_demo
317-    data     = request.get_json() or {}
318-    _is_demo = bool(data.get("is_demo", False))
319-    print(f"[App] Demo mode → {_is_demo}")
320-    return jsonify({"status": "ok", "is_demo": _is_demo}), 200
321-
322-@app.route("/experiment_done", methods=["POST"])
323-def experiment_done():
324-    max_wait, poll, waited = 300.0, 1.0, 0.0
325-    while waited < max_wait:
326-        if _predict_queue.empty() and not _processing_event.is_set():
327-            break
328-        time.sleep(poll)
329-        waited += poll
330-    _experiment_state["active"] = False
331-    print(f"[Experiment] DONE waited={waited:.1f}s")
332-    return jsonify({"status": "done", "waited_seconds": round(waited, 1)}), 200
333-
334-
335-@app.route("/nav_target",  methods=["GET"])
336-def get_nav_target():
337-    return jsonify({"nav_target": _robot_state["nav_target"],
338-                    "nav_label":  _robot_state["nav_label"]})
339-
340-
341-@app.route("/highlight",   methods=["GET"])
342-def get_highlight():
343-    return jsonify({"label": _robot_state["highlight"]})
344-
--
800-                                    "timestamp": datetime.datetime.utcnow()}},
801-             "$setOnInsert": {"user": _user_id, "date": virtual_date}},
802-            upsert=True)
803-    except Exception as e:
804-        print(f"[Sequence] {e}")
805-
806-    print(f"[Predict] done | {_user_id} | spatial={spatial_action} | "
807-          f"{vlm_ms}ms | mode={_exp_mode}")
808-
809-
810:@app.route("/scene_multi_state", methods=["GET"])
811-def scene_multi_state():
812-    day = request.args.get("virtual_day")
813-    hour = request.args.get("virtual_hour")
814-    scene = multi_person_aggregator.latest(day, hour)
815-    if not scene:
816-        return jsonify({"status": "no_paired_scene"}), 404
817-    return jsonify(scene), 200
818-
819-
820:@app.route("/scene", methods=["POST"])
821-def handle_scene():
822-    try:
823-        data    = request.get_json()
824-        objects = data.get("objects", [])
825-        if not objects:
826-            return jsonify({"status": "empty"}), 200
827-        now  = datetime.datetime.utcnow()
828-        docs = []
829-        for obj in objects:
830-            label = obj.get("label", "").lower().strip()
831-            if not label:
832-                continue
833-            if any(kw in label for kw in BASE_FURNITURE_KEYWORDS):
834-                db.scene_snapshots.update_one(
835-                    {"label": label},
836-                    {"$set": {"label": label,
837-                              "pos":   [obj.get("x", 0), obj.get("z", 0)],
838-                              "x": obj.get("x", 0), "y": obj.get("y", 0),
839-                              "z": obj.get("z", 0), "room": obj.get("room", ""),
840-                              "source": obj.get("source", "sensor"),
841-                              "last_updated": now, "is_static": True}},
842-                    upsert=True)
843-            docs.append({"label": label,
844-                         "x": obj.get("x", 0), "y": obj.get("y", 0),
845-                         "z": obj.get("z", 0), "room": obj.get("room", ""),
846-                         "source": obj.get("source", "sensor"),
847-                         "held_by": obj.get("held_by", ""),
848-                         "processed": False, "received_at": now})
849-        if docs:
850-            db.raw_objects.insert_many(docs)
851-        scene_engine.build()
852-        print(f"[Scene] received {len(docs)} objects")
853-        return jsonify({"status": "Success", "received": len(docs)}), 200
854-    except Exception as e:
855-        print(f"[Scene Error] {e}")
856-        return jsonify({"error": str(e)}), 500
857-
858-
859-@app.route("/dynamic_sync", methods=["POST"])
860-def dynamic_sync():
861-    try:
862-        data    = request.get_json()
863-        objects = data.get("objects", [])
864-        if not objects:
865-            return jsonify({"status": "empty"}), 200
866-        now, count = datetime.datetime.utcnow(), 0
867-
868-        incoming_unity_labels = set()
869-
870-        for obj in objects:
871-            label  = obj.get("label", "").lower().strip()
872-            source = obj.get("source", "sensor")
873-            if not label:
874-                continue
875-            obj_vt = _parse_virtual_time(obj)
876-            if source == "unity_user":
877-                position = obj.get("position", [0, 0])
878-                db.user_positions.update_one(
879-                    {"user_id": label},
880-                    {"$set": {"user_id": label,
```

## 2026-08-19T09:41:24+08:00

- PWD: `/home/mochi`
- Command: `/home/mochi/pros/start_env3_mochi.sh`
- Purpose: Launch independent Mochi Unity project for Library regeneration and compilation
- Exit code: 255

```text
```

## 2026-08-19T09:36:12+08:00

- PWD: `/home/mochi`
- Command: `/home/mochi/pros/start_backend3_mochi.sh`
- Purpose: Start independent Mochi backend on port 5001 using robot_exp_mochi default namespace
- Exit code: 143

```text
Warning: You are sending unauthenticated requests to the HF Hub. Please set a HF_TOKEN to enable higher rate limits and faster downloads.
[Config] DB_NAME from env: robot_exp_mochi
[Config] DB=robot_exp_mochi | device=cuda | LLM=llama3.1:8b | VLM=gemma3:4b
[App] device=cuda | LLM=llama3.1:8b | VLM=gemma3:4b
Loading weights:   0%|          | 0/103 [00:00<?, ?it/s]Loading weights: 100%|██████████| 103/103 [00:00<00:00, 11628.89it/s]
[App] DB=robot_exp_mochi | SBERT loaded
[MongoDB] indexes ready
[SceneEngine] Built affordance vecs for 17 behaviors
[Affinity] No affinity_matrix found, building from scratch
[Affinity] No furniture in scene_snapshots
[Zones] Discovering functional zones from scene_snapshots...
[Zones] No furniture found in scene_snapshots
[SceneEngine] Retry loop started (5.0s interval)
Loading weights:   0%|          | 0/103 [00:00<?, ?it/s]Loading weights: 100%|██████████| 103/103 [00:00<00:00, 18950.45it/s]
[Classifier] Background classification thread started
[Predict Queue] worker started

[App] Robot Brain Server on 0.0.0.0:5001
  Perception : gemma3:4b + llama3.1:8b
  Memory     : ObservationStore + HabitLearner
  Service    : ProactiveService + ReactiveService
 * Serving Flask app 'app'
 * Debug mode: off
[ReactiveService] SBERT cache ready: 0 items
[SceneEngine] Retry exhausted — Zone Graph still empty
[Affinity] Cold-start prior: 19 furniture entries (Charades: 19 SBERT: 0)
[Affinity] Built 67 entries (19 furniture)
[Zones] Discovering functional zones from scene_snapshots...
  [Anchor|__3] dad's bed            -> Sitting         delta=0.03 mass=3.34
  [Anchor|_23] cabinet2             -> Opening         delta=0.13 mass=2.82
  [Anchor|_23] monitor              -> Typing          delta=0.07 mass=3.25
  [Anchor|123] refrigerator         -> Opening         delta=0.40 mass=3.90
  [Anchor|_2_] sink                 -> Cleaning        delta=0.11 mass=3.16
  [Anchor|12_] stove                -> Cooking         delta=0.37 mass=3.55
  [Anchor|__3] sofa                 -> Sitting         delta=0.04 mass=3.36
  [Anchor|__3] sofa side            -> Sitting         delta=0.01 mass=3.32
  [Anchor|__3] sofa side 2          -> Sitting         delta=0.00 mass=3.30
  [Anchor|123] tv                   -> Watching        delta=0.31 mass=3.76
  [Anchor|_23] cabinet              -> Opening         delta=0.13 mass=2.82
  [Anchor|_23] toilet               -> Cleaning        delta=0.01 mass=2.21
[SceneEngine] READY — 12 zones built
[Scene] received 19 objects
[App] Switched DB → robot_exp_mochi_multi
[Experiment] START mode=baseline db=robot_exp_mochi_multi suffix='_mochi_multi_semantic'
[Predict] vday=1 vhour=7.0 user=User_Mom mode=baseline
[Predict] vday=1 vhour=7.0 user=User_Dad mode=baseline
[LLM PROMPT] === Scene Graph ===
Room: Kitchen
Time: 7:00 (Morning)
Posture cues: body is significantly tilted or near-horizontal, head is facing forward, hand is near chest level, right arm is raised toward interaction level, left arm is hanging down naturally
No recent object pickups
Facing: unknown
TV: off
=== End Scene ===

Summary: A person is in the Kitchen. Time: 7:00 (Morning). Posture: body is signifi...
[ObjectEvent] User_Mom picked up broom
[LLM RAW] {
  "action": "Cooking",
  "confidence": 1.0,
  "reason": "Posture suggests preparation or interaction with kitchen area"
}
[LLM] Cooking (1.00) | Posture suggests preparation or interaction with kitchen are
[Semantic] User_Mom | held=none | coord=
[Done] User_Mom | spatial=Cooking | reason=pmi_llm:Posture suggests preparation or interaction with kitchen are | zone=refrigerator_Zone | system=semantic | ablation=full | vlm_ok=True
[VLM] spatial=Cooking | 2426ms day=1 slot=Morning mode=baseline
[PredictWorker] could not convert string to float: 'unknown'
Traceback (most recent call last):
  File "/home/mochi/pros/pythonBackend3_mochi/app.py", line 633, in _predict_worker
    _process_predict(episode_id, data)
  File "/home/mochi/pros/pythonBackend3_mochi/app.py", line 723, in _process_predict
    multi_person_aggregator.ingest({
  File "/home/mochi/pros/pythonBackend3_mochi/modules/multi_person/scene_aggregator.py", line 27, in ingest
    person = self._normalize_person(observation)
             ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
  File "/home/mochi/pros/pythonBackend3_mochi/modules/multi_person/scene_aggregator.py", line 106, in _normalize_person
    "confidence": float(obs.get("confidence", 0.0) or 0.0),
                  ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
ValueError: could not convert string to float: 'unknown'

[Predict] vday=1 vhour=8.0 user=User_Mom mode=baseline
[ObjectEvent] User_Mom put down
[LLM PROMPT] === Scene Graph ===
Room: DadRoom
Time: 7:00 (Morning)
Posture cues: body is upright, person is sitting, head is facing forward, hand is extended away from face, right arm is raised toward interaction level, left arm is raised toward interaction level
No recent object pickups
Facing: unknown
TV: off
=== End Scene ===

Summary: A person is in the DadRoom. Time: 7:00 (Morning). Posture: body is upri...
[LLM RAW] {
  "action": "Sitting",
  "confidence": 1.0,
  "reason": "Posture cues indicate sitting"
}
[LLM] Sitting (1.00) | Posture cues indicate sitting
[Semantic] User_Dad | held=none | coord=
[Done] User_Dad | spatial=Sitting | reason=pmi_llm:Posture cues indicate sitting | zone=monitor_Zone | system=semantic | ablation=full | vlm_ok=True
[VLM] spatial=Sitting | 359ms day=1 slot=Morning mode=baseline
[PredictWorker] could not convert string to float: 'unknown'
Traceback (most recent call last):
  File "/home/mochi/pros/pythonBackend3_mochi/app.py", line 633, in _predict_worker
    _process_predict(episode_id, data)
  File "/home/mochi/pros/pythonBackend3_mochi/app.py", line 723, in _process_predict
    multi_person_aggregator.ingest({
  File "/home/mochi/pros/pythonBackend3_mochi/modules/multi_person/scene_aggregator.py", line 27, in ingest
    person = self._normalize_person(observation)
             ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
  File "/home/mochi/pros/pythonBackend3_mochi/modules/multi_person/scene_aggregator.py", line 106, in _normalize_person
    "confidence": float(obs.get("confidence", 0.0) or 0.0),
                  ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
ValueError: could not convert string to float: 'unknown'

[ObjectEvent] User_Dad picked up cola
[Predict] vday=1 vhour=8.5 user=User_Dad mode=baseline
[HeldObj] User_Mom: just picked up broom
[LLM PROMPT] === Scene Graph ===
Room: Kitchen
Time: 8:00 (Morning)
Posture cues: body is significantly tilted or near-horizontal, head is looking down, hand is extended away from face, right arm is at mid level, left arm is raised toward interaction level
Object event: just picked up broom
Facing: unknown
TV: off
=== End Scene ===

Summary: A person is in the Kitchen. Time: 8:00 (Morning). Posture: body is si...
[LLM RAW] {
  "action": "Cleaning",
  "confidence": 1.0,
  "reason": "Picked up broom"
}
[LLM] Cleaning (1.00) | Picked up broom
[Semantic] User_Mom | held=just picked up broom | coord=
[Done] User_Mom | spatial=Cleaning | reason=pmi_llm:Picked up broom | zone=refrigerator_Zone | system=semantic | ablation=full | vlm_ok=True
[VLM] spatial=Cleaning | 365ms day=1 slot=Morning mode=baseline
[PredictWorker] could not convert string to float: 'unknown'
Traceback (most recent call last):
  File "/home/mochi/pros/pythonBackend3_mochi/app.py", line 633, in _predict_worker
    _process_predict(episode_id, data)
  File "/home/mochi/pros/pythonBackend3_mochi/app.py", line 723, in _process_predict
    multi_person_aggregator.ingest({
  File "/home/mochi/pros/pythonBackend3_mochi/modules/multi_person/scene_aggregator.py", line 27, in ingest
    person = self._normalize_person(observation)
             ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
  File "/home/mochi/pros/pythonBackend3_mochi/modules/multi_person/scene_aggregator.py", line 106, in _normalize_person
    "confidence": float(obs.get("confidence", 0.0) or 0.0),
                  ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
ValueError: could not convert string to float: 'unknown'

[ObjectEvent] User_Dad put down
[ObjectEvent] User_Dad picked up phone 
[ObjectEvent] User_Mom picked up book
[HeldObj] User_Dad: holding cola for 6 seconds
[LLM PROMPT] === Scene Graph ===
Room: DadRoom
Time: 8:00 (Morning)
Posture cues: body is upright, person is standing, head is facing forward, hand is very close to face or mouth, right arm is hanging down naturally, left arm is raised toward interaction level
Object event: holding cola for 6 seconds
Facing: unknown
TV: off
=== End Scene ===

Summary: A person is in the DadRoom. Time: 8:00 (Morning). Posture: ...
[LLM RAW] {
  "action": "Drinking",
  "confidence": 1.0,
  "reason": "Holding cola for 6 seconds"
}
[LLM] Drinking (1.00) | Holding cola for 6 seconds
[Semantic] User_Dad | held=holding cola for 6 seconds | coord=
[Done] User_Dad | spatial=Drinking | reason=pmi_llm:Holding cola for 6 seconds | zone=monitor_Zone | system=semantic | ablation=full | vlm_ok=True
[VLM] spatial=Drinking | 370ms day=1 slot=Morning mode=baseline
[PredictWorker] could not convert string to float: 'unknown'
Traceback (most recent call last):
  File "/home/mochi/pros/pythonBackend3_mochi/app.py", line 633, in _predict_worker
    _process_predict(episode_id, data)
  File "/home/mochi/pros/pythonBackend3_mochi/app.py", line 723, in _process_predict
    multi_person_aggregator.ingest({
  File "/home/mochi/pros/pythonBackend3_mochi/modules/multi_person/scene_aggregator.py", line 27, in ingest
    person = self._normalize_person(observation)
             ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
  File "/home/mochi/pros/pythonBackend3_mochi/modules/multi_person/scene_aggregator.py", line 106, in _normalize_person
    "confidence": float(obs.get("confidence", 0.0) or 0.0),
                  ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
ValueError: could not convert string to float: 'unknown'

[Predict] vday=1 vhour=10.0 user=User_Mom mode=baseline
[Predict] vday=1 vhour=10.0 user=User_Dad mode=baseline
[ObjectEvent] User_Mom put down
[ObjectEvent] User_Dad put down
[HeldObj] User_Mom: just picked up book
[LLM PROMPT] === Scene Graph ===
Room: LivingRoom
Time: 10:00 (Noon)
Posture cues: body is significantly tilted or near-horizontal, head is looking down, hand is near chest level, right arm is at mid level, left arm is at mid level
Object event: just picked up book
Facing: unknown
TV: off
=== End Scene ===

Summary: A person is in the LivingRoom. Time: 10:00 (Noon). Posture: body is significantly tilted or nea...
[ObjectEvent] User_Mom picked up bowl
[LLM RAW] {
  "action": "Reading",
  "confidence": 1.0,
  "reason": "Posture and object event suggest reading activity"
}
[LLM] Reading (1.00) | Posture and object event suggest reading activity
[Semantic] User_Mom | held=just picked up book | coord=
[Done] User_Mom | spatial=Reading | reason=pmi_llm:Posture and object event suggest reading activity | zone=sofa_Zone | system=semantic | ablation=full | vlm_ok=True
[VLM] spatial=Reading | 386ms day=1 slot=Morning mode=baseline
[PredictWorker] could not convert string to float: 'unknown'
Traceback (most recent call last):
  File "/home/mochi/pros/pythonBackend3_mochi/app.py", line 633, in _predict_worker
    _process_predict(episode_id, data)
  File "/home/mochi/pros/pythonBackend3_mochi/app.py", line 723, in _process_predict
    multi_person_aggregator.ingest({
  File "/home/mochi/pros/pythonBackend3_mochi/modules/multi_person/scene_aggregator.py", line 27, in ingest
    person = self._normalize_person(observation)
             ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
  File "/home/mochi/pros/pythonBackend3_mochi/modules/multi_person/scene_aggregator.py", line 106, in _normalize_person
    "confidence": float(obs.get("confidence", 0.0) or 0.0),
                  ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^
ValueError: could not convert string to float: 'unknown'

[ObjectEvent] User_Dad picked up bowl 
[Predict] vday=1 vhour=12.0 user=User_Dad mode=baseline
[Predict] vday=1 vhour=12.0 user=User_Mom mode=baseline
[HeldObj] User_Dad: holding phone  for 5 seconds
[LLM PROMPT] === Scene Graph ===
Room: LivingRoom
Time: 10:00 (Noon)
Posture cues: body is upright, person is standing, head is looking down, hand is very close to face or mouth, right arm is at mid level, left arm is hanging down naturally
Object event: holding phone  for 5 seconds
Facing: unknown
TV: off
=== End Scene ===


[output truncated; dedicated artifact retains full output where applicable]
```

## 2026-08-19T20:21:41+08:00

- PWD: `/home/mochi`
- Command: `bash -lc echo\ \"Unity:\"\;\ rsync\ -rcnin\ --delete\ --exclude=/Library\ --exclude=/Temp\ --exclude=/Logs\ --exclude=/obj\ --exclude=/.git\ /home/mochi/pros/env3/\ /home/mochi/pros/env3_mochi/\ \|\ sed\ -n\ \"1\,200p\"\;\ echo\ \"Backend:\"\;\ rsync\ -rcnin\ --delete\ --exclude=/.git\ --exclude=__pycache__\ --exclude=.pytest_cache\ --exclude=\"\*.pyc\"\ /home/mochi/pros/pythonBackend3/\ /home/mochi/pros/pythonBackend3_mochi/\ \|\ sed\ -n\ \"1\,200p\"`
- Purpose: Identify only Mochi changes relative to original Wenny trees, excluding regenerated caches
- Exit code: 0

```text
Failed to create stream fd: Operation not permitted
Failed to create stream fd: Operation not permitted
Failed to create stream fd: Operation not permitted
Unity:
*deleting   mono_crash.mem.935031.1.blob
*deleting   MOCHI_SCHEDULE.md
*deleting   MOCHI_BASELINE.md
*deleting   Assets/Editor/MochiExperimentLauncher.cs.meta
*deleting   Assets/Editor/MochiExperimentLauncher.cs
>fcsT...... Assets/DynamicSyncManager.cs
>fcsT...... Assets/ExperimentRunner.cs
>fcsT...... Assets/SceneSyncManager.cs
>fcsT...... Assets/UserEntity.cs
>fcsT...... Assets/VirtualCameraBrain.cs
>fcsT...... Assets/Scenes/SampleScene.unity
>fcsT...... Assets/ui and nav/DialogueInput.cs
>fcsT...... Assets/ui and nav/HighlightManager.cs
>fcsT...... Assets/ui and nav/PickupController.cs
>fcsT...... Assets/ui and nav/RobotBubble.cs
>fcsT...... UserSettings/Layouts/default-2022.dwlt
Backend:
*deleting   tests/test_scene_aggregator.py
*deleting   tests/__init__.py
cannot delete non-empty directory: tests
*deleting   MOCHI_BASELINE.md
>fcsT...... app.py
>fcsT...... config.py
*deleting   analysis/mochi_multi_metrics.py
*deleting   analysis/mochi_backfill_scenes.py
*deleting   modules/multi_person/scene_aggregator.py
*deleting   modules/multi_person/__init__.py
cannot delete non-empty directory: modules/multi_person
```

## 2026-08-19T20:22:41+08:00

- PWD: `/home/mochi`
- Command: `bash -lc out=/home/mochi/pros/MOCHI_MULTI_PERSON_001/03_source_diff/UNITY_MOCHI.patch\;\ :\ \>\ \"\$out\"\;\ for\ f\ in\ Assets/DynamicSyncManager.cs\ Assets/ExperimentRunner.cs\ Assets/SceneSyncManager.cs\ Assets/UserEntity.cs\ Assets/VirtualCameraBrain.cs\ \"Assets/Scenes/SampleScene.unity\"\ \"Assets/ui\ and\ nav/DialogueInput.cs\"\ \"Assets/ui\ and\ nav/HighlightManager.cs\"\ \"Assets/ui\ and\ nav/PickupController.cs\"\ \"Assets/ui\ and\ nav/RobotBubble.cs\"\;\ do\ diff\ -u\ --label\ \"wenny/\$f\"\ --label\ \"mochi/\$f\"\ \"/home/mochi/pros/env3/\$f\"\ \"/home/mochi/pros/env3_mochi/\$f\"\ \>\>\ \"\$out\"\ \|\|\ test\ \$\?\ -eq\ 1\;\ done\;\ out=/home/mochi/pros/MOCHI_MULTI_PERSON_001/03_source_diff/BACKEND_MOCHI.patch\;\ :\ \>\ \"\$out\"\;\ for\ f\ in\ app.py\ config.py\;\ do\ diff\ -u\ --label\ \"wenny/\$f\"\ --label\ \"mochi/\$f\"\ \"/home/mochi/pros/pythonBackend3/\$f\"\ \"/home/mochi/pros/pythonBackend3_mochi/\$f\"\ \>\>\ \"\$out\"\ \|\|\ test\ \$\?\ -eq\ 1\;\ done\;\ wc\ -l\ /home/mochi/pros/MOCHI_MULTI_PERSON_001/03_source_diff/\*_MOCHI.patch`
- Purpose: Generate exact unified source diffs between protected Wenny files and Mochi copies
- Exit code: 0

```text
Failed to create stream fd: Operation not permitted
Failed to create stream fd: Operation not permitted
Failed to create stream fd: Operation not permitted
  133 /home/mochi/pros/MOCHI_MULTI_PERSON_001/03_source_diff/BACKEND_MOCHI.patch
  364 /home/mochi/pros/MOCHI_MULTI_PERSON_001/03_source_diff/UNITY_MOCHI.patch
  497 total
```

## 2026-08-19T20:22:49+08:00

- PWD: `/home/mochi`
- Command: `bash -lc out=/home/mochi/pros/MOCHI_MULTI_PERSON_001/03_source_diff/ADDED_MOCHI_FILES.patch\;\ :\ \>\ \"\$out\"\;\ for\ f\ in\ /home/mochi/pros/env3_mochi/Assets/Editor/MochiExperimentLauncher.cs\ /home/mochi/pros/pythonBackend3_mochi/modules/multi_person/__init__.py\ /home/mochi/pros/pythonBackend3_mochi/modules/multi_person/scene_aggregator.py\ /home/mochi/pros/pythonBackend3_mochi/analysis/mochi_multi_metrics.py\ /home/mochi/pros/pythonBackend3_mochi/analysis/mochi_backfill_scenes.py\ /home/mochi/pros/pythonBackend3_mochi/tests/test_scene_aggregator.py\ /home/mochi/pros/start_backend3_mochi.sh\ /home/mochi/pros/start_env3_mochi.sh\;\ do\ diff\ -u\ --label\ /dev/null\ --label\ \"\$f\"\ /dev/null\ \"\$f\"\ \>\>\ \"\$out\"\ \|\|\ test\ \$\?\ -eq\ 1\;\ done\;\ wc\ -l\ \"\$out\"`
- Purpose: Append exact diffs for Mochi-only new source files and startup scripts
- Exit code: 0

```text
Failed to create stream fd: Operation not permitted
Failed to create stream fd: Operation not permitted
Failed to create stream fd: Operation not permitted
433 /home/mochi/pros/MOCHI_MULTI_PERSON_001/03_source_diff/ADDED_MOCHI_FILES.patch
```

## 2026-08-19T20:29:41+08:00

- PWD: `/home/mochi/pros/pythonBackend3_mochi`
- Command: `bash -lc $'python -m py_compile app.py config.py modules/multi_person/scene_aggregator.py analysis/mochi_multi_metrics.py analysis/mochi_backfill_scenes.py; python -m unittest -v tests.test_scene_aggregator; source /home/mochi/miniconda3/etc/profile.d/conda.sh; conda activate backend3; python - <<"PY"\nimport json\nfrom pathlib import Path\nm=json.loads(Path("/home/mochi/pros/MOCHI_MULTI_PERSON_001/METRICS.json").read_text())\nassert m["combined_individual_har"]["correct"] == m["mom_har"]["correct"] + m["dad_har"]["correct"]\nassert m["combined_individual_har"]["total"] == 112\nassert m["scene_pairing_coverage"]["paired_scenes"] == 35\nassert m["whole_scene_exact_match"]["total"] == 35\nprint("metric invariants OK")\nPY\ncurl -sS http://127.0.0.1:5001/scene_multi_state | python -m json.tool | sed -n "1,160p"'`
- Purpose: Final syntax, unit, endpoint, and metric consistency verification
- Exit code: 0

```text
test_different_room (tests.test_scene_aggregator.AggregatorTests.test_different_room) ... /home/mochi/pros/pythonBackend3_mochi/modules/multi_person/scene_aggregator.py:34: DeprecationWarning: datetime.datetime.utcnow() is deprecated and scheduled for removal in a future version. Use timezone-aware objects to represent datetimes in UTC: datetime.datetime.now(datetime.UTC).
  "timestamp": observation.get("timestamp") or datetime.datetime.utcnow(),
/home/mochi/pros/pythonBackend3_mochi/modules/multi_person/scene_aggregator.py:96: DeprecationWarning: datetime.datetime.utcnow() is deprecated and scheduled for removal in a future version. Use timezone-aware objects to represent datetimes in UTC: datetime.datetime.now(datetime.UTC).
  "created_at": datetime.datetime.utcnow(),
ok
test_does_not_pair_outside_window (tests.test_scene_aggregator.AggregatorTests.test_does_not_pair_outside_window) ... ok
test_pairs_within_window_and_preserves_identity (tests.test_scene_aggregator.AggregatorTests.test_pairs_within_window_and_preserves_identity) ... ok
test_same_action_same_room (tests.test_scene_aggregator.AggregatorTests.test_same_action_same_room) ... ok

----------------------------------------------------------------------
Ran 4 tests in 0.000s

OK
metric invariants OK
{
    "backfilled_after_confidence_hotfix": true,
    "created_at": "Wed, 19 Aug 2026 12:20:57 GMT",
    "interaction_candidate": false,
    "joint_state": "different_room",
    "people": [
        {
            "action": "Sitting",
            "confidence": 0.0,
            "forward": {
                "x": 0.0,
                "y": 0.0,
                "z": 0.0
            },
            "ground_truth_action": "Typing",
            "held_object": "none",
            "position": {
                "x": -0.88,
                "y": 0.17,
                "z": 0.779
            },
            "room": "DadRoom",
            "user_id": "User_Dad",
            "zone": "monitor_Zone"
        },
        {
            "action": "Cooking",
            "confidence": 0.0,
            "forward": {
                "x": 0.0,
                "y": 0.0,
                "z": 0.0
            },
            "ground_truth_action": "Opening",
            "held_object": "none",
            "position": {
                "x": 5.25,
                "y": 0.0,
                "z": 7.154
            },
            "room": "Kitchen",
            "user_id": "User_Mom",
            "zone": "refrigerator_Zone"
        }
    ],
    "relations": {
        "dad_facing_mom": false,
        "euclidean_distance": 8.8457,
        "facing": {
            "User_Dad": false,
            "User_Mom": false
        },
        "facing_data_available": false,
        "facing_each_other": false,
        "facing_unavailable_reason": "capture-time forward was not persisted before hotfix",
        "mom_facing_dad": false,
        "same_room": false,
        "same_zone": false
    },
    "room": "multiple",
    "scene_id": "mochi-d2-h7.0000-c46d417847",
    "scene_summary": "User_Dad is Sitting in DadRoom; User_Mom is Cooking in Kitchen.",
    "source_episode_ids": [
        "0f5cb299-47b8-41d6-84a1-d20923de2547",
        "96e937ce-ece8-4314-865a-3405522c4a9e"
    ],
    "virtual_day": 2,
    "virtual_hour": 7.0
}
```

## 2026-08-19T20:30:17+08:00

- PWD: `/home/mochi`
- Command: `bash -lc echo\ \"Required\ artifacts:\"\;\ for\ f\ in\ COMMAND_HISTORY.md\ FILES_CHANGED.md\ CODE_MAP.md\ MOCHI_SCHEDULE.md\ OBJECT_ATTRIBUTION_DESIGN.md\ MULTI_PERSON_DATA_FLOW.md\ WENNY_VS_MOCHI_ARCHITECTURE.md\ METRICS.json\ FINAL_REPORT.md\ MANIFEST.md\ MANIFEST.json\;\ do\ test\ -s\ \"/home/mochi/pros/MOCHI_MULTI_PERSON_001/\$f\"\ \&\&\ echo\ \"OK\ \$f\"\ \|\|\ echo\ \"MISSING\ \$f\"\;\ done\;\ echo\ \"Wenny\ commits:\"\;\ git\ -C\ /home/mochi/pros/env3\ rev-parse\ HEAD\;\ git\ -C\ /home/mochi/pros/pythonBackend3\ rev-parse\ HEAD\;\ PATH=/home/mochi/pros/shared/tools/git-lfs/usr/bin:\$PATH\ git\ -C\ /home/mochi/pros/env3\ status\ --short\ \>\ /tmp/wenny_unity_status_final.txt\;\ git\ -C\ /home/mochi/pros/pythonBackend3\ status\ --short\ \>\ /tmp/wenny_backend_status_final.txt\;\ diff\ -q\ /home/mochi/pros/MOCHI_MULTI_PERSON_001/00_environment/wenny_unity_status_before.txt\ /tmp/wenny_unity_status_final.txt\;\ diff\ -q\ /home/mochi/pros/MOCHI_MULTI_PERSON_001/00_environment/wenny_backend_status_before.txt\ /tmp/wenny_backend_status_final.txt\;\ echo\ \"Mochi\ Unity\ status:\"\;\ PATH=/home/mochi/pros/shared/tools/git-lfs/usr/bin:\$PATH\ git\ -C\ /home/mochi/pros/env3_mochi\ status\ --short\ \|\ sed\ -n\ \"1\,160p\"\;\ echo\ \"Mochi\ backend\ status:\"\;\ git\ -C\ /home/mochi/pros/pythonBackend3_mochi\ status\ --short\ \|\ sed\ -n\ \"1\,200p\"\;\ echo\ \"Artifact\ files:\"\;\ find\ /home/mochi/pros/MOCHI_MULTI_PERSON_001\ -maxdepth\ 2\ -type\ f\ -printf\ \"%P\\n\"\ \|\ sort`
- Purpose: Final artifact inventory, Mochi statuses, and immutable Wenny status comparison
- Exit code: 0

```text
Failed to create stream fd: Operation not permitted
Failed to create stream fd: Operation not permitted
Failed to create stream fd: Operation not permitted
Required artifacts:
OK COMMAND_HISTORY.md
OK FILES_CHANGED.md
OK CODE_MAP.md
OK MOCHI_SCHEDULE.md
OK OBJECT_ATTRIBUTION_DESIGN.md
OK MULTI_PERSON_DATA_FLOW.md
OK WENNY_VS_MOCHI_ARCHITECTURE.md
OK METRICS.json
OK FINAL_REPORT.md
OK MANIFEST.md
OK MANIFEST.json
Wenny commits:
26c065d9b3c1430d2a23e6e100b97451e6bbc342
0fb4022a8333c20760f2703e926a30a4ae1e902f
Mochi Unity status:
 M Assets/DynamicSyncManager.cs
 M Assets/ExperimentRunner.cs
 M Assets/SceneSyncManager.cs
 M Assets/Scenes/SampleScene.unity
 M Assets/UserEntity.cs
 M Assets/VirtualCameraBrain.cs
 M "Assets/ui and nav/DialogueInput.cs"
 M "Assets/ui and nav/HighlightManager.cs"
 M "Assets/ui and nav/PickupController.cs"
 M "Assets/ui and nav/RobotBubble.cs"
?? Assets/Editor.meta
?? Assets/Editor/
?? Assets/ExperimentConfigs.meta
?? Assets/ExperimentConfigs/
?? CAMERA_FIX_REPORT.md
?? CAMERA_INSPECTION.txt
?? GAME_VIEW_VALIDATION.png
?? GAME_VIEW_VALIDATION.txt
?? MOCHI_BASELINE.md
?? MOCHI_SCHEDULE.md
Mochi backend status:
 M analysis/results/exp1_confusion_matrix_semantic.png
 M analysis/results/exp1_confusion_matrix_vlm.png
 M analysis/results/exp1_system_comparison.png
 M analysis/results/exp2_accuracy_drop.png
 M analysis/results/exp2_summary.txt
 M analysis/results/exp3_ablation_bar.png
 M analysis/results/exp3_summary.txt
 M analysis/results/exp4_actual_scheduled.png
 M analysis/results/exp4_shared_vs_exclusive.png
 M analysis/results/exp4_stacked_eating_highlight.png
 M analysis/results/exp4_summary.txt
 M app.py
 M config.py
 M debug_images/unknown_Cleaning_User_Mom_f0.jpg
 M debug_images/unknown_Cleaning_User_Mom_f1.jpg
 M debug_images/unknown_Cleaning_User_Mom_f2.jpg
 M debug_images/unknown_Cooking_User_Mom_f0.jpg
 M debug_images/unknown_Cooking_User_Mom_f1.jpg
 M debug_images/unknown_Drinking_User_Dad_f0.jpg
 M debug_images/unknown_Drinking_User_Dad_f1.jpg
 M debug_images/unknown_Drinking_User_Dad_f2.jpg
 M debug_images/unknown_Drinking_User_Mom_f0.jpg
 M debug_images/unknown_Drinking_User_Mom_f1.jpg
 M debug_images/unknown_Drinking_User_Mom_f2.jpg
 M debug_images/unknown_Eating_User_Dad_f0.jpg
 M debug_images/unknown_Eating_User_Dad_f1.jpg
 M debug_images/unknown_Eating_User_Dad_f2.jpg
 M debug_images/unknown_Eating_User_Mom_f0.jpg
 M debug_images/unknown_Eating_User_Mom_f1.jpg
 M debug_images/unknown_Eating_User_Mom_f2.jpg
 M debug_images/unknown_Laying_User_Dad_f0.jpg
 M debug_images/unknown_Laying_User_Dad_f1.jpg
 M debug_images/unknown_Laying_User_Mom_f0.jpg
 M debug_images/unknown_Laying_User_Mom_f1.jpg
 M debug_images/unknown_Opening_User_Mom_f0.jpg
 M debug_images/unknown_Opening_User_Mom_f1.jpg
 M debug_images/unknown_Opening_User_Mom_f2.jpg
 M debug_images/unknown_Reading_User_Mom_f0.jpg
 M debug_images/unknown_Reading_User_Mom_f1.jpg
 M debug_images/unknown_Reading_User_Mom_f2.jpg
 M debug_images/unknown_Typing_User_Dad_f0.jpg
 M debug_images/unknown_Typing_User_Dad_f1.jpg
 M debug_images/unknown_Typing_User_Dad_f2.jpg
 M debug_images/unknown_UsingPhone_User_Dad_f0.jpg
 M debug_images/unknown_UsingPhone_User_Dad_f1.jpg
 M debug_images/unknown_UsingPhone_User_Dad_f2.jpg
 M debug_images/unknown_UsingPhone_User_Mom_f0.jpg
 M debug_images/unknown_UsingPhone_User_Mom_f1.jpg
 M debug_images/unknown_UsingPhone_User_Mom_f2.jpg
 M debug_images/unknown_Watching_User_Dad_f0.jpg
 M debug_images/unknown_Watching_User_Dad_f1.jpg
 M debug_images/unknown_Watching_User_Dad_f2.jpg
 M debug_images/unknown_Watching_User_Mom_f0.jpg
 M debug_images/unknown_Watching_User_Mom_f1.jpg
 M debug_images/unknown_Watching_User_Mom_f2.jpg
?? MOCHI_BASELINE.md
?? analysis/mochi_backfill_scenes.py
?? analysis/mochi_multi_metrics.py
?? environment.hpz2.yml
?? modules/multi_person/
?? requirements.hpz2.lock.txt
?? tests/
Artifact files:
.mochi_active
00_environment/WENNY_PROTECTION_FINAL.md
00_environment/copy_timestamp.txt
00_environment/wenny_backend_commit.txt
00_environment/wenny_backend_status_before.txt
00_environment/wenny_unity_commit.txt
00_environment/wenny_unity_status_before.txt
01_architecture/MULTI_PERSON_DATA_FLOW.md
01_architecture/OBJECT_ATTRIBUTION_DESIGN.md
01_architecture/WENNY_VS_MOCHI_ARCHITECTURE.md
02_schedule/MOCHI_SCHEDULE.csv
02_schedule/MOCHI_SCHEDULE.md
03_source_diff/ADDED_MOCHI_FILES.patch
03_source_diff/BACKEND_MOCHI.patch
03_source_diff/UNITY_EDITOR.log
03_source_diff/UNITY_MOCHI.patch
04_individual_har/RESULT.md
05_scene_aggregation/RESULT.md
06_database/DATABASE_COUNTS.md
07_metrics/INDIVIDUAL_PREDICTIONS.csv
07_metrics/METRICS.json
07_metrics/SCENE_AGGREGATION.jsonl
08_final_report/FINAL_REPORT.md
CODE_MAP.md
COMMAND_HISTORY.md
COMMAND_HISTORY.sh
FILES_CHANGED.md
FINAL_REPORT.md
MANIFEST.json
MANIFEST.md
METRICS.json
MOCHI_SCHEDULE.md
MULTI_PERSON_DATA_FLOW.md
OBJECT_ATTRIBUTION_DESIGN.md
RUN_MOCHI_DUAL_001.request.consumed_20260819T015728Z
RUN_MOCHI_DUAL_001.request.consumed_20260819T015910Z
RUN_MOCHI_DUAL_001.request.consumed_20260819T115222Z
WENNY_VS_MOCHI_ARCHITECTURE.md
```

## 2026-08-19T20:30:39+08:00

- PWD: `/home/mochi/pros/pythonBackend3_mochi`
- Command: `bash -lc python\ -m\ unittest\ -v\ tests.test_scene_aggregator\;\ out=/home/mochi/pros/MOCHI_MULTI_PERSON_001/03_source_diff/ADDED_MOCHI_FILES.patch\;\ :\ \>\ \"\$out\"\;\ for\ f\ in\ /home/mochi/pros/env3_mochi/Assets/Editor/MochiExperimentLauncher.cs\ /home/mochi/pros/pythonBackend3_mochi/modules/multi_person/__init__.py\ /home/mochi/pros/pythonBackend3_mochi/modules/multi_person/scene_aggregator.py\ /home/mochi/pros/pythonBackend3_mochi/analysis/mochi_multi_metrics.py\ /home/mochi/pros/pythonBackend3_mochi/analysis/mochi_backfill_scenes.py\ /home/mochi/pros/pythonBackend3_mochi/tests/test_scene_aggregator.py\ /home/mochi/pros/start_backend3_mochi.sh\ /home/mochi/pros/start_env3_mochi.sh\;\ do\ diff\ -u\ --label\ /dev/null\ --label\ \"\$f\"\ /dev/null\ \"\$f\"\ \>\>\ \"\$out\"\ \|\|\ test\ \$\?\ -eq\ 1\;\ done\;\ wc\ -l\ \"\$out\"`
- Purpose: Run regression test for unknown confidence and refresh exact added-file patch
- Exit code: 0

```text
Failed to create stream fd: Operation not permitted
Failed to create stream fd: Operation not permitted
Failed to create stream fd: Operation not permitted
test_different_room (tests.test_scene_aggregator.AggregatorTests.test_different_room) ... /home/mochi/pros/pythonBackend3_mochi/modules/multi_person/scene_aggregator.py:34: DeprecationWarning: datetime.datetime.utcnow() is deprecated and scheduled for removal in a future version. Use timezone-aware objects to represent datetimes in UTC: datetime.datetime.now(datetime.UTC).
  "timestamp": observation.get("timestamp") or datetime.datetime.utcnow(),
/home/mochi/pros/pythonBackend3_mochi/modules/multi_person/scene_aggregator.py:96: DeprecationWarning: datetime.datetime.utcnow() is deprecated and scheduled for removal in a future version. Use timezone-aware objects to represent datetimes in UTC: datetime.datetime.now(datetime.UTC).
  "created_at": datetime.datetime.utcnow(),
ok
test_does_not_pair_outside_window (tests.test_scene_aggregator.AggregatorTests.test_does_not_pair_outside_window) ... ok
test_pairs_within_window_and_preserves_identity (tests.test_scene_aggregator.AggregatorTests.test_pairs_within_window_and_preserves_identity) ... ok
test_same_action_same_room (tests.test_scene_aggregator.AggregatorTests.test_same_action_same_room) ... ok
test_unknown_confidence_is_preserved_as_zero_not_an_exception (tests.test_scene_aggregator.AggregatorTests.test_unknown_confidence_is_preserved_as_zero_not_an_exception) ... ok

----------------------------------------------------------------------
Ran 5 tests in 0.000s

OK
444 /home/mochi/pros/MOCHI_MULTI_PERSON_001/03_source_diff/ADDED_MOCHI_FILES.patch
```
