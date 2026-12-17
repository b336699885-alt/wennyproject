using System.Collections;
using System.Collections.Generic;
using System;
using System.IO;
using System.Reflection;
using UnityEngine;
using UnityEngine.AI;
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

    [Serializable]
    public class ElderBehaviorLogEntry
    {
        public int day;
        public string time;
        public string room;
        public string actor;
        public string action;
    }

    [Header("Run Mode")]
    public RunMode mode = RunMode.Experiment;

    [Header("Experiment Settings")]
    public bool           autoRunAll     = false;
    public ExperimentType experimentType = ExperimentType.Baseline;
    public ScheduleMode   scheduleMode   = ScheduleMode.MochiDualUser;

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

    const string BACKEND_URL           = "http://localhost:5001";
    const string DB_BASELINE           = "robot_exp_mochi_multi_20260924_01";
    const string DB_CORRUPTION         = "robot_exp_mochi_baseline";
    const float  WAIT_BETWEEN_EPISODES = 2.0f;
    [SerializeField] bool runOnStart = true;
    [Header("Optional External Calendar Experiment")]
    public TextAsset calendarOverride;
    public string experimentOutputDirectory = "";

    [Header("Handover Interaction Experiment")]
    [Range(1, 5)] public int handoverTrialsPerDay = 1;
    public float handoverVirtualHour = 16.5f;
    [Min(2.0f)] public float handoverPoseDuration = 4.0f;
    [Min(0.2f)] public float handoverReachDuration = 0.8f;
    [Min(0.2f)] public float handoverReleaseDuration = 0.6f;
    [Min(0.65f)] public float handoverPersonDistance = 0.90f;
    [Min(0.1f)] public float handoverClearanceRadius = 0.24f;
    public bool handoverFaceEachOther = true;

    [Header("Integrated Daily Scenario")]
    [Range(7f, 23f)] public float integratedHandoverHour = 12.5f;
    public bool integratedMomGives = true;

    [Header("Functional Home V2 Scenario")]
    public Transform functionalOpenFridgeSpot;
    public Transform functionalFridgePickupSpot;
    public Transform functionalPourSpot;
    public Transform functionalGiveSpot;
    public Transform functionalReceiveSpot;
    public Transform functionalSinkSpot;
    public GameObject functionalCupObject;
    public GameObject functionalBottleObject;
    public GameObject functionalWaterStreamObject;
    [Min(0.5f)] public float functionalActionHoldDuration = 1.2f;
    Transform _functionalBottleOriginalParent;
    Vector3 _functionalBottleOriginalPosition;
    Quaternion _functionalBottleOriginalRotation;
    Vector3 _functionalBottleOriginalScale;
    bool _functionalBottlePoseCached;
    Transform _functionalFridgeClosingSpot;

    [Header("Functional Dining Scenario")]
    public Transform functionalDiningPickupSpot;
    public Transform functionalDiningCarrySpot;
    public Transform functionalDiningApproachSpot;
    public Transform functionalDiningSeatSpot;
    public Transform functionalDiningTableSurfaceSpot;
    public Transform functionalDiningSinkSurfaceSpot;
    public GameObject functionalDiningMealObject;
    [Min(0.5f)] public float functionalDiningHoldDuration = 1.2f;
    Transform _diningMealOriginalParent;
    Vector3 _diningMealOriginalLocalPosition;
    Quaternion _diningMealOriginalLocalRotation;
    Vector3 _diningMealOriginalLocalScale;
    Quaternion _diningMealSurfaceRotation = Quaternion.Euler(-90f, 0f, 0f);
    bool _diningMealPoseCached;

    [Header("Functional Daily Life Scenario")]
    public FunctionalDailyLifeScenario functionalDailyLifeScenario;

    [Header("Functional Multi-Room Daily Routine V6")]
    public GameObject functionalRemoteObject;
    [Min(0.5f)] public float multiRoomActionHoldDuration = 1.4f;
    Transform _multiRoomBedsideSpot;
    Transform _multiRoomRemoteSpot;
    Transform _remoteOriginalParent;
    Vector3 _remoteOriginalLocalPosition;
    Quaternion _remoteOriginalLocalRotation;
    Vector3 _remoteOriginalLocalScale;
    bool _remotePoseCached;

    [Header("Elder Care PoC - Structured Behavior Log")]
    public string elderActorName = "Elder";
    [Min(0.1f)] public float elderCareStepHoldDuration = 0.8f;
    string _elderCareRunId = "";
    string _elderCareLogPath = "";
    string _elderCareModeName = "none";
    int _elderCareStep;
    int _elderCareStepCount;
    string _elderCareStepName = "none";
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
    const float FRIDGE_MINIMUM_SAFETY_CLEARANCE = 0.08f;

    public enum RunMode        { Experiment, Demo }
    public enum ScheduleMode
    {
        WennyOriginal,
        MochiDualUser,
        MochiHandover,
        MochiIntegratedDay,
        MochiFunctionalHome,
        MochiFunctionalDining,
        MochiFunctionalDailyLife,
        MochiFunctionalDailyLifeRobustness,
        MochiFunctionalDailyLifeVisualRobustness,
        MochiFunctionalDailyLifeOcclusionRobustness,
        MochiFunctionalDailyLifeErgonomicsRobustness,
        MochiFunctionalFridgeDoorRobustness,
        MochiFunctionalMultiRoomDailyRoutine,
        ElderCareNormalDays1To5,
        ElderCareMissingMedicineDay6,
    }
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
    enum FunctionalPropMotion { None, PickUpBottle, PourBottle, PutBottleDown }

    public static int    CurrentVirtualDay     = 1;
    public static float  CurrentVirtualHour    = 7f;
    public static string CurrentTimeSlot       = "Morning";
    public static bool   UseVirtualDay         = false;
    public static string CurrentExperimentMode = "";
    public static string CurrentSystemMode     = "";
    public static string CurrentFridgeTestRunId = "";
    public static int CurrentFridgeTestVariant;
    public static string CurrentFridgeTestVariantName = "none";
    public static string CurrentMultiRoomRunId = "";
    public static int CurrentMultiRoomStep;
    public static int CurrentMultiRoomStepCount = 17;
    public static string CurrentMultiRoomStepName = "none";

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

    static readonly DayDiff[] MOM_WEEKEND_DIFFS = new DayDiff[]
    {
        new DayDiff { dayIndex = 0, type = DayDiffType.Remove,
                      targetAction = "UsingPhone" },
        new DayDiff { dayIndex = 1, type = DayDiffType.Replace,
                      targetAction = "Drinking", replaceWith = "SeatedDrinking",
                      replaceAnim  = "SeatedDrinking" },
    };

    static readonly DayDiff[] DAD_WEEKEND_DIFFS = new DayDiff[]
    {
        new DayDiff { dayIndex = 0, type = DayDiffType.Remove,
                      targetAction = "UsingPhone" },
        new DayDiff { dayIndex = 1, type = DayDiffType.Replace,
                      targetAction = "Watching", replaceWith = "Drinking",
                      replaceAnim  = "SeatedDrinking" },
    };

    static string DbNameFor(ExperimentType t) =>
        (t == ExperimentType.Baseline || t == ExperimentType.Vlm)
            ? DB_BASELINE : DB_CORRUPTION;

    static string SuffixFor(ExperimentType t) => t switch
    {
        ExperimentType.Vlm              => "_vlm",
        ExperimentType.CorruptionLight  => "_corruption_light_semantic",
        ExperimentType.CorruptionMedium => "_corruption_medium_semantic",
        ExperimentType.CorruptionHeavy  => "_corruption_heavy_semantic",
        _                               => "_semantic",
    };

    static string SystemModeFor(ExperimentType t) =>
        t == ExperimentType.Vlm ? "vlm" : "semantic";

    int    successRuns          = 0;
    int    skippedRuns          = 0;
    float  currentVirtualHour   = 7f;
    bool   isRunning            = false;
    bool   flaskReady           = false;
    bool   _demoWaterShouldShow = false;
    string _demoMessage         = "Observing...";
    string _handoverStatus      = "Waiting for handover trial...";
    bool   _lastHandoverSucceeded = false;
    CalendarExperimentConfig _calendarConfig;
    string _experimentStartUtc = "";

    BehaviorEvent[] MomWeekday() => new BehaviorEvent[]
    {
        new BehaviorEvent { action="Opening",   animation="Opening",        virtualHour=7.0f,  spot=momSpot_OpenKitchen    },
        new BehaviorEvent { action="Cooking",   animation="Cooking",        virtualHour=7.3f,  spot=momSpot_CookKitchen    },
        new BehaviorEvent { action="Eating",    animation="Eating",         virtualHour=7.5f,  spot=momSpot_EatDining      },
        new BehaviorEvent { action="Cleaning",  animation="Cleaning",       virtualHour=8.0f,  spot=momSpot_CleanKitchen   },
        new BehaviorEvent { action="Reading",   animation="Reading",        virtualHour=10.0f, spot=momSpot_ReadSofa       },
        new BehaviorEvent { action="Drinking",  animation="Drinking",       virtualHour=10.5f, spot=momSpot_DrinkKitchen   },
        new BehaviorEvent { action="Eating",    animation="Eating",         virtualHour=12.0f, spot=momSpot_EatSofa        },
        new BehaviorEvent { action="Laying",    animation="Laying",         virtualHour=13.0f, spot=momSpot_LaySofa        },
        new BehaviorEvent { action="Cleaning",  animation="Cleaning",       virtualHour=15.0f, spot=momSpot_CleanLiving    },
        new BehaviorEvent { action="UsingPhone",animation="UsingPhone",     virtualHour=16.0f, spot=momSpot_PhoneSofa      },
        new BehaviorEvent { action="Cooking",   animation="Cooking",        virtualHour=18.0f, spot=momSpot_CookKitchen    },
        new BehaviorEvent { action="Eating",    animation="Eating",         virtualHour=18.5f, spot=momSpot_EatDining      },
        new BehaviorEvent { action="Watching",  animation="Watching",       virtualHour=19.5f, spot=momSpot_WatchSofa      },
        new BehaviorEvent { action="Drinking",  animation="SeatedDrinking", virtualHour=20.0f, spot=momSpot_SeatedDrinkSofa},
        new BehaviorEvent { action="Reading",   animation="Reading",        virtualHour=21.5f, spot=momSpot_ReadBedroom    },
        new BehaviorEvent { action="Laying",    animation="Laying",         virtualHour=23.0f, spot=momSpot_LayBed         },
    };

    BehaviorEvent[] MomWeekend() => new BehaviorEvent[]
    {
        new BehaviorEvent { action="Eating",    animation="Eating",         virtualHour=8.5f,  spot=momSpot_EatDining      },
        new BehaviorEvent { action="Opening",   animation="Opening",        virtualHour=9.0f,  spot=momSpot_OpenKitchen    },
        new BehaviorEvent { action="Cooking",   animation="Cooking",        virtualHour=10.0f, spot=momSpot_CookKitchen    },
        new BehaviorEvent { action="Eating",    animation="Eating",         virtualHour=10.5f, spot=momSpot_EatSofa        },
        new BehaviorEvent { action="Reading",   animation="Reading",        virtualHour=11.5f, spot=momSpot_ReadSofa       },
        new BehaviorEvent { action="UsingPhone",animation="UsingPhone",     virtualHour=12.5f, spot=momSpot_PhoneSofa      },
        new BehaviorEvent { action="Eating",    animation="Eating",         virtualHour=13.0f, spot=momSpot_EatDining      },
        new BehaviorEvent { action="Laying",    animation="Laying",         virtualHour=14.0f, spot=momSpot_LaySofa        },
        new BehaviorEvent { action="Watching",  animation="Watching",       virtualHour=16.0f, spot=momSpot_WatchSofa      },
        new BehaviorEvent { action="Drinking",  animation="SeatedDrinking", virtualHour=17.0f, spot=momSpot_SeatedDrinkSofa},
        new BehaviorEvent { action="Cooking",   animation="Cooking",        virtualHour=18.5f, spot=momSpot_CookKitchen    },
        new BehaviorEvent { action="Eating",    animation="Eating",         virtualHour=19.0f, spot=momSpot_EatDining      },
        new BehaviorEvent { action="Watching",  animation="Watching",       virtualHour=20.0f, spot=momSpot_WatchSofa      },
        new BehaviorEvent { action="Reading",   animation="Reading",        virtualHour=22.0f, spot=momSpot_ReadBedroom    },
        new BehaviorEvent { action="Laying",    animation="Laying",         virtualHour=23.5f, spot=momSpot_LayBed         },
    };

    BehaviorEvent[] DadWeekday() => new BehaviorEvent[]
    {
        new BehaviorEvent { action="Eating",    animation="Eating",         virtualHour=7.0f,  spot=dadSpot_EatDining      },
        new BehaviorEvent { action="Typing",    animation="Typing",         virtualHour=8.0f,  spot=dadSpot_TypingDesk     },
        new BehaviorEvent { action="Drinking",  animation="Drinking",       virtualHour=9.0f,  spot=dadSpot_DrinkDesk      },
        new BehaviorEvent { action="Typing",    animation="Typing",         virtualHour=9.5f,  spot=dadSpot_TypingDesk     },
        new BehaviorEvent { action="UsingPhone",animation="UsingPhone",     virtualHour=10.5f, spot=dadSpot_PhoneDesk      },
        new BehaviorEvent { action="Eating",    animation="Eating",         virtualHour=12.0f, spot=dadSpot_EatSofa        },
        new BehaviorEvent { action="Laying",    animation="Laying",         virtualHour=13.0f, spot=dadSpot_LaySofa        },
        new BehaviorEvent { action="Typing",    animation="Typing",         virtualHour=14.0f, spot=dadSpot_TypingDesk     },
        new BehaviorEvent { action="UsingPhone",animation="UsingPhone",     virtualHour=16.0f, spot=dadSpot_PhoneDesk      },
        new BehaviorEvent { action="Eating",    animation="Eating",         virtualHour=18.5f, spot=dadSpot_EatDining      },
        new BehaviorEvent { action="Watching",  animation="Watching",       virtualHour=19.5f, spot=dadSpot_WatchSofa      },
        new BehaviorEvent { action="UsingPhone",animation="UsingPhone",     virtualHour=21.0f, spot=dadSpot_PhoneSofa      },
        new BehaviorEvent { action="Laying",    animation="Laying",         virtualHour=23.0f, spot=dadSpot_LayBed         },
    };

    BehaviorEvent[] DadWeekend() => new BehaviorEvent[]
    {
        new BehaviorEvent { action="Laying",    animation="Laying",         virtualHour=9.0f,  spot=dadSpot_LayBed         },
        new BehaviorEvent { action="Eating",    animation="Eating",         virtualHour=10.0f, spot=dadSpot_EatDining      },
        new BehaviorEvent { action="Watching",  animation="Watching",       virtualHour=11.0f, spot=dadSpot_WatchSofa      },
        new BehaviorEvent { action="UsingPhone",animation="UsingPhone",     virtualHour=12.0f, spot=dadSpot_PhoneSofa      },
        new BehaviorEvent { action="Eating",    animation="Eating",         virtualHour=13.0f, spot=dadSpot_EatSofa        },
        new BehaviorEvent { action="Laying",    animation="Laying",         virtualHour=14.5f, spot=dadSpot_LaySofa        },
        new BehaviorEvent { action="Watching",  animation="Watching",       virtualHour=16.0f, spot=dadSpot_WatchSofa      },
        new BehaviorEvent { action="Drinking",  animation="SeatedDrinking", virtualHour=17.5f, spot=dadSpot_SeatedDrinkSofa},
        new BehaviorEvent { action="Eating",    animation="Eating",         virtualHour=19.0f, spot=dadSpot_EatDining      },
        new BehaviorEvent { action="Watching",  animation="Watching",       virtualHour=20.0f, spot=dadSpot_WatchSofa      },
        new BehaviorEvent { action="UsingPhone",animation="UsingPhone",     virtualHour=21.5f, spot=dadSpot_PhoneSofa      },
        new BehaviorEvent { action="Laying",    animation="Laying",         virtualHour=23.5f, spot=dadSpot_LayBed         },
    };

    BehaviorEvent[] MochiMomWeekday() => new BehaviorEvent[]
    {
        new BehaviorEvent { action="Opening",    animation="Opening",        virtualHour=7.0f,  spot=momSpot_OpenKitchen     },
        new BehaviorEvent { action="Cleaning",   animation="Cleaning",       virtualHour=8.0f,  spot=momSpot_CleanKitchen    },
        new BehaviorEvent { action="Reading",    animation="Reading",        virtualHour=10.0f, spot=momSpot_ReadSofa        },
        new BehaviorEvent { action="Eating",     animation="Eating",         virtualHour=12.0f, spot=momSpot_EatDining       },
        new BehaviorEvent { action="Cleaning",   animation="Cleaning",       virtualHour=15.0f, spot=momSpot_CleanLiving     },
        new BehaviorEvent { action="Cooking",    animation="Cooking",        virtualHour=18.0f, spot=momSpot_CookKitchen     },
        new BehaviorEvent { action="Watching",   animation="Watching",       virtualHour=20.0f, spot=momSpot_WatchSofa       },
        new BehaviorEvent { action="Reading",    animation="Reading",        virtualHour=22.0f, spot=momSpot_ReadBedroom     },
    };

    BehaviorEvent[] MochiDadWeekday() => new BehaviorEvent[]
    {
        new BehaviorEvent { action="Typing",     animation="Typing",         virtualHour=7.0f,  spot=dadSpot_TypingDesk      },
        new BehaviorEvent { action="Drinking",   animation="Drinking",       virtualHour=8.5f,  spot=dadSpot_DrinkDesk       },
        new BehaviorEvent { action="UsingPhone", animation="UsingPhone",     virtualHour=10.0f, spot=dadSpot_PhoneSofa       },
        new BehaviorEvent { action="Eating",     animation="Eating",         virtualHour=12.0f, spot=dadSpot_EatDining       },
        new BehaviorEvent { action="Watching",   animation="Watching",       virtualHour=15.5f, spot=dadSpot_WatchSofa       },
        new BehaviorEvent { action="Eating",     animation="Eating",         virtualHour=18.0f, spot=dadSpot_EatDining       },
        new BehaviorEvent { action="Watching",   animation="Watching",       virtualHour=20.0f, spot=dadSpot_WatchSofa       },
        new BehaviorEvent { action="Laying",     animation="Laying",         virtualHour=22.5f, spot=dadSpot_LayBed          },
    };

    BehaviorEvent[] MochiMomWeekend() => new BehaviorEvent[]
    {
        new BehaviorEvent { action="Eating",     animation="Eating",         virtualHour=9.0f,  spot=momSpot_EatDining       },
        new BehaviorEvent { action="Cooking",    animation="Cooking",        virtualHour=10.5f, spot=momSpot_CookKitchen     },
        new BehaviorEvent { action="Reading",    animation="Reading",        virtualHour=12.0f, spot=momSpot_ReadSofa        },
        new BehaviorEvent { action="Laying",     animation="Laying",         virtualHour=14.0f, spot=momSpot_LaySofa         },
        new BehaviorEvent { action="UsingPhone", animation="UsingPhone",     virtualHour=16.0f, spot=momSpot_PhoneSofa       },
        new BehaviorEvent { action="Eating",     animation="Eating",         virtualHour=19.0f, spot=momSpot_EatDining       },
        new BehaviorEvent { action="Watching",   animation="Watching",       virtualHour=20.5f, spot=momSpot_WatchSofa       },
        new BehaviorEvent { action="Laying",     animation="Laying",         virtualHour=23.0f, spot=momSpot_LayBed          },
    };

    BehaviorEvent[] MochiDadWeekend() => new BehaviorEvent[]
    {
        new BehaviorEvent { action="Laying",     animation="Laying",         virtualHour=9.0f,  spot=dadSpot_LayBed          },
        new BehaviorEvent { action="Eating",     animation="Eating",         virtualHour=11.0f, spot=dadSpot_EatDining       },
        new BehaviorEvent { action="UsingPhone", animation="UsingPhone",     virtualHour=12.0f, spot=dadSpot_PhoneSofa       },
        new BehaviorEvent { action="Watching",   animation="Watching",       virtualHour=14.5f, spot=dadSpot_WatchSofa       },
        new BehaviorEvent { action="UsingPhone", animation="UsingPhone",     virtualHour=16.0f, spot=dadSpot_PhoneSofa       },
        new BehaviorEvent { action="Eating",     animation="Eating",         virtualHour=19.0f, spot=dadSpot_EatDining       },
        new BehaviorEvent { action="Watching",   animation="Watching",       virtualHour=20.5f, spot=dadSpot_WatchSofa       },
        new BehaviorEvent { action="Reading",    animation="Reading",        virtualHour=23.5f, spot=dadSpot_PhoneSofa       },
    };

    BehaviorEvent[] ApplyDayDiff(BehaviorEvent[] baseSchedule, DayDiff[] diffs, int dayIndex)
    {
        var todayDiffs = new List<DayDiff>();
        foreach (var d in diffs)
            if (d.dayIndex == dayIndex)
                todayDiffs.Add(d);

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
        ConfigureFunctionalWaterStream();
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
            // The elder-care PoC records authoritative Unity events directly.
            // It intentionally does not wait for, or invoke, image-based HAR.
            if (IsElderCareLogMode())
            {
                flaskReady = true;
                if (runOnStart) StartCoroutine(StartElderCareNextFrame());
                else Debug.Log("[ElderCare] Press Space to start structured logging.");
            }
            else
            {
                StartCoroutine(PollUntilReady());
            }
        }
    }

    bool IsElderCareLogMode()
    {
        return scheduleMode == ScheduleMode.ElderCareNormalDays1To5 ||
            scheduleMode == ScheduleMode.ElderCareMissingMedicineDay6;
    }

    IEnumerator StartElderCareNextFrame()
    {
        yield return null;
        StartExperiment();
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
        if (scheduleMode == ScheduleMode.ElderCareNormalDays1To5)
        {
            StartCoroutine(RunElderCareBehaviorLogExp(true));
            return;
        }
        if (scheduleMode == ScheduleMode.ElderCareMissingMedicineDay6)
        {
            StartCoroutine(RunElderCareBehaviorLogExp(false));
            return;
        }
        if (scheduleMode == ScheduleMode.MochiHandover)
        {
            StartCoroutine(RunSingleExperiment(
                ExperimentType.Baseline,
                "_handover_semantic",
                "robot_exp_mochi_handover",
                "semantic"));
            return;
        }
        if (scheduleMode == ScheduleMode.MochiDualUser)
        {
            StartCoroutine(RunSingleExperiment(
                ExperimentType.Baseline,
                "_mochi_multi_semantic",
                "robot_exp_mochi_multi",
                "semantic"));
            return;
        }
        if (scheduleMode == ScheduleMode.MochiIntegratedDay)
        {
            StartCoroutine(RunSingleExperiment(
                ExperimentType.Baseline,
                "_integrated_day_semantic",
                "robot_exp_mochi_integrated_day",
                "semantic"));
            return;
        }
        if (scheduleMode == ScheduleMode.MochiFunctionalHome)
        {
            StartCoroutine(RunSingleExperiment(
                ExperimentType.Baseline,
                "_functional_home_semantic",
                "robot_exp_mochi_functional_home",
                "semantic"));
            return;
        }
        if (scheduleMode == ScheduleMode.MochiFunctionalDining)
        {
            StartCoroutine(RunSingleExperiment(
                ExperimentType.Baseline,
                "_functional_dining_semantic",
                "robot_exp_mochi_functional_dining",
                "semantic"));
            return;
        }
        if (scheduleMode == ScheduleMode.MochiFunctionalDailyLife)
        {
            StartCoroutine(RunSingleExperiment(
                ExperimentType.Baseline,
                "_functional_daily_life_semantic",
                "robot_exp_mochi_functional_daily_life",
                "semantic"));
            return;
        }
        if (scheduleMode == ScheduleMode.MochiFunctionalDailyLifeRobustness)
        {
            StartCoroutine(RunSingleExperiment(
                ExperimentType.Baseline,
                "_functional_daily_life_robustness_semantic",
                "robot_exp_mochi_functional_daily_life_robustness",
                "semantic"));
            return;
        }
        if (scheduleMode == ScheduleMode.MochiFunctionalDailyLifeVisualRobustness)
        {
            StartCoroutine(RunSingleExperiment(
                ExperimentType.Baseline,
                "_functional_daily_life_visual_robustness_semantic",
                "robot_exp_mochi_functional_daily_life_visual_robustness",
                "semantic"));
            return;
        }
        if (scheduleMode == ScheduleMode.MochiFunctionalDailyLifeOcclusionRobustness)
        {
            StartCoroutine(RunSingleExperiment(
                ExperimentType.Baseline,
                "_functional_daily_life_occlusion_v3_release_semantic",
                "robot_exp_mochi_functional_daily_life_occlusion_v3_release",
                "semantic"));
            return;
        }
        if (scheduleMode == ScheduleMode.MochiFunctionalDailyLifeErgonomicsRobustness)
        {
            StartCoroutine(RunSingleExperiment(
                ExperimentType.Baseline,
                "_functional_daily_life_ergonomics_v4_release_semantic",
                "robot_exp_mochi_functional_daily_life_ergonomics_v4_release",
                "semantic"));
            return;
        }
        if (scheduleMode == ScheduleMode.MochiFunctionalFridgeDoorRobustness)
        {
            StartCoroutine(RunSingleExperiment(
                ExperimentType.Baseline,
                "_functional_fridge_door_v5_release_v4_semantic",
                "robot_exp_mochi_functional_fridge_door_v5_release_v4",
                "semantic"));
            return;
        }
        if (scheduleMode == ScheduleMode.MochiFunctionalMultiRoomDailyRoutine)
        {
            StartCoroutine(RunSingleExperiment(
                ExperimentType.Baseline,
                "_functional_multi_room_v6_semantic",
                "robot_exp_mochi_functional_multi_room_v6",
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
        for (int i = 0; i < AllSchedule.Length; i++)
        {
            var s = AllSchedule[i];
            Debug.Log($"[Schedule] {i+1}/{AllSchedule.Length}: {s.expType} "
                    + $"system={s.systemMode} db={s.dbName}");
            yield return StartCoroutine(
                RunSingleExperiment(s.expType, s.collectionSuffix, s.dbName, s.systemMode));
            yield return new WaitForSeconds(3f);
        }
        isRunning             = false;
        CurrentExperimentMode = "";
        CurrentSystemMode     = "";
        Debug.Log("[Schedule] All experiments complete!");
    }

    IEnumerator RunSingleExperiment(
        ExperimentType expType, string collSuffix,
        string dbName, string systemMode)
    {
        successRuns = skippedRuns = 0;

        float  pickupRate, putdownRate, objConfuse, skelNoise;
        string expModeStr;
        GetNoiseSettings(expType, out pickupRate, out putdownRate,
                         out objConfuse, out skelNoise, out expModeStr);

        CurrentExperimentMode = expModeStr;
        CurrentSystemMode     = systemMode;

        yield return StartCoroutine(
            PostStartExperiment(expModeStr, collSuffix, dbName, systemMode));

        ApplyNoiseTo(userMom, pickupRate, putdownRate, skelNoise);
        ApplyNoiseTo(userDad, pickupRate, putdownRate, skelNoise);
        var dsm = FindObjectOfType<DynamicSyncManager>();
        if (dsm != null) dsm.objectConfusionRate = objConfuse;

        Debug.Log($"[Experiment] Start: {expModeStr} system={systemMode} "
                + $"db={dbName} suffix={collSuffix}");

        _experimentStartUtc = DateTime.UtcNow.ToString("o");
        if (_calendarConfig != null)
            Debug.Log($"[{_calendarConfig.experimentId}] START utc={_experimentStartUtc} events={_calendarConfig.events.Length}");

        yield return StartCoroutine(RunObservationExp());
        yield return StartCoroutine(PostExperimentDone(expModeStr));

        ApplyNoiseTo(userMom, 0f, 0f, 0f);
        ApplyNoiseTo(userDad, 0f, 0f, 0f);
        if (dsm != null) dsm.objectConfusionRate = 0f;

        Debug.Log($"[Experiment] Done: {expModeStr} success={successRuns} skip={skippedRuns}");

        if (_calendarConfig != null && !string.IsNullOrEmpty(experimentOutputDirectory))
        {
            Directory.CreateDirectory(experimentOutputDirectory);
            string completed = "{\"experiment_id\":\"" + _calendarConfig.experimentId
                + "\",\"start_time\":\"" + _experimentStartUtc
                + "\",\"end_time\":\"" + DateTime.UtcNow.ToString("o")
                + "\",\"success_events\":" + successRuns
                + ",\"skipped_events\":" + skippedRuns + "}";
            File.WriteAllText(Path.Combine(experimentOutputDirectory, "EXPERIMENT_COMPLETE.json"), completed);
            Debug.Log($"[{_calendarConfig.experimentId}] COMPLETE success={successRuns} skip={skippedRuns}");
        }

        if (!autoRunAll)
        {
            isRunning             = false;
            CurrentExperimentMode = "";
            CurrentSystemMode     = "";
        }
    }

    IEnumerator RunObservationExp()
    {
        if (scheduleMode == ScheduleMode.MochiHandover)
        {
            yield return StartCoroutine(RunHandoverObservationExp());
            yield break;
        }
        if (scheduleMode == ScheduleMode.MochiDualUser)
        {
            yield return StartCoroutine(RunMochiDualObservationExp());
            yield break;
        }
        if (scheduleMode == ScheduleMode.MochiIntegratedDay)
        {
            yield return StartCoroutine(RunMochiIntegratedDayExp());
            yield break;
        }
        if (scheduleMode == ScheduleMode.MochiFunctionalHome)
        {
            yield return StartCoroutine(RunFunctionalHomeV2Exp());
            yield break;
        }
        if (scheduleMode == ScheduleMode.MochiFunctionalDining)
        {
            yield return StartCoroutine(RunFunctionalDiningExp());
            yield break;
        }
        if (scheduleMode == ScheduleMode.MochiFunctionalDailyLife)
        {
            yield return StartCoroutine(RunFunctionalDailyLifeExp());
            yield break;
        }
        if (scheduleMode == ScheduleMode.MochiFunctionalDailyLifeRobustness)
        {
            yield return StartCoroutine(RunFunctionalDailyLifeRobustnessExp());
            yield break;
        }
        if (scheduleMode == ScheduleMode.MochiFunctionalDailyLifeVisualRobustness)
        {
            yield return StartCoroutine(RunFunctionalDailyLifeVisualRobustnessExp());
            yield break;
        }
        if (scheduleMode == ScheduleMode.MochiFunctionalDailyLifeOcclusionRobustness)
        {
            yield return StartCoroutine(RunFunctionalDailyLifeOcclusionRobustnessExp());
            yield break;
        }
        if (scheduleMode == ScheduleMode.MochiFunctionalDailyLifeErgonomicsRobustness)
        {
            yield return StartCoroutine(RunFunctionalDailyLifeErgonomicsRobustnessExp());
            yield break;
        }
        if (scheduleMode == ScheduleMode.MochiFunctionalFridgeDoorRobustness)
        {
            yield return StartCoroutine(RunFunctionalFridgeDoorRobustnessExp());
            yield break;
        }
        if (scheduleMode == ScheduleMode.MochiFunctionalMultiRoomDailyRoutine)
        {
            yield return StartCoroutine(RunFunctionalMultiRoomDailyRoutineExp());
            yield break;
        }
        if (_calendarConfig != null)
        {
            yield return StartCoroutine(RunExternalCalendar());
            yield break;
        }
        UseVirtualDay     = true;
        CurrentVirtualDay = 1;

        int weekdayCounter = 0;
        int weekendCounter = 0;

        for (int day = 0; day < WeekPattern.Length; day++)
        {
            CurrentVirtualDay = day + 1;
            DayType dayType   = WeekPattern[day];

            BehaviorEvent[] momSchedule;
            BehaviorEvent[] dadSchedule;

            if (dayType == DayType.Weekday)
            {
                momSchedule = ApplyDayDiff(MomWeekday(), MOM_WEEKDAY_DIFFS, weekdayCounter);
                dadSchedule = ApplyDayDiff(DadWeekday(), DAD_WEEKDAY_DIFFS, weekdayCounter);
                weekdayCounter++;
            }
            else
            {
                momSchedule = ApplyDayDiff(MomWeekend(), MOM_WEEKEND_DIFFS, weekendCounter);
                dadSchedule = ApplyDayDiff(DadWeekend(), DAD_WEEKEND_DIFFS, weekendCounter);
                weekendCounter++;
            }

            var allEvents = new List<(UserEntity user, BehaviorEvent ev)>();
            foreach (var ev in momSchedule) allEvents.Add((userMom, ev));
            foreach (var ev in dadSchedule) allEvents.Add((userDad, ev));
            allEvents.Sort((a, b) => a.ev.virtualHour.CompareTo(b.ev.virtualHour));

            foreach (var (user, ev) in allEvents)
            {
                if (user == null) { skippedRuns++; continue; }

                UserEntity other = (user == userMom) ? userDad : userMom;
                if (other != null) other.gameObject.SetActive(false);
                user.gameObject.SetActive(true);

                yield return StartCoroutine(RunBehaviorEvent(user, ev));

                if (other != null)
                {
                    WarpUserToSpot(other);
                    other.gameObject.SetActive(true);
                }
                successRuns++;
            }

            Debug.Log($"[Experiment] Day {day+1}/{WeekPattern.Length} "
                    + $"success={successRuns} skip={skippedRuns}");
        }
    }

    IEnumerator RunMochiDualObservationExp()
    {
        UseVirtualDay = true;
        userMom.gameObject.SetActive(true);
        userDad.gameObject.SetActive(true);

        for (int day = 0; day < WeekPattern.Length; day++)
        {
            CurrentVirtualDay = day + 1;
            bool weekday = WeekPattern[day] == DayType.Weekday;
            BehaviorEvent[] momSchedule = weekday ? MochiMomWeekday() : MochiMomWeekend();
            BehaviorEvent[] dadSchedule = weekday ? MochiDadWeekday() : MochiDadWeekend();
            var events = new List<(UserEntity user, BehaviorEvent ev)>();
            foreach (var ev in momSchedule) events.Add((userMom, ev));
            foreach (var ev in dadSchedule) events.Add((userDad, ev));
            events.Sort((a, b) => a.ev.virtualHour.CompareTo(b.ev.virtualHour));

            int index = 0;
            while (index < events.Count)
            {
                float anchorHour = events[index].ev.virtualHour;
                var group = new List<(UserEntity user, BehaviorEvent ev)>();
                while (index < events.Count &&
                       Mathf.Abs(events[index].ev.virtualHour - anchorHour) <= (5f / 60f))
                {
                    group.Add(events[index]);
                    index++;
                }

                int pending = group.Count;
                foreach (var item in group)
                    StartCoroutine(RunMochiBehavior(item.user, item.ev, () => pending--));
                while (pending > 0) yield return null;
                successRuns += group.Count;
            }

            Debug.Log($"[MochiDual] Day {day+1}/{WeekPattern.Length} "
                    + $"success={successRuns} skip={skippedRuns}");
        }
    }

    IEnumerator RunMochiIntegratedDayExp()
    {
        UseVirtualDay = true;
        CurrentVirtualDay = 1;
        string integratedRunId = DateTime.UtcNow.ToString("yyyyMMdd-HHmmssfff");
        userMom.gameObject.SetActive(true);
        userDad.gameObject.SetActive(true);

        var events = new List<(UserEntity user, BehaviorEvent ev)>();
        foreach (var ev in MochiMomWeekday()) events.Add((userMom, ev));
        foreach (var ev in MochiDadWeekday()) events.Add((userDad, ev));
        events.Sort((a, b) => a.ev.virtualHour.CompareTo(b.ev.virtualHour));

        bool interactionCompleted = false;
        int index = 0;
        Debug.Log($"[IntegratedDay] START day=1 handover={integratedHandoverHour:F2}");
        while (index < events.Count)
        {
            float anchorHour = events[index].ev.virtualHour;
            if (!interactionCompleted && anchorHour > integratedHandoverHour)
            {
                yield return StartCoroutine(RunDailyDrinkHandoverEvent(
                    1, integratedHandoverHour, integratedMomGives,
                    integratedRunId));
                interactionCompleted = true;
            }

            var group = new List<(UserEntity user, BehaviorEvent ev)>();
            while (index < events.Count &&
                   Mathf.Abs(events[index].ev.virtualHour - anchorHour) <= (5f / 60f))
            {
                group.Add(events[index]);
                index++;
            }

            int pending = group.Count;
            foreach (var item in group)
                StartCoroutine(RunMochiBehavior(item.user, item.ev, () => pending--));
            while (pending > 0) yield return null;
            successRuns += group.Count;
        }

        if (!interactionCompleted)
            yield return StartCoroutine(RunDailyDrinkHandoverEvent(
                1, integratedHandoverHour, integratedMomGives,
                integratedRunId));

        Debug.Log($"[IntegratedDay] COMPLETE success={successRuns} skip={skippedRuns}");
    }

    IEnumerator RunDailyDrinkHandoverEvent(
        int day, float hour, bool momGives, string runId)
    {
        Debug.Log($"[IntegratedDay] PAUSE daily schedule at {hour:F2}; "
                + "starting PickUp->HandOver->Drink->PutDown");
        yield return StartCoroutine(RunHandoverTrial(
            day, 1, hour, momGives, true,
            $"daily-handover-{runId}"));
        if (_lastHandoverSucceeded)
        {
            successRuns += 5;
            Debug.Log("[IntegratedDay] RESUME daily schedule after successful interaction");
        }
        else
        {
            skippedRuns += 5;
            Debug.LogWarning("[IntegratedDay] RESUME daily schedule after recovered interaction failure");
        }
    }

    IEnumerator RunFunctionalHomeV2Exp()
    {
        UseVirtualDay = true;
        CurrentVirtualDay = 1;
        userMom.gameObject.SetActive(true);
        userDad.gameObject.SetActive(true);

        string runId = DateTime.UtcNow.ToString("yyyyMMdd-HHmmssfff");
        Debug.Log($"[FunctionalHome] START id={runId}");

        bool configured = functionalOpenFridgeSpot != null &&
            functionalFridgePickupSpot != null &&
            functionalPourSpot != null && functionalGiveSpot != null &&
            functionalReceiveSpot != null && functionalSinkSpot != null;
        if (!configured)
        {
            skippedRuns += 12;
            Debug.LogError(
                "[FunctionalHome] Missing V2 spots. Run Mochi > Functional Home > Build Functional Home V2.");
            yield break;
        }

        SetFunctionalProps(true);

        yield return StartCoroutine(RunFunctionalAction(
            userMom, "OpeningFridge", "Opening",
            functionalOpenFridgeSpot, 7.0f, true));
        yield return StartCoroutine(RunFunctionalAction(
            userMom, "TakingBottleFromFridge", "PickingUp",
            functionalFridgePickupSpot, 7.1f,
            propMotion: FunctionalPropMotion.PickUpBottle));
        Transform functionalCloseSpot = ConfigureFridgeClosingSpot(userMom);
        yield return StartCoroutine(RunFunctionalAction(
            userMom, "ClosingFridge", "Opening",
            functionalCloseSpot, 7.2f, false, true));
        yield return StartCoroutine(RunFunctionalAction(
            userMom, "CarryingBottle", "Standing",
            functionalPourSpot, 7.3f));
        yield return StartCoroutine(RunFunctionalAction(
            userMom, "PreparingCup", "PickingUp",
            functionalPourSpot, 7.4f));
        yield return StartCoroutine(RunFunctionalAction(
            userMom, "PouringWater", "Cooking",
            functionalPourSpot, 7.5f,
            propMotion: FunctionalPropMotion.PourBottle));
        yield return StartCoroutine(RunFunctionalAction(
            userMom, "PuttingBottleDown", "PuttingDown",
            functionalPourSpot, 7.6f,
            propMotion: FunctionalPropMotion.PutBottleDown));

        // The authored Drinking item is the tracked water bottle for pickup
        // and handover, so hide the preparation cup before the exchange.
        if (functionalCupObject != null) functionalCupObject.SetActive(false);

        yield return StartCoroutine(RunHandoverTrial(
            1, 1, 8.0f, true, true,
            $"functional-home-{runId}",
            functionalGiveSpot, functionalReceiveSpot, "water-bottle"));

        if (_lastHandoverSucceeded) successRuns += 5;
        else skippedRuns += 5;

        SetFunctionalProps(false);
        Debug.Log($"[FunctionalHome] COMPLETE id={runId} "
                + $"success={successRuns} skip={skippedRuns}");
    }

    IEnumerator RunFunctionalAction(
        UserEntity user, string label, string animatorState,
        Transform spot, float virtualHour,
        bool openFridge = false, bool closeFridge = false,
        FunctionalPropMotion propMotion = FunctionalPropMotion.None)
    {
        CurrentVirtualHour = virtualHour;
        currentVirtualHour = virtualHour;
        CurrentTimeSlot = GetSlotName(virtualHour);
        SetUsersVirtualHour(virtualHour);
        PostVirtualHourFireAndForget(virtualHour);

        if (user == null || spot == null)
        {
            skippedRuns++;
            Debug.LogError($"[FunctionalHome] SKIP {label}: missing user or spot");
            yield break;
        }

        bool strictFridgeQuality =
            scheduleMode == ScheduleMode.MochiFunctionalFridgeDoorRobustness;
        bool actionPass = true;
        yield return StartCoroutine(user.MoveToInteractionSpot(spot, false));
        user.transform.rotation = spot.rotation;
        if (strictFridgeQuality &&
            (user.LastInteractionPlacementError < 0f ||
             user.LastInteractionPlacementError > 0.20f))
        {
            actionPass = false;
            Debug.LogWarning($"[FunctionalFridgeDoorQuality] action={label} "
                    + $"placementError={user.LastInteractionPlacementError:F3}m "
                    + "result=FAIL");
        }

        if (label == "TakingBottleFromFridge")
        {
            bool distancePass = LogFunctionalInteractionDistance(
                label, user,
                functionalBottleObject != null
                    ? functionalBottleObject.transform : null,
                0.25f, 0.72f);
            if (strictFridgeQuality && !distancePass) actionPass = false;
        }
        else if (label == "OpeningFridge" || label == "ClosingFridge")
        {
            bool distancePass = LogFunctionalInteractionDistance(
                label, user, user.fridgeDoor, 0.25f, 0.62f);
            if (strictFridgeQuality && !distancePass) actionPass = false;
        }
        else if (label == "PreparingCup" || label == "PouringWater")
            LogFunctionalInteractionDistance(
                label, user,
                functionalCupObject != null ? functionalCupObject.transform : null,
                0.35f, 0.60f);

        user.BeginInteractionPose(label, animatorState);

        bool fridgeReachActive = false;
        if ((openFridge || closeFridge) && user.fridgeDoor != null)
        {
            Vector3 handTarget = GetFridgeHandTarget(user);
            fridgeReachActive = user.BeginObjectInteractionReach(
                user.fridgeDoor, handTarget);
            if (fridgeReachActive)
            {
                yield return new WaitForSeconds(0.35f);
                float reach = user.CurrentObjectInteractionReachDistance();
                bool reachable = reach >= 0f && reach <= 0.72f;
                Debug.Log($"[ObjectIK] action={label} shoulderReach={reach:F3}m "
                        + $"result={(reachable ? "PASS" : "FAIL")}");
                if (!reachable)
                {
                    if (strictFridgeQuality) actionPass = false;
                    Debug.LogWarning(
                        $"[ObjectIK] {label} target exceeds the ergonomic arm reach.");
                }
            }
            else if (strictFridgeQuality) actionPass = false;
        }

        if (propMotion == FunctionalPropMotion.PickUpBottle &&
            functionalBottleObject != null)
        {
            Vector3 bottleTarget = GetObjectHandTarget(
                user, functionalBottleObject.transform);
            bool pickupReachActive = user.BeginObjectInteractionReach(
                functionalBottleObject.transform, bottleTarget);
            if (pickupReachActive)
            {
                yield return new WaitForSeconds(0.40f);
                float reach = user.CurrentObjectInteractionReachDistance();
                bool reachable = reach >= 0f && reach <= 0.72f;
                Debug.Log($"[ObjectIK] action=TakingBottleFromFridge "
                        + $"shoulderReach={reach:F3}m "
                        + $"result={(reachable ? "PASS" : "FAIL")}");
                if (!reachable)
                {
                    if (strictFridgeQuality) actionPass = false;
                    Debug.LogWarning(
                        "[ObjectIK] Bottle pickup exceeds the ergonomic arm reach.");
                }
            }
            else if (strictFridgeQuality) actionPass = false;

            AttachFunctionalBottleToHand(user);
            yield return StartCoroutine(
                user.RecordHeldObjectPickup(functionalBottleObject.name));
            if (pickupReachActive)
            {
                user.EndObjectInteractionReach();
                yield return new WaitForSeconds(0.15f);
            }
        }

        if (openFridge)
        {
            yield return StartCoroutine(user.SetFridgeDoorOpen(true));
            if (strictFridgeQuality &&
                !ValidateFridgeDoorMotion(label, user))
                actionPass = false;
        }

        // Closing must happen before the evidence capture so the semantic label
        // and the visible door state describe the same event.
        if (closeFridge)
        {
            yield return StartCoroutine(user.SetFridgeDoorOpen(false));
            if (strictFridgeQuality &&
                !ValidateFridgeDoorMotion(label, user))
                actionPass = false;
        }

        Quaternion bottlePoseBeforePour = Quaternion.identity;
        if (propMotion == FunctionalPropMotion.PourBottle &&
            functionalBottleObject != null)
        {
            bottlePoseBeforePour = functionalBottleObject.transform.localRotation;
            yield return StartCoroutine(AnimateFunctionalBottleRotation(
                bottlePoseBeforePour,
                bottlePoseBeforePour * Quaternion.Euler(0f, 0f, -68f), 0.45f));
            SetFunctionalWaterStreamVisible(true);
        }

        yield return new WaitForSeconds(functionalActionHoldDuration);
        if (cameraManager != null)
        {
            if (strictFridgeQuality)
                yield return StartCoroutine(cameraManager.TriggerNamedCapture(
                    user, label, "FunctionalFridge_Evidence"));
            else
                yield return StartCoroutine(
                    cameraManager.TriggerManualCapture(user, label));
        }

        if (propMotion == FunctionalPropMotion.PourBottle &&
            functionalBottleObject != null)
        {
            SetFunctionalWaterStreamVisible(false);
            yield return StartCoroutine(AnimateFunctionalBottleRotation(
                functionalBottleObject.transform.localRotation,
                bottlePoseBeforePour, 0.35f));
        }

        if (propMotion == FunctionalPropMotion.PutBottleDown)
            RestoreFunctionalBottlePose();

        if (fridgeReachActive)
        {
            user.EndObjectInteractionReach();
            yield return new WaitForSeconds(0.20f);
        }

        user.EndInteractionPose();
        if (actionPass)
        {
            successRuns++;
            Debug.Log($"[FunctionalHome] STEP {label} complete result=PASS");
        }
        else
        {
            skippedRuns++;
            Debug.LogWarning($"[FunctionalHome] STEP {label} complete result=FAIL");
        }
    }

    bool LogFunctionalInteractionDistance(
        string label, UserEntity user, Transform target,
        float minimum, float maximum)
    {
        if (user == null || target == null) return false;

        Vector3 userPosition = user.transform.position;
        Vector3 targetPosition = target.position;
        Collider targetCollider = target.GetComponentInChildren<Collider>();
        if (targetCollider != null)
        {
            Vector3 query = userPosition;
            query.y = targetCollider.bounds.center.y;
            targetPosition = targetCollider.ClosestPoint(query);
        }
        else
        {
            Renderer targetRenderer = target.GetComponentInChildren<Renderer>();
            if (targetRenderer != null)
            {
                Vector3 query = userPosition;
                query.y = targetRenderer.bounds.center.y;
                targetPosition = targetRenderer.bounds.ClosestPoint(query);
            }
        }

        userPosition.y = 0f;
        targetPosition.y = 0f;
        float distance = Vector3.Distance(userPosition, targetPosition);
        bool passed = distance >= minimum && distance <= maximum;
        Debug.Log($"[InteractionDistance] action={label} "
                + $"distance={distance:F3}m expected={minimum:F2}-{maximum:F2}m "
                + $"result={(passed ? "PASS" : "FAIL")}");
        if (!passed)
            Debug.LogWarning(
                $"[InteractionDistance] {label} is outside the ergonomic range.");
        return passed;
    }

    bool ValidateFridgeDoorMotion(string label, UserEntity user)
    {
        if (user == null) return false;
        float angleError = Mathf.Abs(
            user.CurrentFridgeDoorAngle - user.LastFridgeDoorTargetAngle);
        bool pass = !user.LastFridgeDoorBlocked &&
            angleError <= 1f &&
            user.LastFridgeDoorMinimumClearance >=
                FRIDGE_MINIMUM_SAFETY_CLEARANCE;
        Debug.Log($"[FunctionalFridgeDoorQuality] action={label} "
                + $"target={user.LastFridgeDoorTargetAngle:F1} "
                + $"achieved={user.CurrentFridgeDoorAngle:F1} "
                + $"angleError={angleError:F2} "
                + $"minimumClearance={user.LastFridgeDoorMinimumClearance:F3}m "
                + $"requiredClearance={FRIDGE_MINIMUM_SAFETY_CLEARANCE:F3}m "
                + $"blocked={user.LastFridgeDoorBlocked} "
                + $"result={(pass ? "PASS" : "FAIL")}");
        return pass;
    }

    Vector3 GetFridgeHandTarget(UserEntity user)
    {
        if (user == null) return Vector3.zero;
        Transform door = user.fridgeDoor;
        if (door == null) return user.transform.position + Vector3.up * 1.25f;

        Collider doorCollider = door.GetComponent<Collider>();
        if (doorCollider == null) return door.position;

        Bounds bounds = doorCollider.bounds;
        Vector3 query = user.transform.position + Vector3.up * 1.30f;
        query.y = Mathf.Clamp(query.y, bounds.min.y + 0.08f, bounds.max.y - 0.08f);
        Vector3 target = doorCollider.ClosestPoint(query);

        Vector3 outward = target - bounds.center;
        outward.y = 0f;
        if (outward.sqrMagnitude < 0.0001f)
        {
            outward = user.transform.position - bounds.center;
            outward.y = 0f;
        }
        if (outward.sqrMagnitude > 0.0001f)
            target += outward.normalized * 0.025f;
        return target;
    }

    Transform ConfigureFridgeClosingSpot(UserEntity user)
    {
        if (user == null || user.fridgeDoor == null)
            return functionalOpenFridgeSpot;
        Collider doorCollider = user.fridgeDoor.GetComponent<Collider>();
        Vector3 hinge = user.fridgeHingePoint != null
            ? user.fridgeHingePoint.position : user.fridgeDoor.position;
        Vector3 doorCenter = doorCollider != null
            ? doorCollider.bounds.center : user.fridgeDoor.position;
        Vector3 radial = doorCenter - hinge;
        radial.y = 0f;
        if (radial.sqrMagnitude < 0.0001f)
            radial = -user.fridgeDoor.right;
        radial.Normalize();

        float centerRadius = HorizontalDistance(hinge, doorCenter);
        float halfExtent = 0.45f;
        if (doorCollider != null)
        {
            Vector3 extents = doorCollider.bounds.extents;
            halfExtent = Mathf.Abs(radial.x) * extents.x
                + Mathf.Abs(radial.z) * extents.z;
        }
        Vector3 position = hinge + radial * (centerRadius + halfExtent + 0.38f);
        position.y = 0f;
        Vector3 faceDirection = doorCenter - position;
        faceDirection.y = 0f;

        if (_functionalFridgeClosingSpot == null)
        {
            GameObject value = new GameObject("Runtime_FridgeClosingSpot");
            _functionalFridgeClosingSpot = value.transform;
        }
        _functionalFridgeClosingSpot.SetPositionAndRotation(
            position,
            faceDirection.sqrMagnitude > 0.0001f
                ? Quaternion.LookRotation(faceDirection.normalized)
                : user.transform.rotation);
        Debug.Log($"[FunctionalFridgeDoor] closingSpot={position:F3} "
                + $"doorCenter={doorCenter:F3} hinge={hinge:F3} "
                + $"radial={radial:F3} edgeRadius={centerRadius + halfExtent:F3}m");
        return _functionalFridgeClosingSpot;
    }

    static float HorizontalDistance(Vector3 a, Vector3 b)
    {
        a.y = 0f;
        b.y = 0f;
        return Vector3.Distance(a, b);
    }

    Vector3 GetObjectHandTarget(UserEntity user, Transform targetObject)
    {
        if (user == null || targetObject == null) return Vector3.zero;

        Bounds bounds = new Bounds(targetObject.position, Vector3.zero);
        bool hasBounds = false;
        Collider targetCollider = targetObject.GetComponentInChildren<Collider>();
        if (targetCollider != null)
        {
            bounds = targetCollider.bounds;
            hasBounds = true;
        }
        else
        {
            foreach (Renderer renderer in
                     targetObject.GetComponentsInChildren<Renderer>(true))
            {
                if (!hasBounds)
                {
                    bounds = renderer.bounds;
                    hasBounds = true;
                }
                else bounds.Encapsulate(renderer.bounds);
            }
        }

        if (!hasBounds) return targetObject.position;
        Vector3 query = user.transform.position + Vector3.up * 1.20f;
        query.y = Mathf.Clamp(query.y, bounds.min.y + 0.02f, bounds.max.y - 0.02f);
        Vector3 target = bounds.ClosestPoint(query);
        Vector3 outward = target - bounds.center;
        outward.y = 0f;
        if (outward.sqrMagnitude < 0.0001f)
        {
            outward = user.transform.position - bounds.center;
            outward.y = 0f;
        }
        if (outward.sqrMagnitude > 0.0001f)
            target += outward.normalized * 0.015f;
        return target;
    }

    IEnumerator RunFunctionalDiningExp()
    {
        UseVirtualDay = true;
        CurrentVirtualDay = 1;
        userMom.gameObject.SetActive(true);
        userDad.gameObject.SetActive(false);

        string runId = DateTime.UtcNow.ToString("yyyyMMdd-HHmmssfff");
        Debug.Log($"[FunctionalDining] START id={runId}");

        bool configured = userMom != null && functionalDiningPickupSpot != null &&
            functionalDiningCarrySpot != null &&
            functionalDiningApproachSpot != null && functionalDiningSeatSpot != null &&
            functionalDiningTableSurfaceSpot != null &&
            functionalDiningSinkSurfaceSpot != null &&
            functionalDiningMealObject != null;
        if (!configured)
        {
            skippedRuns += 8;
            Debug.LogError(
                "[FunctionalDining] Missing dining configuration. Rebuild FunctionalHome_V2.");
            yield break;
        }

        CacheDiningMealPose();
        RestoreDiningMealPose(false);

        SetFunctionalDiningTime(12.0f);
        yield return StartCoroutine(userMom.MoveToInteractionSpot(
            functionalDiningPickupSpot, false));
        userMom.transform.rotation = functionalDiningPickupSpot.rotation;
        userMom.SetPreserveHeldItems(true);
        userMom.BeginInteractionPose("TakingMealFromCounter", "PickingUp");
        userMom.PreActivateHeldObject("Eating");
        SetDiningMealCarryPose(userMom);
        yield return StartCoroutine(CaptureFunctionalDiningStep(
            userMom, "TakingMealFromCounter"));
        if (userMom.eatItem != null && userMom.eatItem.item2 != null)
            userMom.eatItem.item2.SetActive(false);
        userMom.EndInteractionPose();

        SetFunctionalDiningTime(12.1f);
        yield return StartCoroutine(userMom.MoveToInteractionSpot(
            functionalDiningCarrySpot, false));
        userMom.transform.rotation = functionalDiningCarrySpot.rotation;
        userMom.BeginInteractionPose("CarryingMeal", "Standing");
        yield return StartCoroutine(CaptureFunctionalDiningStep(
            userMom, "CarryingMeal"));
        userMom.EndInteractionPose();

        SetFunctionalDiningTime(12.2f);
        yield return StartCoroutine(userMom.MoveToInteractionSpot(
            functionalDiningApproachSpot, false));
        userMom.transform.rotation = functionalDiningApproachSpot.rotation;
        float actualPlacementReach = Vector3.Distance(
            userMom.transform.position + Vector3.up * 1.35f,
            functionalDiningTableSurfaceSpot.position);
        Debug.Log($"[FunctionalDining] placement actualReach={actualPlacementReach:F3}m "
                + $"userPos={userMom.transform.position:F3} "
                + $"mealPos={functionalDiningTableSurfaceSpot.position:F3}");
        if (actualPlacementReach > 0.68f)
            Debug.LogWarning(
                $"[FunctionalDining] placement reach exceeds ergonomic limit: "
                + $"{actualPlacementReach:F3}m");
        userMom.BeginInteractionPose("PlacingMealOnTable", "PuttingDown");
        userMom.EndTwoHandCarry();
        yield return StartCoroutine(AnimateDiningMealToSpot(
            functionalDiningTableSurfaceSpot, 0.5f));
        yield return StartCoroutine(userMom.RecordHeldObjectPutdown());
        userMom.BeginTwoHandCarry(functionalDiningMealObject.transform.position, 0.12f);
        yield return StartCoroutine(CaptureFunctionalDiningStep(
            userMom, "PlacingMealOnTable"));
        userMom.EndTwoHandCarry();
        userMom.EndInteractionPose();

        SetFunctionalDiningTime(12.3f);
        yield return StartCoroutine(userMom.MoveToInteractionSeat(
            functionalDiningSeatSpot));
        userMom.BeginInteractionPose("SittingAtDiningTable", "Sitting");
        yield return StartCoroutine(CaptureFunctionalDiningStep(
            userMom, "SittingAtDiningTable"));
        userMom.SuspendInteractionCapture();

        SetFunctionalDiningTime(12.4f);
        yield return StartCoroutine(userMom.RecordHeldObjectPickup(
            functionalDiningMealObject.name));
        yield return StartCoroutine(AttachDiningMealToHand(0.35f));
        if (userMom.eatItem != null && userMom.eatItem.item2 != null)
            userMom.eatItem.item2.SetActive(true);
        userMom.BeginInteractionPose("EatingMeal", "Eating");
        yield return StartCoroutine(CaptureFunctionalDiningStep(
            userMom, "EatingMeal"));
        userMom.EndInteractionPose();
        if (userMom.eatItem != null && userMom.eatItem.item2 != null)
            userMom.eatItem.item2.SetActive(false);
        yield return StartCoroutine(AnimateDiningMealToSpot(
            functionalDiningTableSurfaceSpot, 0.35f));
        yield return StartCoroutine(userMom.RecordHeldObjectPutdown());

        SetFunctionalDiningTime(12.5f);
        userMom.BeginInteractionPose("StandingFromDiningTable", "StandUp");
        yield return StartCoroutine(CaptureFunctionalDiningStep(
            userMom, "StandingFromDiningTable"));
        userMom.ExitInteractionSeat();
        userMom.EndInteractionPose();

        SetFunctionalDiningTime(12.6f);
        yield return StartCoroutine(userMom.RecordHeldObjectPickup(
            functionalDiningMealObject.name));
        yield return StartCoroutine(AttachDiningMealToHand(0.35f));
        SetDiningMealCarryPose(userMom);
        userMom.BeginInteractionPose("ClearingTable", "PickingUp");
        yield return StartCoroutine(CaptureFunctionalDiningStep(
            userMom, "ClearingTable"));
        userMom.EndInteractionPose();

        SetFunctionalDiningTime(12.7f);
        yield return StartCoroutine(userMom.MoveToInteractionSpot(
            functionalSinkSpot, false));
        userMom.transform.rotation = functionalSinkSpot.rotation;
        userMom.BeginInteractionPose("PuttingDishInSink", "PuttingDown");
        userMom.EndTwoHandCarry();
        yield return StartCoroutine(AnimateDiningMealToSpot(
            functionalDiningSinkSurfaceSpot, 0.5f));
        yield return StartCoroutine(userMom.RecordHeldObjectPutdown());
        userMom.BeginTwoHandCarry(functionalDiningMealObject.transform.position, 0.12f);
        yield return StartCoroutine(CaptureFunctionalDiningStep(
            userMom, "PuttingDishInSink"));
        userMom.EndTwoHandCarry();
        yield return StartCoroutine(userMom.ClearHeldObject());
        userMom.SetPreserveHeldItems(false);
        RestoreDiningMealPose(false);
        userMom.EndInteractionPose();

        Debug.Log($"[FunctionalDining] COMPLETE id={runId} "
                + $"success={successRuns} skip={skippedRuns}");
    }

    IEnumerator RunFunctionalDailyLifeExp()
    {
        UseVirtualDay = true;
        CurrentVirtualDay = 1;
        if (userMom != null) userMom.gameObject.SetActive(true);
        if (userDad != null) userDad.gameObject.SetActive(false);

        if (functionalDailyLifeScenario == null)
        {
            skippedRuns += 45;
            Debug.LogError(
                "[FunctionalDailyLife] Scenario is missing. Rebuild FunctionalHome_V2.");
            yield break;
        }

        functionalDailyLifeScenario.runner = this;
        functionalDailyLifeScenario.user = userMom;
        functionalDailyLifeScenario.cameraManager = cameraManager;
        yield return StartCoroutine(functionalDailyLifeScenario.Run());
        successRuns += functionalDailyLifeScenario.CompletedSteps;
        skippedRuns += functionalDailyLifeScenario.SkippedSteps;
        Debug.Log($"[FunctionalDailyLife] RUNNER COMPLETE "
                + $"success={successRuns} skip={skippedRuns}");
    }

    IEnumerator RunFunctionalDailyLifeRobustnessExp()
    {
        UseVirtualDay = true;
        CurrentVirtualDay = 1;
        if (userMom != null) userMom.gameObject.SetActive(true);
        if (userDad != null) userDad.gameObject.SetActive(false);

        if (functionalDailyLifeScenario == null)
        {
            skippedRuns += 135;
            Debug.LogError(
                "[FunctionalDailyLifeRobustness] Scenario is missing. "
              + "Rebuild FunctionalHome_V2.");
            yield break;
        }

        functionalDailyLifeScenario.runner = this;
        functionalDailyLifeScenario.user = userMom;
        functionalDailyLifeScenario.cameraManager = cameraManager;

        for (int variant = 1; variant <= 3; variant++)
        {
            Debug.Log($"[FunctionalDailyLifeRobustness] VARIANT {variant}/3 START");
            yield return StartCoroutine(functionalDailyLifeScenario.Run(variant));
            successRuns += functionalDailyLifeScenario.CompletedSteps;
            skippedRuns += functionalDailyLifeScenario.SkippedSteps;
            Debug.Log($"[FunctionalDailyLifeRobustness] VARIANT {variant}/3 COMPLETE "
                    + $"success={functionalDailyLifeScenario.CompletedSteps} "
                    + $"skip={functionalDailyLifeScenario.SkippedSteps}");
        }

        Debug.Log($"[FunctionalDailyLifeRobustness] RUNNER COMPLETE "
                + $"success={successRuns} skip={skippedRuns}");
    }

    IEnumerator RunFunctionalDailyLifeVisualRobustnessExp()
    {
        UseVirtualDay = true;
        CurrentVirtualDay = 1;
        if (userMom != null) userMom.gameObject.SetActive(true);
        if (userDad != null) userDad.gameObject.SetActive(false);

        if (functionalDailyLifeScenario == null)
        {
            skippedRuns += 135;
            Debug.LogError(
                "[FunctionalDailyLifeVisualRobustness] Scenario is missing. "
              + "Rebuild FunctionalHome_V2.");
            yield break;
        }

        functionalDailyLifeScenario.runner = this;
        functionalDailyLifeScenario.user = userMom;
        functionalDailyLifeScenario.cameraManager = cameraManager;

        for (int variant = 4; variant <= 6; variant++)
        {
            Debug.Log($"[FunctionalDailyLifeVisualRobustness] "
                    + $"VARIANT {variant - 3}/3 START profile={variant}");
            yield return StartCoroutine(functionalDailyLifeScenario.Run(variant));
            successRuns += functionalDailyLifeScenario.CompletedSteps;
            skippedRuns += functionalDailyLifeScenario.SkippedSteps;
            Debug.Log($"[FunctionalDailyLifeVisualRobustness] "
                    + $"VARIANT {variant - 3}/3 COMPLETE "
                    + $"success={functionalDailyLifeScenario.CompletedSteps} "
                    + $"skip={functionalDailyLifeScenario.SkippedSteps}");
        }

        Debug.Log($"[FunctionalDailyLifeVisualRobustness] RUNNER COMPLETE "
                + $"success={successRuns} skip={skippedRuns}");
    }

    IEnumerator RunFunctionalDailyLifeOcclusionRobustnessExp()
    {
        UseVirtualDay = true;
        CurrentVirtualDay = 1;
        if (userMom != null) userMom.gameObject.SetActive(true);
        if (userDad != null) userDad.gameObject.SetActive(false);

        if (functionalDailyLifeScenario == null)
        {
            skippedRuns += 135;
            Debug.LogError(
                "[FunctionalDailyLifeOcclusionRobustness] Scenario is missing. "
              + "Rebuild FunctionalHome_V2.");
            yield break;
        }

        functionalDailyLifeScenario.runner = this;
        functionalDailyLifeScenario.user = userMom;
        functionalDailyLifeScenario.cameraManager = cameraManager;

        for (int variant = 7; variant <= 9; variant++)
        {
            Debug.Log($"[FunctionalDailyLifeOcclusionRobustness] "
                    + $"VARIANT {variant - 6}/3 START profile={variant}");
            yield return StartCoroutine(functionalDailyLifeScenario.Run(variant));
            successRuns += functionalDailyLifeScenario.CompletedSteps;
            skippedRuns += functionalDailyLifeScenario.SkippedSteps;
            Debug.Log($"[FunctionalDailyLifeOcclusionRobustness] "
                    + $"VARIANT {variant - 6}/3 COMPLETE "
                    + $"success={functionalDailyLifeScenario.CompletedSteps} "
                    + $"skip={functionalDailyLifeScenario.SkippedSteps}");
        }

        Debug.Log($"[FunctionalDailyLifeOcclusionRobustness] RUNNER COMPLETE "
                + $"success={successRuns} skip={skippedRuns}");
    }

    IEnumerator RunFunctionalDailyLifeErgonomicsRobustnessExp()
    {
        UseVirtualDay = true;
        CurrentVirtualDay = 1;
        if (userMom != null) userMom.gameObject.SetActive(true);
        if (userDad != null) userDad.gameObject.SetActive(false);

        if (functionalDailyLifeScenario == null)
        {
            skippedRuns += 135;
            Debug.LogError(
                "[FunctionalDailyLifeErgonomicsRobustness] Scenario is missing. "
              + "Rebuild FunctionalHome_V2.");
            yield break;
        }

        functionalDailyLifeScenario.runner = this;
        functionalDailyLifeScenario.user = userMom;
        functionalDailyLifeScenario.cameraManager = cameraManager;

        for (int variant = 10; variant <= 12; variant++)
        {
            Debug.Log($"[FunctionalDailyLifeErgonomicsRobustness] "
                    + $"VARIANT {variant - 9}/3 START profile={variant}");
            yield return StartCoroutine(functionalDailyLifeScenario.Run(variant));
            successRuns += functionalDailyLifeScenario.CompletedSteps;
            skippedRuns += functionalDailyLifeScenario.SkippedSteps;
            Debug.Log($"[FunctionalDailyLifeErgonomicsRobustness] "
                    + $"VARIANT {variant - 9}/3 COMPLETE "
                    + $"success={functionalDailyLifeScenario.CompletedSteps} "
                    + $"skip={functionalDailyLifeScenario.SkippedSteps}");
        }

        Debug.Log($"[FunctionalDailyLifeErgonomicsRobustness] RUNNER COMPLETE "
                + $"success={successRuns} skip={skippedRuns}");
    }

    IEnumerator RunFunctionalFridgeDoorRobustnessExp()
    {
        UseVirtualDay = true;
        CurrentVirtualDay = 1;
        if (userMom != null) userMom.gameObject.SetActive(true);
        if (userDad != null) userDad.gameObject.SetActive(false);

        if (userMom == null || userMom.fridgeDoor == null ||
            functionalOpenFridgeSpot == null ||
            functionalFridgePickupSpot == null ||
            functionalBottleObject == null)
        {
            skippedRuns += 9;
            Debug.LogError(
                "[FunctionalFridgeDoorRobustness] Missing user, door, spot, or bottle. "
              + "Rebuild FunctionalHome_V2.");
            yield break;
        }

        float originalOpenAngle = userMom.fridgeOpenAngle;
        bool originalAutomaticCapture = cameraManager == null
            || cameraManager.automaticCaptureEnabled;
        if (cameraManager != null) cameraManager.automaticCaptureEnabled = false;
        float[] targetAngles = { -60f, -75f, -90f };
        string[] variantNames = { "door_60deg", "door_75deg", "door_90deg" };

        for (int i = 0; i < targetAngles.Length; i++)
        {
            CurrentFridgeTestVariant = i + 1;
            CurrentFridgeTestVariantName = variantNames[i];
            CurrentFridgeTestRunId = DateTime.UtcNow.ToString("yyyyMMdd-HHmmssfff")
                + $"-fridge-v{i + 1}";
            userMom.fridgeOpenAngle = targetAngles[i];
            SetFunctionalProps(true);
            yield return StartCoroutine(userMom.SetFridgeDoorOpen(false));

            int successBefore = successRuns;
            int skippedBefore = skippedRuns;
            Debug.Log($"[FunctionalFridgeDoorRobustness] "
                    + $"VARIANT {i + 1}/3 START "
                    + $"id={CurrentFridgeTestRunId} "
                    + $"targetAngle={targetAngles[i]:F1}");

            yield return StartCoroutine(RunFunctionalAction(
                userMom, "OpeningFridge", "Opening",
                functionalOpenFridgeSpot, 7.0f + i, true));
            float openingClearance = userMom.LastFridgeDoorMinimumClearance;
            float openingAchievedAngle = userMom.CurrentFridgeDoorAngle;
            bool openingBlocked = userMom.LastFridgeDoorBlocked;

            yield return StartCoroutine(RunFunctionalAction(
                userMom, "TakingBottleFromFridge", "PickingUp",
                functionalFridgePickupSpot, 7.1f + i,
                propMotion: FunctionalPropMotion.PickUpBottle));
            Transform closeSpot = ConfigureFridgeClosingSpot(userMom);
            yield return StartCoroutine(RunFunctionalAction(
                userMom, "ClosingFridge", "Opening",
                closeSpot, 7.2f + i, false, true));

            RestoreFunctionalBottlePose();
            SetFunctionalProps(false);
            Debug.Log($"[FunctionalFridgeDoorRobustness] "
                    + $"VARIANT {i + 1}/3 COMPLETE "
                    + $"success={successRuns - successBefore} "
                    + $"skip={skippedRuns - skippedBefore} "
                    + $"openingAngle={openingAchievedAngle:F1} "
                    + $"minimumClearance={openingClearance:F3}m "
                    + $"blocked={openingBlocked}");
        }

        userMom.fridgeOpenAngle = originalOpenAngle;
        if (cameraManager != null)
            cameraManager.automaticCaptureEnabled = originalAutomaticCapture;
        CurrentFridgeTestVariant = 0;
        CurrentFridgeTestVariantName = "none";
        Debug.Log($"[FunctionalFridgeDoorRobustness] RUNNER COMPLETE "
                + $"success={successRuns} skip={skippedRuns}");
    }

    IEnumerator RunElderCareBehaviorLogExp(bool normalTraining)
    {
        UseVirtualDay = true;
        successRuns = skippedRuns = 0;
        _elderCareModeName = normalTraining
            ? "normal_days_1_to_5"
            : "anomaly_day_6_missing_medicine";
        _elderCareStepCount = normalTraining ? 15 : 14;

        if (functionalRemoteObject == null)
            functionalRemoteObject = GameObject.Find("remote");

        Transform medicineSpot = functionalDiningApproachSpot != null
            ? functionalDiningApproachSpot
            : momSpot_EatDining;
        if (userMom == null || momSpot_LayBed == null ||
            dadSpot_TypingDesk == null || momSpot_WatchSofa == null ||
            medicineSpot == null || functionalRemoteObject == null)
        {
            isRunning = false;
            Debug.LogError("[ElderCare] Required elder, bed, desk, dining, or sofa spot is missing.");
            yield break;
        }

        userMom.gameObject.SetActive(true);
        if (userDad != null) userDad.gameObject.SetActive(false);
        if (cameraManager != null) cameraManager.automaticCaptureEnabled = false;
        if (functionalRemoteObject != null)
        {
            CacheRemotePose();
            RestoreRemotePose();
        }
        if (demoTVScreen != null) demoTVScreen.SetActive(false);

        InitializeElderCareLog();
        ConfigureMultiRoomRuntimeSpots();

        int firstDay = normalTraining ? 1 : 6;
        int lastDay = normalTraining ? 5 : 6;
        for (int day = firstDay; day <= lastDay; day++)
        {
            yield return StartCoroutine(RunElderCareDay(
                day, includeMedicine: normalTraining, medicineSpot: medicineSpot));
        }

        _elderCareStepName = "Complete";
        isRunning = false;
        Debug.Log($"[ElderCare] COMPLETE mode={_elderCareModeName} "
                + $"events={successRuns} log={_elderCareLogPath}");
        if (Application.isBatchMode)
        {
#if UNITY_EDITOR
            UnityEditor.EditorApplication.delayCall += () =>
                UnityEditor.EditorApplication.Exit(0);
#else
            Application.Quit(0);
#endif
        }
    }

    IEnumerator RunElderCareDay(
        int day, bool includeMedicine, Transform medicineSpot)
    {
        CurrentVirtualDay = day;
        _elderCareStep = 0;
        if (demoTVScreen != null) demoTVScreen.SetActive(false);
        if (functionalRemoteObject != null) RestoreRemotePose();

        Debug.Log($"[ElderCare] DAY {day} START medicine="
                + (includeMedicine ? "included" : "skipped"));

        yield return StartCoroutine(userMom.MoveToInteractionSeat(momSpot_LayBed));
        yield return StartCoroutine(ElderCareStep(
            "SleepingInBed", "Laying", 6.5f, "Bedroom", true));
        yield return StartCoroutine(ElderCareStep(
            "WakingUp", "StandUp", 7.0f, "Bedroom"));
        userMom.ExitInteractionSeat();

        yield return StartCoroutine(userMom.MoveToInteractionSpot(
            _multiRoomBedsideSpot, false));
        yield return StartCoroutine(ElderCareStep(
            "MakingBed", "Cleaning", 7.15f, "Bedroom"));

        yield return StartCoroutine(userMom.MoveToInteractionSpot(
            medicineSpot, false));
        if (includeMedicine)
        {
            yield return StartCoroutine(ElderCareStep(
                "TakeMedicine", "Standing", 7.5f, "DiningRoom"));
        }
        else
        {
            Debug.Log("[ElderCare] Expected TakeMedicine was intentionally omitted from day 6.");
        }

        yield return StartCoroutine(userMom.MoveToInteractionSeat(dadSpot_TypingDesk));
        yield return StartCoroutine(ElderCareStep(
            "SittingAtDesk", "Sitting", 9.0f, "Study", true));
        yield return StartCoroutine(ElderCareStep(
            "TypingAtDesk", "Typing", 9.1f, "Study", true));
        yield return StartCoroutine(ElderCareStep(
            "StandingFromDesk", "StandUp", 12.0f, "Study"));
        userMom.ExitInteractionSeat();

        yield return StartCoroutine(userMom.MoveToInteractionSpot(
            _multiRoomRemoteSpot, false));
        yield return StartCoroutine(ElderCareStep(
            "PickingUpRemote", "PickingUp", 18.5f, "LivingRoom"));
        if (demoTVScreen != null) demoTVScreen.SetActive(true);
        yield return StartCoroutine(ElderCareStep(
            "TurningOnTV", "Standing", 18.6f, "LivingRoom"));

        yield return StartCoroutine(userMom.MoveToInteractionSeat(momSpot_WatchSofa));
        yield return StartCoroutine(ElderCareStep(
            "SittingOnSofa", "Sitting", 18.7f, "LivingRoom", true));
        yield return StartCoroutine(ElderCareStep(
            "WatchingTV", "Watching", 19.0f, "LivingRoom", true));
        yield return StartCoroutine(ElderCareStep(
            "StandingFromSofa", "StandUp", 21.0f, "LivingRoom"));
        userMom.ExitInteractionSeat();

        if (demoTVScreen != null) demoTVScreen.SetActive(false);
        yield return StartCoroutine(ElderCareStep(
            "TurningOffTV", "Standing", 21.05f, "LivingRoom"));
        yield return StartCoroutine(userMom.MoveToInteractionSpot(
            _multiRoomRemoteSpot, false));
        yield return StartCoroutine(ElderCareStep(
            "ReturningRemote", "PuttingDown", 21.1f, "LivingRoom"));

        yield return StartCoroutine(userMom.MoveToInteractionSeat(momSpot_LayBed));
        yield return StartCoroutine(ElderCareStep(
            "GoingToBed", "Laying", 22.5f, "Bedroom", true));

        Debug.Log($"[ElderCare] DAY {day} COMPLETE events={_elderCareStep}");
    }

    IEnumerator ElderCareStep(
        string action, string animatorState, float virtualHour,
        string room, bool preservePose = false)
    {
        _elderCareStep++;
        _elderCareStepName = action;
        CurrentVirtualHour = virtualHour;
        currentVirtualHour = virtualHour;
        CurrentTimeSlot = GetSlotName(virtualHour);
        SetUsersVirtualHour(virtualHour);

        userMom.BeginInteractionPose(action, animatorState);
        yield return new WaitForSeconds(elderCareStepHoldDuration);
        AppendElderBehaviorLog(
            CurrentVirtualDay, virtualHour, room, elderActorName, action);

        if (preservePose) userMom.SuspendInteractionCapture();
        else userMom.EndInteractionPose();
        successRuns++;
        Debug.Log($"[ElderCare] Day={CurrentVirtualDay} "
                + $"step={_elderCareStep}/{_elderCareStepCount} action={action}");
    }

    void InitializeElderCareLog()
    {
        _elderCareRunId = DateTime.Now.ToString("yyyyMMdd-HHmmssfff")
            + "-" + _elderCareModeName;
        string directory = Path.GetFullPath(Path.Combine(
            Application.dataPath, "..", "BehaviorLogs", "ElderCare", _elderCareRunId));
        Directory.CreateDirectory(directory);
        _elderCareLogPath = Path.Combine(directory, "behavior_log.jsonl");
        File.WriteAllText(_elderCareLogPath, string.Empty);
        Debug.Log($"[ElderCare] Structured log initialized: {_elderCareLogPath}");
    }

    void AppendElderBehaviorLog(
        int day, float virtualHour, string room, string actor, string action)
    {
        ElderBehaviorLogEntry entry = new ElderBehaviorLogEntry
        {
            day = day,
            time = FormatVirtualTime(virtualHour),
            room = room,
            actor = string.IsNullOrWhiteSpace(actor) ? "Elder" : actor,
            action = action,
        };
        string json = JsonUtility.ToJson(entry);
        File.AppendAllText(_elderCareLogPath, json + Environment.NewLine);
        Debug.Log($"[BehaviorLog] {json}");
    }

    static string FormatVirtualTime(float virtualHour)
    {
        int totalMinutes = Mathf.RoundToInt(virtualHour * 60f);
        int hour = (totalMinutes / 60) % 24;
        int minute = totalMinutes % 60;
        return $"{hour:D2}:{minute:D2}";
    }

    IEnumerator RunFunctionalMultiRoomDailyRoutineExp()
    {
        UseVirtualDay = true;
        CurrentVirtualDay = 1;
        CurrentMultiRoomRunId = DateTime.UtcNow.ToString("yyyyMMdd-HHmmssfff")
            + "-multi-room-v6";
        CurrentMultiRoomStep = 0;
        CurrentMultiRoomStepName = "Preparing";

        if (userMom == null || userDad == null ||
            momSpot_LayBed == null || dadSpot_TypingDesk == null ||
            momSpot_WatchSofa == null || dadSpot_WatchSofa == null ||
            functionalRemoteObject == null)
        {
            skippedRuns += CurrentMultiRoomStepCount;
            Debug.LogError("[MultiRoomV6] Missing user, room spot, or remote. "
                + "Rebuild FunctionalHome_V2 before running V6.");
            yield break;
        }

        userMom.gameObject.SetActive(true);
        userDad.gameObject.SetActive(true);
        CacheRemotePose();
        RestoreRemotePose();
        SetMultiRoomTVState(false);

        bool originalAutomaticCapture = cameraManager == null
            || cameraManager.automaticCaptureEnabled;
        if (cameraManager != null) cameraManager.automaticCaptureEnabled = false;

        ConfigureMultiRoomRuntimeSpots();
        Debug.Log($"[MultiRoomV6] RUN START id={CurrentMultiRoomRunId} "
                + $"steps={CurrentMultiRoomStepCount}");

        // Bedroom morning: the visible sequence begins in bed, then moves to
        // a standing bedside interaction instead of reusing a kitchen action.
        yield return StartCoroutine(userMom.MoveToInteractionSeat(momSpot_LayBed));
        yield return StartCoroutine(CaptureMultiRoomStep(
            userMom, "SleepingInBed", "Laying", 6.5f, true));
        yield return StartCoroutine(CaptureMultiRoomStep(
            userMom, "WakingUp", "StandUp", 6.7f));
        userMom.ExitInteractionSeat();

        yield return StartCoroutine(userMom.MoveToInteractionSpot(
            _multiRoomBedsideSpot, false));
        bool bedReach = userMom.BeginObjectInteractionReach(
            momSpot_LayBed, momSpot_LayBed.position + Vector3.up * 0.55f);
        yield return StartCoroutine(CaptureMultiRoomStep(
            userMom, "MakingBed", "Cleaning", 6.9f));
        if (bedReach) userMom.EndObjectInteractionReach();

        // Desk work uses the authored seated desk position and a distinct
        // sitting -> typing -> standing progression.
        yield return StartCoroutine(userDad.MoveToInteractionSeat(dadSpot_TypingDesk));
        yield return StartCoroutine(CaptureMultiRoomStep(
            userDad, "SittingAtDesk", "Sitting", 8.0f, true));
        yield return StartCoroutine(CaptureMultiRoomStep(
            userDad, "TypingAtDesk", "Typing", 8.2f, true));
        yield return StartCoroutine(CaptureMultiRoomStep(
            userDad, "StandingFromDesk", "StandUp", 9.0f));
        userDad.ExitInteractionSeat();

        // Living room: explicitly move the remote into the hand, toggle the
        // TV picture, let both people sit and watch, then return the remote.
        yield return StartCoroutine(userMom.MoveToInteractionSpot(
            _multiRoomRemoteSpot, false));
        Vector3 remoteTarget = GetObjectHandTarget(
            userMom, functionalRemoteObject.transform);
        bool remoteReach = userMom.BeginObjectInteractionReach(
            functionalRemoteObject.transform, remoteTarget);
        yield return new WaitForSeconds(0.35f);
        AttachRemoteToHand(userMom);
        yield return StartCoroutine(
            userMom.RecordHeldObjectPickup(functionalRemoteObject.name));
        yield return StartCoroutine(CaptureMultiRoomStep(
            userMom, "PickingUpRemote", "PickingUp", 18.5f));
        if (remoteReach) userMom.EndObjectInteractionReach();

        SetMultiRoomTVState(true);
        yield return StartCoroutine(CaptureMultiRoomStep(
            userMom, "TurningOnTV", "Standing", 18.7f));

        yield return StartCoroutine(userMom.MoveToInteractionSeat(momSpot_WatchSofa));
        yield return StartCoroutine(CaptureMultiRoomStep(
            userMom, "SittingOnSofa", "Sitting", 19.0f, true));
        yield return StartCoroutine(CaptureMultiRoomStep(
            userMom, "WatchingTV", "Watching", 19.2f, true));

        yield return StartCoroutine(userDad.MoveToInteractionSeat(dadSpot_WatchSofa));
        yield return StartCoroutine(CaptureMultiRoomStep(
            userDad, "DadSittingOnSofa", "Sitting", 19.3f, true));
        userDad.BeginInteractionPose("WatchingTVTogether", "Watching");
        yield return StartCoroutine(CaptureMultiRoomStep(
            userMom, "WatchingTVTogether", "Watching", 19.5f, true));
        userDad.SuspendInteractionCapture();

        yield return StartCoroutine(CaptureMultiRoomStep(
            userMom, "StandingFromSofa", "StandUp", 20.0f));
        userMom.ExitInteractionSeat();
        SetMultiRoomTVState(false);
        yield return StartCoroutine(CaptureMultiRoomStep(
            userMom, "TurningOffTV", "Standing", 20.1f));

        yield return StartCoroutine(userMom.MoveToInteractionSpot(
            _multiRoomRemoteSpot, false));
        yield return StartCoroutine(ReturnRemoteWithEvidence(userMom, 20.2f));

        yield return StartCoroutine(CaptureMultiRoomStep(
            userDad, "DadStandingFromSofa", "StandUp", 20.3f));
        userDad.ExitInteractionSeat();

        yield return StartCoroutine(userMom.MoveToInteractionSeat(momSpot_LayBed));
        yield return StartCoroutine(CaptureMultiRoomStep(
            userMom, "GoingToBed", "Laying", 23.0f, true));

        if (cameraManager != null)
            cameraManager.automaticCaptureEnabled = originalAutomaticCapture;
        CurrentMultiRoomStepName = "Complete";
        Debug.Log($"[MultiRoomV6] RUNNER COMPLETE success={successRuns} "
                + $"skip={skippedRuns} screenshots=expected-{CurrentMultiRoomStepCount}");
    }

    IEnumerator CaptureMultiRoomStep(
        UserEntity user, string label, string animatorState,
        float virtualHour, bool preservePose = false)
    {
        CurrentMultiRoomStep++;
        CurrentMultiRoomStepName = label;
        CurrentVirtualHour = virtualHour;
        currentVirtualHour = virtualHour;
        CurrentTimeSlot = GetSlotName(virtualHour);
        SetUsersVirtualHour(virtualHour);
        PostVirtualHourFireAndForget(virtualHour);

        if (user == null)
        {
            skippedRuns++;
            Debug.LogError($"[MultiRoomV6] STEP {CurrentMultiRoomStep}/"
                    + $"{CurrentMultiRoomStepCount} {label} missing user");
            yield break;
        }

        Debug.Log($"[MultiRoomV6] STEP {CurrentMultiRoomStep}/"
                + $"{CurrentMultiRoomStepCount} START action={label} "
                + $"user={user.userID} roomTime={virtualHour:F1}");
        user.BeginInteractionPose(label, animatorState);
        yield return new WaitForSeconds(multiRoomActionHoldDuration);
        if (cameraManager != null)
            yield return StartCoroutine(cameraManager.TriggerManualCapture(user, label));

        if (preservePose) user.SuspendInteractionCapture();
        else user.EndInteractionPose();
        successRuns++;
        Debug.Log($"[MultiRoomV6] STEP {CurrentMultiRoomStep}/"
                + $"{CurrentMultiRoomStepCount} COMPLETE action={label} result=PASS");
    }

    IEnumerator ReturnRemoteWithEvidence(UserEntity user, float virtualHour)
    {
        CurrentMultiRoomStep++;
        CurrentMultiRoomStepName = "ReturningRemote";
        CurrentVirtualHour = virtualHour;
        currentVirtualHour = virtualHour;
        CurrentTimeSlot = GetSlotName(virtualHour);
        SetUsersVirtualHour(virtualHour);
        PostVirtualHourFireAndForget(virtualHour);

        Debug.Log($"[MultiRoomV6] STEP {CurrentMultiRoomStep}/"
                + $"{CurrentMultiRoomStepCount} START action=ReturningRemote");
        user.BeginInteractionPose("ReturningRemote", "PuttingDown");
        if (_remotePoseCached && functionalRemoteObject != null)
        {
            Transform remote = functionalRemoteObject.transform;
            Vector3 targetPosition = _remoteOriginalParent != null
                ? _remoteOriginalParent.TransformPoint(_remoteOriginalLocalPosition)
                : _remoteOriginalLocalPosition;
            Quaternion targetRotation = _remoteOriginalParent != null
                ? _remoteOriginalParent.rotation * _remoteOriginalLocalRotation
                : _remoteOriginalLocalRotation;
            remote.SetParent(null, true);
            yield return StartCoroutine(AnimateWorldTransform(
                remote, remote.position, targetPosition,
                remote.rotation, targetRotation, 0.55f));
            RestoreRemotePose();
        }
        yield return StartCoroutine(
            user.RecordHeldObjectPutdown(functionalRemoteObject.name));
        yield return new WaitForSeconds(multiRoomActionHoldDuration * 0.6f);
        if (cameraManager != null)
            yield return StartCoroutine(cameraManager.TriggerManualCapture(
                user, "ReturningRemote"));
        user.EndInteractionPose();
        successRuns++;
        Debug.Log($"[MultiRoomV6] STEP {CurrentMultiRoomStep}/"
                + $"{CurrentMultiRoomStepCount} COMPLETE "
                + "action=ReturningRemote result=PASS");
    }

    void ConfigureMultiRoomRuntimeSpots()
    {
        Vector3 bed = momSpot_LayBed.position;
        Vector3 bedForward = momSpot_LayBed.forward;
        bedForward.y = 0f;
        if (bedForward.sqrMagnitude < 0.001f) bedForward = Vector3.forward;
        Vector3 bedside = bed - bedForward.normalized * 0.85f;
        bedside.y = 0f;
        _multiRoomBedsideSpot = SetRuntimeSpot(
            _multiRoomBedsideSpot, "Runtime_MultiRoom_Bedside", bedside, bed);

        Vector3 remote = functionalRemoteObject.transform.position;
        Vector3 sofa = momSpot_WatchSofa.position;
        Vector3 towardSofa = sofa - remote;
        towardSofa.y = 0f;
        if (towardSofa.sqrMagnitude < 0.001f) towardSofa = Vector3.left;
        Vector3 pickup = remote + towardSofa.normalized * 0.62f;
        pickup.y = 0f;
        _multiRoomRemoteSpot = SetRuntimeSpot(
            _multiRoomRemoteSpot, "Runtime_MultiRoom_Remote", pickup, remote);
        Debug.Log($"[MultiRoomV6] spots bedside={bedside:F3} "
                + $"remotePickup={pickup:F3} remote={remote:F3}");
    }

    static Transform SetRuntimeSpot(
        Transform spot, string name, Vector3 position, Vector3 lookAt)
    {
        if (spot == null) spot = new GameObject(name).transform;
        Vector3 direction = lookAt - position;
        direction.y = 0f;
        spot.SetPositionAndRotation(position,
            direction.sqrMagnitude > 0.001f
                ? Quaternion.LookRotation(direction.normalized)
                : Quaternion.identity);
        return spot;
    }

    void CacheRemotePose()
    {
        if (_remotePoseCached || functionalRemoteObject == null) return;
        Transform remote = functionalRemoteObject.transform;
        _remoteOriginalParent = remote.parent;
        _remoteOriginalLocalPosition = remote.localPosition;
        _remoteOriginalLocalRotation = remote.localRotation;
        _remoteOriginalLocalScale = remote.localScale;
        _remotePoseCached = true;
    }

    void AttachRemoteToHand(UserEntity user)
    {
        if (user == null || functionalRemoteObject == null) return;
        CacheRemotePose();
        Transform hand = user.GetObjectInteractionHandTransform();
        Transform remote = functionalRemoteObject.transform;
        remote.SetParent(hand, false);
        remote.localPosition = new Vector3(0.015f, 0.025f, 0.06f);
        remote.localRotation = Quaternion.Euler(15f, 0f, 90f);
        remote.localScale = _remoteOriginalLocalScale;
        remote.gameObject.SetActive(true);
        Debug.Log($"[MultiRoomV6] Remote attached to {user.userID} hand");
    }

    void RestoreRemotePose()
    {
        if (!_remotePoseCached || functionalRemoteObject == null) return;
        Transform remote = functionalRemoteObject.transform;
        remote.SetParent(_remoteOriginalParent, false);
        remote.localPosition = _remoteOriginalLocalPosition;
        remote.localRotation = _remoteOriginalLocalRotation;
        remote.localScale = _remoteOriginalLocalScale;
        remote.gameObject.SetActive(true);
    }

    void SetMultiRoomTVState(bool isOn)
    {
        if (userMom != null) userMom.SetTVVisualState(isOn);
        if (userDad != null) userDad.SetTVVisualState(isOn);
        if (demoTVScreen != null) demoTVScreen.SetActive(isOn);
        if (virtualCameraBrain != null) virtualCameraBrain.SetTVState(isOn);
        StartCoroutine(SetDeviceState("tv", isOn ? "on" : "off"));
        Debug.Log($"[MultiRoomV6] TV state={(isOn ? "ON" : "OFF")}");
    }

    public void SetFunctionalScenarioTime(float virtualHour)
    {
        CurrentVirtualHour = virtualHour;
        currentVirtualHour = virtualHour;
        CurrentTimeSlot = GetSlotName(virtualHour);
        SetUsersVirtualHour(virtualHour);
        PostVirtualHourFireAndForget(virtualHour);
    }

    void SetFunctionalDiningTime(float virtualHour)
    {
        CurrentVirtualHour = virtualHour;
        currentVirtualHour = virtualHour;
        CurrentTimeSlot = GetSlotName(virtualHour);
        SetUsersVirtualHour(virtualHour);
        PostVirtualHourFireAndForget(virtualHour);
    }

    IEnumerator CaptureFunctionalDiningStep(UserEntity user, string label)
    {
        yield return new WaitForSeconds(functionalDiningHoldDuration);
        if (label == "TakingMealFromCounter" || label == "CarryingMeal" ||
            label == "EatingMeal" || label == "ClearingTable")
            AlignDiningMealSurface();
        if (cameraManager != null)
        {
            if (label == "TakingMealFromCounter" || label == "PuttingDishInSink")
                yield return StartCoroutine(cameraManager.TriggerNamedCapture(
                    user, label, "FunctionalDining_KitchenFront", "Kitchen_Cam2"));
            else if (label == "CarryingMeal")
                yield return StartCoroutine(cameraManager.TriggerNamedCapture(
                    user, label, "FunctionalHome_HandoverClose", "Kitchen_Cam1"));
            else if (label == "PlacingMealOnTable")
                yield return StartCoroutine(cameraManager.TriggerNamedCapture(
                    user, label, "FunctionalHome_HandoverClose", "Kitchen_Cam1"));
            else
                yield return StartCoroutine(cameraManager.TriggerNamedCapture(
                    user, label, "FunctionalDining_TableSide", "FunctionalDining_Overview"));
        }
        successRuns++;
        Debug.Log($"[FunctionalDining] STEP {label} complete");
    }

    void CacheDiningMealPose()
    {
        if (_diningMealPoseCached || functionalDiningMealObject == null) return;
        Transform meal = functionalDiningMealObject.transform;
        _diningMealOriginalParent = meal.parent;
        _diningMealOriginalLocalPosition = meal.localPosition;
        _diningMealOriginalLocalRotation = meal.localRotation;
        _diningMealOriginalLocalScale = meal.localScale;
        _diningMealPoseCached = true;
    }

    void AlignDiningMealSurface()
    {
        if (!_diningMealPoseCached || functionalDiningMealObject == null ||
            !functionalDiningMealObject.activeInHierarchy) return;
        functionalDiningMealObject.transform.rotation = _diningMealSurfaceRotation;
    }

    void SetDiningMealCarryPose(UserEntity user)
    {
        if (!_diningMealPoseCached || functionalDiningMealObject == null || user == null)
            return;
        Transform meal = functionalDiningMealObject.transform;
        meal.gameObject.SetActive(true);
        meal.SetParent(user.transform, true);
        meal.position = user.transform.position + Vector3.up * 1.03f
            + user.transform.forward * 0.30f;
        meal.rotation = _diningMealSurfaceRotation;
        meal.localScale = _diningMealOriginalLocalScale;
        user.BeginTwoHandCarry(meal.position, 0.12f);
    }

    void RestoreDiningMealPose(bool active)
    {
        if (!_diningMealPoseCached || functionalDiningMealObject == null) return;
        Transform meal = functionalDiningMealObject.transform;
        meal.SetParent(_diningMealOriginalParent, false);
        meal.localPosition = _diningMealOriginalLocalPosition;
        meal.localRotation = _diningMealOriginalLocalRotation;
        meal.localScale = _diningMealOriginalLocalScale;
        functionalDiningMealObject.SetActive(active);
    }

    IEnumerator AttachDiningMealToHand(float duration)
    {
        if (!_diningMealPoseCached || functionalDiningMealObject == null) yield break;
        Transform meal = functionalDiningMealObject.transform;
        meal.SetParent(null, true);
        Vector3 startPosition = meal.position;
        Quaternion startRotation = meal.rotation;
        Vector3 targetPosition = _diningMealOriginalParent.TransformPoint(
            _diningMealOriginalLocalPosition);
        Quaternion targetRotation = _diningMealSurfaceRotation;
        yield return StartCoroutine(AnimateWorldTransform(
            meal, startPosition, targetPosition, startRotation, targetRotation, duration));
        meal.SetParent(_diningMealOriginalParent, true);
        meal.position = targetPosition;
        meal.rotation = _diningMealSurfaceRotation;
        meal.localScale = _diningMealOriginalLocalScale;
        meal.gameObject.SetActive(true);
    }

    IEnumerator AnimateDiningMealToSpot(Transform spot, float duration)
    {
        if (functionalDiningMealObject == null || spot == null) yield break;
        Transform meal = functionalDiningMealObject.transform;
        meal.gameObject.SetActive(true);
        meal.SetParent(null, true);
        Vector3 startPosition = meal.position;
        Quaternion startRotation = meal.rotation;
        yield return StartCoroutine(AnimateWorldTransform(
            meal, startPosition, spot.position, startRotation,
            _diningMealSurfaceRotation, duration));
        meal.SetParent(spot, true);
        meal.localPosition = Vector3.zero;
        meal.rotation = _diningMealSurfaceRotation;
    }

    IEnumerator AnimateWorldTransform(
        Transform target, Vector3 startPosition, Vector3 endPosition,
        Quaternion startRotation, Quaternion endRotation, float duration)
    {
        float elapsed = 0f;
        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / Mathf.Max(0.01f, duration));
            float smooth = t * t * (3f - 2f * t);
            target.position = Vector3.Lerp(startPosition, endPosition, smooth);
            target.rotation = Quaternion.Slerp(startRotation, endRotation, smooth);
            yield return null;
        }
        target.position = endPosition;
        target.rotation = endRotation;
    }

    void SetFunctionalProps(bool active)
    {
        CacheFunctionalBottlePose();
        if (!active) RestoreFunctionalBottlePose();
        if (functionalCupObject != null) functionalCupObject.SetActive(active);
        if (functionalBottleObject != null) functionalBottleObject.SetActive(active);
    }

    void CacheFunctionalBottlePose()
    {
        if (_functionalBottlePoseCached || functionalBottleObject == null) return;
        Transform bottle = functionalBottleObject.transform;
        _functionalBottleOriginalParent = bottle.parent;
        _functionalBottleOriginalPosition = bottle.localPosition;
        _functionalBottleOriginalRotation = bottle.localRotation;
        _functionalBottleOriginalScale = bottle.localScale;
        _functionalBottlePoseCached = true;
    }

    void AttachFunctionalBottleToHand(UserEntity user)
    {
        if (functionalBottleObject == null || user == null) return;
        CacheFunctionalBottlePose();
        Transform hand = user.GetObjectInteractionHandTransform();
        functionalBottleObject.transform.SetParent(hand, true);
        functionalBottleObject.transform.position =
            hand.TransformPoint(new Vector3(0.015f, 0.035f, 0.055f));
        functionalBottleObject.transform.rotation = Quaternion.identity;
        Debug.Log($"[FunctionalHome] Bottle attached to {user.userID} hand");
    }

    IEnumerator AnimateFunctionalBottleRotation(
        Quaternion from, Quaternion to, float duration)
    {
        if (functionalBottleObject == null) yield break;
        float elapsed = 0f;
        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / duration);
            float smooth = t * t * (3f - 2f * t);
            functionalBottleObject.transform.localRotation =
                Quaternion.Slerp(from, to, smooth);
            yield return null;
        }
        functionalBottleObject.transform.localRotation = to;
    }

    void ConfigureFunctionalWaterStream()
    {
        if (functionalWaterStreamObject == null) return;
        Renderer renderer = functionalWaterStreamObject.GetComponent<Renderer>();
        if (renderer != null)
        {
            Shader shader = Shader.Find("Unlit/Color");
            if (shader == null) shader = Shader.Find("Standard");
            if (shader != null)
            {
                Material material = new Material(shader);
                material.color = new Color(0.18f, 0.65f, 1f, 0.82f);
                renderer.material = material;
            }
        }
        functionalWaterStreamObject.SetActive(false);
    }

    void SetFunctionalWaterStreamVisible(bool visible)
    {
        if (functionalWaterStreamObject == null) return;
        if (!visible || functionalBottleObject == null || functionalCupObject == null)
        {
            functionalWaterStreamObject.SetActive(false);
            return;
        }

        Bounds bottleBounds = CombinedRendererBounds(
            functionalBottleObject, functionalBottleObject.transform.position);
        Bounds cupBounds = CombinedRendererBounds(
            functionalCupObject, functionalCupObject.transform.position);
        Vector3 cupTop = new Vector3(
            cupBounds.center.x, cupBounds.max.y - 0.01f, cupBounds.center.z);
        Vector3 bottleExit = bottleBounds.ClosestPoint(cupTop);
        Vector3 streamVector = cupTop - bottleExit;
        float streamLength = streamVector.magnitude;
        Transform stream = functionalWaterStreamObject.transform;
        stream.position = (bottleExit + cupTop) * 0.5f;
        stream.rotation = streamLength > 0.001f
            ? Quaternion.FromToRotation(Vector3.up, streamVector.normalized)
            : Quaternion.identity;
        stream.localScale = new Vector3(0.018f, streamLength * 0.5f, 0.018f);
        functionalWaterStreamObject.SetActive(true);
        Debug.Log($"[WaterStream] visible start={bottleExit:F3} "
                + $"end={cupTop:F3} length={streamLength:F3}m mesh=cylinder");
    }

    static Bounds CombinedRendererBounds(GameObject root, Vector3 fallback)
    {
        Renderer[] renderers = root != null
            ? root.GetComponentsInChildren<Renderer>(true)
            : Array.Empty<Renderer>();
        Renderer first = null;
        foreach (Renderer renderer in renderers)
        {
            if (renderer == null || renderer is LineRenderer) continue;
            first = renderer;
            break;
        }
        if (first == null) return new Bounds(fallback, Vector3.one * 0.05f);

        Bounds bounds = first.bounds;
        foreach (Renderer renderer in renderers)
        {
            if (renderer == null || renderer == first || renderer is LineRenderer)
                continue;
            bounds.Encapsulate(renderer.bounds);
        }
        return bounds;
    }

    void RestoreFunctionalBottlePose()
    {
        if (!_functionalBottlePoseCached || functionalBottleObject == null) return;
        Transform bottle = functionalBottleObject.transform;
        bottle.SetParent(_functionalBottleOriginalParent, false);
        bottle.localPosition = _functionalBottleOriginalPosition;
        bottle.localRotation = _functionalBottleOriginalRotation;
        bottle.localScale = _functionalBottleOriginalScale;
    }

    IEnumerator RunHandoverObservationExp()
    {
        UseVirtualDay = true;
        if (userMom == null || userDad == null)
        {
            Debug.LogError("[Handover] User_Mom or User_Dad is not assigned.");
            skippedRuns++;
            yield break;
        }

        userMom.gameObject.SetActive(true);
        userDad.gameObject.SetActive(true);

        for (int day = 0; day < WeekPattern.Length; day++)
        {
            CurrentVirtualDay = day + 1;
            for (int trial = 0; trial < handoverTrialsPerDay; trial++)
            {
                float hour = handoverVirtualHour + trial * 0.25f;
                bool momGives = ((day + trial) % 2) == 0;
                yield return StartCoroutine(RunHandoverTrial(day + 1, trial + 1, hour, momGives));
                if (_lastHandoverSucceeded) successRuns += 2;
                else skippedRuns += 2;
                yield return new WaitForSeconds(WAIT_BETWEEN_EPISODES);
            }
            Debug.Log($"[Handover] Day {day+1}/{WeekPattern.Length} "
                    + $"success={successRuns} skip={skippedRuns}");
        }
    }

    IEnumerator RunHandoverTrial(int day, int trial, float hour, bool momGives,
        bool receiverDrinksAfter = false, string interactionPrefix = "handover",
        Transform giverSpotOverride = null, Transform receiverSpotOverride = null,
        string objectIdPrefix = "cup")
    {
        _lastHandoverSucceeded = false;
        UserEntity giver    = momGives ? userMom : userDad;
        UserEntity receiver = momGives ? userDad : userMom;
        Transform giverSpot = giverSpotOverride != null
            ? giverSpotOverride
            : (momGives ? momSpot_DrinkKitchen : dadSpot_EatDining);
        Transform receiverSpot = receiverSpotOverride != null
            ? receiverSpotOverride
            : (momGives ? dadSpot_EatDining : momSpot_DrinkKitchen);

        if (giverSpot == null || receiverSpot == null)
        {
            Debug.LogError("[Handover] Required interaction spots are not assigned.");
            yield break;
        }

        CurrentVirtualDay  = day;
        CurrentVirtualHour = hour;
        currentVirtualHour = hour;
        CurrentTimeSlot    = GetSlotName(hour);
        SetUsersVirtualHour(hour);
        PostVirtualHourFireAndForget(hour);
        yield return StartCoroutine(SetDeviceState("tv", "off"));
        if (virtualCameraBrain != null) virtualCameraBrain.SetTVState(false);

        string interactionId = $"{interactionPrefix}-d{day}-t{trial}";
        string objectId = $"{objectIdPrefix}-{interactionId}";
        _handoverStatus = $"{interactionId}: preparing {objectId}";
        giver.SetInteractionContext(
            interactionId, "approach", "HandOverObject", receiver);
        receiver.SetInteractionContext(
            interactionId, "approach", "HandOverObject", giver);

        // Pick up the real tracked object before approaching the partner.
        // This keeps the integrated scenario continuous instead of making the
        // bottle appear only when both people are already standing together.
        if (giver.drinkingPickupSpot != null)
            yield return StartCoroutine(
                giver.MoveToInteractionSpot(giver.drinkingPickupSpot, false));
        giver.SetInteractionPhase("pickup");
        giver.BeginInteractionPose("PickingUp", "PickingUp");
        yield return new WaitForSeconds(0.30f);
        yield return StartCoroutine(giver.BeginHandoverObject("Drinking", objectId));
        if (!giver.HasHandoverObject)
        {
            Debug.LogError("[Handover] Pickup failed; tracked object was not created.");
            yield return StartCoroutine(RecoverHandoverTrial(
                giver, receiver, interactionId, "pickup_failed"));
            yield break;
        }
        if (cameraManager != null)
            yield return StartCoroutine(
                cameraManager.TriggerManualCapture(giver, "PickingUp"));
        giver.EndInteractionPose();

        Vector3 preferredCenter = (giverSpot.position + receiverSpot.position) * 0.5f;
        Vector3 giverPosition;
        Vector3 receiverPosition;
        bool obstructionFree = TryFindClearHandoverPair(
            preferredCenter, giver, receiver,
            out giverPosition, out receiverPosition);
        if (!obstructionFree)
        {
            Debug.LogError("[HandoverQuality] FAIL no clear ergonomic handover space found.");
            _handoverStatus = "QUALITY FAILED: no clear handover space";
            yield return StartCoroutine(RecoverHandoverTrial(
                giver, receiver, interactionId, "no_clear_space"));
            yield break;
        }

        Vector3 pairDirection = (receiverPosition - giverPosition).normalized;
        Coroutine giverMove = StartCoroutine(
            giver.MoveToInteractionPoint(giverPosition, pairDirection));
        Coroutine receiverMove = StartCoroutine(
            receiver.MoveToInteractionPoint(receiverPosition, -pairDirection));
        yield return giverMove;
        yield return receiverMove;

        // Facing is used for believable body mechanics, but the backend's
        // transfer definition still depends on ownership change, not facing.
        giver.FaceInteractionPartner();
        receiver.FaceInteractionPartner();
        if (!giver.SelectHandoverHandForCurrentObject() ||
            !receiver.SelectHandoverHandForActivity("Drinking"))
        {
            Debug.LogError("[HandoverQuality] FAIL missing humanoid hand or grip template.");
            _handoverStatus = "QUALITY FAILED: hand rig/template missing";
            yield return StartCoroutine(RecoverHandoverTrial(
                giver, receiver, interactionId, "hand_rig_or_template_missing"));
            yield break;
        }
        giver.MakeCurrentHandoverObjectUpright();
        giver.EnsureCurrentHandoverObjectVisible();
        yield return new WaitForSeconds(0.35f);

        giver.SetInteractionPhase("reach");
        receiver.SetInteractionPhase("reach");
        // A neutral standing base keeps the shoulders and spine stable; the
        // hand and elbow IK provide the actual give/receive motion.
        giver.BeginInteractionPose("GivingObject", "Standing");
        receiver.BeginInteractionPose("ReceivingObject", "Standing");

        Vector3 rootDirection = receiver.transform.position - giver.transform.position;
        rootDirection.y = 0f;
        rootDirection.Normalize();
        Vector3 contactPoint = (giver.transform.position + receiver.transform.position) * 0.5f;
        contactPoint.y = (giver.transform.position.y + receiver.transform.position.y) * 0.5f
                       + Mathf.Max(1.12f,
                           Mathf.Max(giver.handoverContactHeight, receiver.handoverContactHeight));
        Vector3 giverHandTarget = contactPoint - rootDirection * 0.07f;
        Vector3 receiverHandTarget = contactPoint + rootDirection * 0.07f;
        giver.BeginHandoverReach(giverHandTarget);
        receiver.BeginHandoverReach(receiverHandTarget);
        yield return new WaitForSeconds(handoverReachDuration);
        giver.AlignCurrentHandoverObjectCenter(contactPoint + Vector3.up * 0.05f);

        string qualityReason;
        if (!giver.EvaluateHandoverQuality(receiver, obstructionFree, out qualityReason))
        {
            float handsDistance = giver.InteractionHandsDistance();
            Debug.LogError($"[HandoverQuality] FAIL reason={qualityReason} "
                         + $"hands={handsDistance:F3}m partner={giver.InteractionPartnerDistance():F3}m");
            _handoverStatus = $"QUALITY FAILED: {qualityReason}";
            yield return StartCoroutine(RecoverHandoverTrial(
                giver, receiver, interactionId, qualityReason));
            yield break;
        }
        Debug.Log($"[HandoverQuality] PASS hands={giver.InteractionHandsDistance():F3}m "
                + $"partner={giver.InteractionPartnerDistance():F3}m supported=true clear=true");

        giver.SetInteractionPhase("contact");
        receiver.SetInteractionPhase("contact");
        yield return StartCoroutine(
            giver.TransferHandoverObjectTo(
                receiver, "Drinking",
                () =>
                {
                    StartCoroutine(CaptureHandoverCloseups(
                        giver, receiver, contactPoint,
                        interactionId + "-contact"));
                }));
        receiver.AlignCurrentHandoverObjectCenter(contactPoint + Vector3.up * 0.05f);
        giver.SetInteractionPhase("post_transfer");
        receiver.SetInteractionPhase("post_transfer");
        _lastHandoverSucceeded = receiver.objectTransferSucceeded;
        _handoverStatus = _lastHandoverSucceeded
            ? $"HandOverObject = TRUE: {objectId}  {giver.userID} -> {receiver.userID}"
            : $"TRANSFER FAILED: {objectId}";

        if (_lastHandoverSucceeded)
        {
            string captureDir = Path.GetFullPath(Path.Combine(
                Application.dataPath, "..", "HandoverCaptures"));
            Directory.CreateDirectory(captureDir);
            string capturePath = Path.Combine(
                captureDir, $"{interactionId}-{DateTime.Now:yyyyMMdd-HHmmss}.png");
            ScreenCapture.CaptureScreenshot(capturePath);
            Debug.Log($"[Handover] Screenshot queued: {capturePath}");
            yield return StartCoroutine(CaptureHandoverCloseups(
                giver, receiver, contactPoint,
                interactionId + "-verified"));
        }

        // Capture after the ownership change so the payload contains verified
        // before/after owners. Facing direction is recorded but is not required.
        yield return new WaitForSeconds(0.5f);
        if (cameraManager != null)
        {
            yield return StartCoroutine(
                cameraManager.TriggerManualCapture(giver, "GivingObject"));
            yield return StartCoroutine(
                cameraManager.TriggerManualCapture(receiver, "ReceivingObject"));
        }
        yield return new WaitForSeconds(Mathf.Max(0.5f, handoverPoseDuration));

        giver.EndHandoverReach();
        receiver.EndHandoverReach();
        yield return new WaitForSeconds(handoverReleaseDuration);
        giver.EndInteractionPose();
        receiver.EndInteractionPose();

        if (_lastHandoverSucceeded && receiverDrinksAfter)
        {
            // The joint interaction is complete.  The receiver now continues
            // with the same tracked object.  Keep only the receiver's context
            // so the backend can distinguish drink from the final putdown.
            giver.ClearInteractionContext();

            receiver.SetInteractionPhase("drink");
            receiver.BeginInteractionPose("Drinking", "Drinking");
            yield return new WaitForSeconds(0.55f);
            if (cameraManager != null)
                yield return StartCoroutine(
                    cameraManager.TriggerManualCapture(receiver, "Drinking"));
            yield return new WaitForSeconds(
                Mathf.Max(0.2f, receiver.drinkDuration - 0.55f));
            receiver.EndInteractionPose();

            if (receiver.drinkingPutdownSpot != null)
                yield return StartCoroutine(receiver.MoveToInteractionSpot(
                    receiver.drinkingPutdownSpot, false));
            // Reassert the tracked interaction after navigation.  This keeps
            // the same object/owner evidence attached to the putdown capture
            // even if another state transition touched the activity context.
            receiver.SetVerifiedTransferContext(
                interactionId, "putdown", "HandOverObject", giver,
                objectId, giver.userID, receiver.userID);
            receiver.BeginInteractionPose("PuttingDown", "PuttingDown");
            Transform sinkTarget = functionalDiningSinkSurfaceSpot != null
                ? functionalDiningSinkSurfaceSpot
                : receiver.drinkingPutdownSpot;
            Vector3 sinkObjectCenter = sinkTarget != null
                ? sinkTarget.position + Vector3.up * 0.08f
                : receiver.transform.position + receiver.transform.forward * 0.45f
                    + Vector3.up * 0.82f;
            receiver.BeginHandoverReach(sinkObjectCenter);
            yield return new WaitForSeconds(0.55f);
            float handToSink = Vector3.Distance(
                receiver.GetHandoverHandTransform().position, sinkObjectCenter);
            bool sinkContact = receiver.PlaceCurrentHandoverObjectAt(sinkObjectCenter);
            Debug.Log($"[SinkPutdown] user={receiver.userID} "
                    + $"handDistance={handToSink:F3}m placed={sinkContact}");
            // Commit the real putdown event at the photographed moment while
            // keeping the object visible through the authored release pose.
            yield return StartCoroutine(receiver.RecordHandoverPutdownEvent());
            if (cameraManager != null)
                yield return StartCoroutine(
                    cameraManager.TriggerManualCapture(receiver, "PuttingDown"));
            receiver.EndHandoverReach();
            yield return new WaitForSeconds(0.25f);
            yield return StartCoroutine(receiver.EndHandoverObject(false));
            yield return new WaitForSeconds(0.25f);
            receiver.EndInteractionPose();
        }
        else
        {
            yield return StartCoroutine(receiver.EndHandoverObject());
        }

        Coroutine giverReturn = StartCoroutine(giver.ReturnToStanding());
        Coroutine receiverReturn = StartCoroutine(receiver.ReturnToStanding());
        yield return giverReturn;
        yield return receiverReturn;

        giver.ClearInteractionContext();
        receiver.ClearInteractionContext();
        Debug.Log($"[Handover] Complete id={interactionId} "
                + $"giver={giver.userID} receiver={receiver.userID} "
                + $"object={objectId} success={_lastHandoverSucceeded}");
    }

    IEnumerator RecoverHandoverTrial(UserEntity giver, UserEntity receiver,
        string interactionId, string reason)
    {
        _lastHandoverSucceeded = false;
        giver.EndHandoverReach();
        receiver.EndHandoverReach();
        giver.EndInteractionPose();
        receiver.EndInteractionPose();
        yield return StartCoroutine(giver.EndHandoverObject());
        yield return StartCoroutine(receiver.EndHandoverObject());

        Coroutine giverReturn = StartCoroutine(giver.ReturnToStanding());
        Coroutine receiverReturn = StartCoroutine(receiver.ReturnToStanding());
        yield return giverReturn;
        yield return receiverReturn;
        giver.ClearInteractionContext();
        receiver.ClearInteractionContext();
        Debug.LogWarning($"[HandoverRecovery] id={interactionId} reason={reason}; "
                       + "users and object restored, schedule may continue");
    }

    bool TryFindClearHandoverPair(Vector3 preferredCenter,
        UserEntity giver, UserEntity receiver,
        out Vector3 giverPosition, out Vector3 receiverPosition)
    {
        float halfDistance = Mathf.Clamp(handoverPersonDistance, 0.72f, 1.05f) * 0.5f;
        float[] centerRadii = { 0f, 0.8f, 1.5f, 2.2f, 3.0f };
        for (int ring = 0; ring < centerRadii.Length; ring++)
        {
            int centerSteps = ring == 0 ? 1 : 12;
            for (int c = 0; c < centerSteps; c++)
            {
                float centerAngle = c * 360f / centerSteps;
                Vector3 offset = Quaternion.Euler(0f, centerAngle, 0f) *
                    Vector3.forward * centerRadii[ring];
                Vector3 center = preferredCenter + offset;
                for (int d = 0; d < 12; d++)
                {
                    Vector3 direction = Quaternion.Euler(0f, d * 30f, 0f) * Vector3.forward;
                    Vector3 rawGiver = center - direction * halfDistance;
                    Vector3 rawReceiver = center + direction * halfDistance;
                    NavMeshHit giverHit;
                    NavMeshHit receiverHit;
                    if (!NavMesh.SamplePosition(rawGiver, out giverHit, 0.35f, NavMesh.AllAreas) ||
                        !NavMesh.SamplePosition(rawReceiver, out receiverHit, 0.35f, NavMesh.AllAreas))
                        continue;

                    float actualDistance = Vector3.Distance(giverHit.position, receiverHit.position);
                    if (actualDistance < 0.68f || actualDistance > 1.20f)
                        continue;
                    NavMeshHit blocked;
                    if (NavMesh.Raycast(giverHit.position, receiverHit.position,
                        out blocked, NavMesh.AllAreas))
                        continue;
                    if (!IsHumanCapsuleClear(giverHit.position, giver, receiver) ||
                        !IsHumanCapsuleClear(receiverHit.position, giver, receiver) ||
                        !IsExchangeCorridorClear(giverHit.position, receiverHit.position,
                            giver, receiver))
                        continue;

                    giverPosition = giverHit.position;
                    receiverPosition = receiverHit.position;
                    Debug.Log($"[HandoverPlacement] clear pair center={center} "
                            + $"distance={actualDistance:F3}m");
                    return true;
                }
            }
        }
        giverPosition = Vector3.zero;
        receiverPosition = Vector3.zero;
        return false;
    }

    bool IsHumanCapsuleClear(Vector3 position, UserEntity giver, UserEntity receiver)
    {
        Vector3 bottom = position + Vector3.up * 0.38f;
        Vector3 top = position + Vector3.up * 1.55f;
        Collider[] overlaps = Physics.OverlapCapsule(
            bottom, top, Mathf.Max(0.50f, handoverClearanceRadius),
            ~0, QueryTriggerInteraction.Ignore);
        foreach (Collider collider in overlaps)
        {
            if (!ShouldIgnoreHandoverCollider(collider, giver, receiver))
                return false;
        }
        return true;
    }

    bool IsExchangeCorridorClear(Vector3 start, Vector3 end,
        UserEntity giver, UserEntity receiver)
    {
        Vector3 origin = start + Vector3.up * 1.02f;
        Vector3 destination = end + Vector3.up * 1.02f;
        Vector3 direction = destination - origin;
        float distance = direction.magnitude;
        if (distance < 0.01f) return false;
        RaycastHit[] hits = Physics.SphereCastAll(
            origin, Mathf.Max(0.24f, handoverClearanceRadius),
            direction.normalized, distance,
            ~0, QueryTriggerInteraction.Ignore);
        foreach (RaycastHit hit in hits)
        {
            if (!ShouldIgnoreHandoverCollider(hit.collider, giver, receiver))
                return false;
        }
        return true;
    }

    bool ShouldIgnoreHandoverCollider(Collider collider,
        UserEntity giver, UserEntity receiver)
    {
        if (collider == null || collider.isTrigger) return true;
        Transform t = collider.transform;
        if (giver != null && (t == giver.transform || t.IsChildOf(giver.transform)))
            return true;
        if (receiver != null && (t == receiver.transform || t.IsChildOf(receiver.transform)))
            return true;
        return false;
    }

    IEnumerator CaptureHandoverCloseups(
        UserEntity giver, UserEntity receiver, Vector3 contactPoint,
        string interactionId)
    {
        string captureDir = Path.GetFullPath(Path.Combine(
            Application.dataPath, "..", "HandoverCaptures"));
        Directory.CreateDirectory(captureDir);

        Vector3 pairDirection = receiver.transform.position - giver.transform.position;
        pairDirection.y = 0f;
        if (pairDirection.sqrMagnitude < 0.001f)
            pairDirection = giver.transform.right;
        pairDirection.Normalize();
        Vector3 side = Vector3.Cross(Vector3.up, pairDirection).normalized;
        Vector3 focusPoint = contactPoint;
        Vector3 trackedObjectCenter;
        if (giver.TryGetCurrentHandoverFocus(out trackedObjectCenter) ||
            receiver.TryGetCurrentHandoverFocus(out trackedObjectCenter))
            focusPoint = trackedObjectCenter;
        Vector3 center = (giver.GetAimPosition() + receiver.GetAimPosition()) * 0.5f;
        center = Vector3.Lerp(center, focusPoint, 0.60f);

        GameObject cameraObject = new GameObject("HandoverEvidenceCamera");
        Camera evidenceCamera = cameraObject.AddComponent<Camera>();
        evidenceCamera.enabled = false;
        evidenceCamera.clearFlags = CameraClearFlags.Skybox;
        evidenceCamera.backgroundColor = new Color(0.56f, 0.72f, 0.88f);
        evidenceCamera.cullingMask = ~0;
        evidenceCamera.useOcclusionCulling = false;
        evidenceCamera.allowHDR = false;
        evidenceCamera.allowMSAA = false;
        evidenceCamera.fieldOfView = 38f;
        evidenceCamera.nearClipPlane = 0.05f;
        evidenceCamera.farClipPlane = 50f;

        const int width = 960;
        const int height = 540;
        // Keep only the scene-tested unobstructed side.  A single complete
        // view is preferable to saving a second frame with a chair occluding
        // the hands and object.
        for (int i = 0; i < 1; i++)
        {
            // Elevated side view: both hands remain between the two bodies,
            // while chair backs stay below the handover contact area.
            Vector3 preferredView = side;
            cameraObject.transform.position = FindClearEvidenceCameraPosition(
                center, focusPoint, preferredView, giver, receiver);
            cameraObject.transform.LookAt(focusPoint);

            RenderTexture rt = new RenderTexture(width, height, 24);
            evidenceCamera.targetTexture = rt;
            evidenceCamera.Render();
            RenderTexture.active = rt;
            Texture2D image = new Texture2D(
                width, height, TextureFormat.RGB24, false);
            image.ReadPixels(new Rect(0, 0, width, height), 0, 0);
            image.Apply();
            RenderTexture.active = null;
            evidenceCamera.targetTexture = null;

            string path = Path.Combine(
                captureDir,
                $"{interactionId}-closeup-{(i == 0 ? "a" : "b")}-"
              + $"{DateTime.Now:yyyyMMdd-HHmmss}.png");
            File.WriteAllBytes(path, image.EncodeToPNG());
            Debug.Log($"[Handover] Close-up screenshot saved: {path}");

            rt.Release();
            Destroy(rt);
            Destroy(image);
            yield return null;
        }
        Destroy(cameraObject);
    }

    Vector3 FindClearEvidenceCameraPosition(Vector3 center, Vector3 contactPoint,
        Vector3 preferredDirection, UserEntity giver, UserEntity receiver)
    {
        float[] angleOffsets = { 0f, 25f, -25f, 50f, -50f, 75f, -75f, 100f, -100f };
        foreach (float angle in angleOffsets)
        {
            Vector3 direction = Quaternion.Euler(0f, angle, 0f) * preferredDirection;
            Vector3 candidate = center + direction.normalized * 2.55f + Vector3.up * 1.05f;
            if (IsEvidenceViewClear(candidate, contactPoint, giver, receiver))
                return candidate;
        }
        return center + preferredDirection.normalized * 2.55f + Vector3.up * 1.35f;
    }

    bool IsEvidenceViewClear(Vector3 cameraPosition, Vector3 target,
        UserEntity giver, UserEntity receiver)
    {
        Vector3 direction = target - cameraPosition;
        float distance = direction.magnitude;
        if (distance < 0.1f) return false;
        RaycastHit[] hits = Physics.SphereCastAll(
            cameraPosition, 0.10f, direction.normalized,
            Mathf.Max(0f, distance - 0.12f), ~0, QueryTriggerInteraction.Ignore);
        foreach (RaycastHit hit in hits)
        {
            if (!ShouldIgnoreHandoverCollider(hit.collider, giver, receiver))
                return false;
        }
        return true;
    }

    IEnumerator RunMochiBehavior(UserEntity user, BehaviorEvent ev, Action completed)
    {
        if (user == null)
        {
            skippedRuns++;
            completed();
            yield break;
        }
        yield return StartCoroutine(RunBehaviorEvent(user, ev));
        completed();
    }

    IEnumerator RunExternalCalendar()
    {
        UseVirtualDay = true;
        UserEntity selected = _calendarConfig.user == "User_Mom" ? userMom : userDad;
        UserEntity other = selected == userMom ? userDad : userMom;

        foreach (var cfg in _calendarConfig.events)
        {
            CurrentVirtualDay = cfg.day;
            CurrentVirtualHour = cfg.virtualHour;
            CurrentTimeSlot = GetSlotName(cfg.virtualHour);
            if (selected == null) { skippedRuns++; continue; }

            Transform spot = null;
            var field = GetType().GetField(cfg.spotField, BindingFlags.Instance | BindingFlags.Public);
            if (field != null) spot = field.GetValue(this) as Transform;
            if (spot == null)
            {
                skippedRuns++;
                Debug.LogError($"[{_calendarConfig.experimentId}] Missing spot {cfg.spotField} for {cfg.eventId}");
                continue;
            }

            if (other != null) other.gameObject.SetActive(false);
            selected.gameObject.SetActive(true);
            var ev = new BehaviorEvent {
                action = cfg.action,
                animation = string.IsNullOrEmpty(cfg.animation) ? cfg.action : cfg.animation,
                virtualHour = cfg.virtualHour,
                spot = spot
            };
            string started = DateTime.UtcNow.ToString("o");
            Debug.Log($"[{_calendarConfig.experimentId}] EVENT_START id={cfg.eventId} utc={started} user={selected.userID} action={cfg.action} zone={cfg.expectedZone} object={cfg.expectedObject}");
            yield return StartCoroutine(RunBehaviorEvent(selected, ev));
            string ended = DateTime.UtcNow.ToString("o");
            Debug.Log($"[{_calendarConfig.experimentId}] EVENT_END id={cfg.eventId} utc={ended} actual={selected.GroundTruthLabel} pos={selected.transform.position}");
            successRuns++;
        }

        if (other != null)
        {
            WarpUserToSpot(other);
            other.gameObject.SetActive(true);
        }
    }

    IEnumerator RunBehaviorEvent(UserEntity user, BehaviorEvent ev)
    {
        currentVirtualHour = ev.virtualHour;
        CurrentVirtualHour = ev.virtualHour;
        CurrentTimeSlot    = GetSlotName(ev.virtualHour);
        SetUsersVirtualHour(ev.virtualHour);
        PostVirtualHourFireAndForget(ev.virtualHour);

        if (ev.spot != null) user.overrideSpot = ev.spot;

        bool tvOn = ev.action == "Watching";
        yield return StartCoroutine(SetDeviceState("tv", tvOn ? "on" : "off"));
        if (virtualCameraBrain != null) virtualCameraBrain.SetTVState(tvOn);

        user.ResetBusy();

        string anim = string.IsNullOrEmpty(ev.animation) ? ev.action : ev.animation;
        yield return StartCoroutine(user.SwitchActivity(anim));

        yield return StartCoroutine(SetDeviceState("tv", "off"));
        if (virtualCameraBrain != null) virtualCameraBrain.SetTVState(false);
        yield return new WaitForSeconds(WAIT_BETWEEN_EPISODES);
    }

    void GetNoiseSettings(ExperimentType t,
        out float pickup, out float putdown,
        out float obj, out float skel, out string modeStr)
    {
        switch (t)
        {
            case ExperimentType.CorruptionLight:
                pickup=PICKUP_MISS_LIGHT;   putdown=PUTDOWN_MISS_LIGHT;
                obj=OBJ_CONFUSE_LIGHT;      skel=SKEL_NOISE_LIGHT;
                modeStr="corruption_light"; break;
            case ExperimentType.CorruptionMedium:
                pickup=PICKUP_MISS_MEDIUM;  putdown=PUTDOWN_MISS_MEDIUM;
                obj=OBJ_CONFUSE_MEDIUM;     skel=SKEL_NOISE_MEDIUM;
                modeStr="corruption_medium"; break;
            case ExperimentType.CorruptionHeavy:
                pickup=PICKUP_MISS_HEAVY;   putdown=PUTDOWN_MISS_HEAVY;
                obj=OBJ_CONFUSE_HEAVY;      skel=SKEL_NOISE_HEAVY;
                modeStr="corruption_heavy"; break;
            default:
                pickup=0f; putdown=0f; obj=0f; skel=0f;
                modeStr="baseline"; break;
        }
    }

    void ApplyNoiseTo(UserEntity user, float pickup, float putdown, float skel)
    {
        if (user == null) return;
        user.pickupMissRate  = pickup;
        user.putdownMissRate = putdown;
        user.SetSkeletonNoise(skel > 0f, skel);
    }

    IEnumerator KeepDemoWaterHidden()
    {
        while (true)
        {
            if (demoWater != null && !_demoWaterShouldShow && demoWater.activeSelf)
                demoWater.SetActive(false);
            yield return new WaitForSeconds(0.5f);
        }
    }

    IEnumerator RunDemoScan()
    {
        yield return new WaitForSeconds(2.0f);
        yield return StartCoroutine(SetDemoMode(true));
        yield return StartCoroutine(PostDemoScene(1, "User_Mom"));
        _demoMessage = "Mami is observing Mom...";
        userDad.gameObject.SetActive(false);
        userMom.gameObject.SetActive(true);
        CurrentVirtualHour = 19f;
        CurrentTimeSlot    = "Evening";
        SetUsersVirtualHour(19f);
        PostVirtualHourFireAndForget(19f);
        if (demoCameraController != null)
            demoCameraController.SetActiveCamera("Cam_Overview", userMom);
        yield return StartCoroutine(SetDeviceState("tv", "off"));
        userMom.overrideSpot = demoMomOpenSpot;
        userMom.ResetBusy();
        yield return StartCoroutine(userMom.SwitchActivity("Opening"));
        yield return new WaitForSeconds(1.0f);
        userMom.ResetBusy();
        if (demoEgg != null) demoEgg.SetActive(true);
        yield return StartCoroutine(userMom.MoveToSpotAndHold("Cooking", demoMomCookSpot));
        yield return new WaitForSeconds(DEMO_SCENE_TIME);
        if (demoEgg != null) demoEgg.SetActive(false);
        yield return userMom.ClearHeldObject();
        if (demoBowl != null) demoBowl.SetActive(false);
        yield return userMom.ClearHeldObject();
        yield return new WaitForSeconds(0.3f);
        yield return StartCoroutine(userMom.MoveToSpotAndHold("Eating", demoMomEatSpot));
        yield return new WaitForSeconds(DEMO_SCENE_TIME);
        yield return userMom.ClearHeldObject();
        if (demoBowl != null) demoBowl.SetActive(true);
        yield return StartCoroutine(userMom.MoveToSpotAndHold("Sitting", demoMomSittingSpot));
        yield return new WaitForSeconds(1.0f);
        yield return StartCoroutine(SetDeviceState("tv", "on"));
        if (virtualCameraBrain != null) virtualCameraBrain.SetTVState(true);
        if (demoTVScreen != null) demoTVScreen.SetActive(true);
        userMom.SetAnim("Watching");
        if (demoCameraController != null)
            demoCameraController.SetActiveCamera("Cam_Overview", userMom);
        yield return new WaitForSeconds(1.0f);
        if (demoCameraController != null)
            demoCameraController.SetActiveCamera("Cam_TV", userMom);
        yield return new WaitForSeconds(1.5f);
        if (demoCameraController != null)
            demoCameraController.SetActiveCamera("Cam_Overview", userMom);
        yield return new WaitForSeconds(1.0f);
        yield return StartCoroutine(PostDemoScene(2, "User_Mom"));
        _demoMessage = "Mami detected behavior change...";
        if (demoMiniPCLight != null) demoMiniPCLight.SetActive(true);
        yield return StartCoroutine(PostActionEvent("User_Mom", "Watching", "Sitting", "Evening"));
        yield return new WaitForSeconds(5.0f);
        if (demoMiniPCLight != null) demoMiniPCLight.SetActive(false);
        yield return StartCoroutine(WaitForSceneDone(60f));
        userMom.PreActivateHeldObject("SeatedDrinking");
        userMom.SetAnim("SeatedDrinking");
        yield return new WaitForSeconds(6.0f);
        yield return userMom.ClearHeldObject();
        _demoWaterShouldShow = true;
        if (demoWater != null) demoWater.SetActive(true);
        yield return new WaitForSeconds(0.5f);
        _demoMessage = "Mom calls Mami...";
        yield return userMom.ClearHeldObject();
        userMom.SetAnim("Watching");
        yield return new WaitForSeconds(1.5f);
        if (demoCameraController != null)
            demoCameraController.SetActiveCamera("Cam_Overview", userMom);
        yield return new WaitForSeconds(2.0f);
        if (demoCameraController != null)
            demoCameraController.SetActiveCamera("Cam_MamiCall", userMom);
        yield return new WaitForSeconds(1.5f);
        yield return StartCoroutine(PostDemoScene(3, "User_Mom"));
        yield return StartCoroutine(WaitForSceneDone(120f));
        yield return new WaitForSeconds(3.0f);
        ReleaseActor(userMom);
        if (demoCameraController != null)
            demoCameraController.SetActiveCamera("Cam_Overview", userMom);
        yield return new WaitForSeconds(2.5f);
        _demoMessage = "Dad calls Mami while typing...";
        yield return StartCoroutine(SetDeviceState("tv", "off"));
        if (virtualCameraBrain != null) virtualCameraBrain.SetTVState(false);
        if (demoTVScreen != null) demoTVScreen.SetActive(false);
        yield return userMom.ClearHeldObject();
        yield return StartCoroutine(userMom.ReturnToStanding());
        userMom.gameObject.SetActive(false);
        userDad.gameObject.SetActive(true);
        if (demoCameraController != null)
            demoCameraController.SetActiveCamera("Cam_Overview", userDad);
        yield return StartCoroutine(userDad.MoveToSpotAndHold("Typing", demoDadTypingSpot));
        yield return new WaitForSeconds(2.0f);
        yield return StartCoroutine(PostDemoScene(4, "User_Dad"));
        yield return StartCoroutine(WaitForSceneDone(120f));
        yield return new WaitForSeconds(1.5f);
        _demoMessage = "Dad asks for cookie...";
        yield return StartCoroutine(PostDemoScene(5, "User_Dad"));
        yield return StartCoroutine(WaitForSceneDone(120f));
        yield return StartCoroutine(PostDemoScene(6, ""));
        _demoMessage = "Mami has learned the preferences of both residents.";
        yield return StartCoroutine(SetDeviceState("tv", "off"));
        if (virtualCameraBrain != null) virtualCameraBrain.SetTVState(false);
        yield return StartCoroutine(userDad.ReturnToStanding());
        userMom.gameObject.SetActive(true);
        WarpUserToSpot(userMom);
        yield return new WaitForSeconds(2.0f);
        if (demoCameraController != null)
            demoCameraController.SetActiveCamera("Cam_Overview", userMom);
        yield return StartCoroutine(SetDemoMode(false));
        Debug.Log("[Demo] Complete.");
    }

    void ReleaseActor(UserEntity actor)
    {
        if (actor == null) return;
        var agent = actor.GetComponent<UnityEngine.AI.NavMeshAgent>();
        if (agent != null) agent.isStopped = false;
    }

    IEnumerator PostStartExperiment(
        string expMode, string collSuffix, string dbName, string systemMode)
    {
        string json = $"{{\"experiment_mode\":\"{expMode}\","
                    + $"\"ablation_mode\":\"full\","
                    + $"\"collection_suffix\":\"{collSuffix}\","
                    + $"\"db_name\":\"{dbName}\","
                    + $"\"system_mode\":\"{systemMode}\"}}";

        int  maxRetries = 3;
        bool success    = false;

        for (int attempt = 0; attempt < maxRetries && !success; attempt++)
        {
            using var req = new UnityWebRequest($"{BACKEND_URL}/start_experiment", "POST");
            req.uploadHandler   = new UploadHandlerRaw(System.Text.Encoding.UTF8.GetBytes(json));
            req.downloadHandler = new DownloadHandlerBuffer();
            req.SetRequestHeader("Content-Type", "application/json");
            req.timeout = 90;
            yield return req.SendWebRequest();

            if (req.result == UnityWebRequest.Result.Success)
            {
                success = true;
                Debug.Log($"[ExperimentRunner] started: {expMode} system={systemMode} "
                        + $"db={dbName} suffix={collSuffix}");
            }
            else
            {
                Debug.LogWarning($"[ExperimentRunner] start_experiment attempt {attempt+1} failed: {req.error}");
                if (attempt < maxRetries - 1)
                    yield return new WaitForSeconds(3f);
            }
        }

        if (!success)
            Debug.LogError($"[ExperimentRunner] start_experiment failed after {maxRetries} attempts, proceeding anyway");
    }

    IEnumerator PostExperimentDone(string expMode)
    {
        string json = $"{{\"experiment_mode\":\"{expMode}\"}}";
        using var req = new UnityWebRequest($"{BACKEND_URL}/experiment_done", "POST");
        req.uploadHandler   = new UploadHandlerRaw(System.Text.Encoding.UTF8.GetBytes(json));
        req.downloadHandler = new DownloadHandlerBuffer();
        req.SetRequestHeader("Content-Type", "application/json");
        req.timeout = 300;
        yield return req.SendWebRequest();
        if (req.result == UnityWebRequest.Result.Success)
            Debug.Log($"[ExperimentRunner] Queue cleared: {expMode}");
        else
            Debug.LogWarning($"[ExperimentRunner] experiment_done timeout: {req.error}");
    }

    IEnumerator PostDemoScene(int scene, string userId)
    {
        string json = $"{{\"scene\":{scene},\"user_id\":\"{userId}\"}}";
        using var req = new UnityWebRequest($"{BACKEND_URL}/demo/scene_ready", "POST");
        req.uploadHandler   = new UploadHandlerRaw(System.Text.Encoding.UTF8.GetBytes(json));
        req.downloadHandler = new DownloadHandlerBuffer();
        req.SetRequestHeader("Content-Type", "application/json");
        req.timeout = 5;
        yield return req.SendWebRequest();
    }

    IEnumerator PostActionEvent(string userId, string prevAction,
                                string currAction, string timeSlot)
    {
        string json = $"{{\"user_id\":\"{userId}\","
                    + $"\"prev_action\":\"{prevAction}\","
                    + $"\"curr_action\":\"{currAction}\","
                    + $"\"time_slot\":\"{timeSlot}\"}}";
        using var req = new UnityWebRequest($"{BACKEND_URL}/demo/action_event", "POST");
        req.uploadHandler   = new UploadHandlerRaw(System.Text.Encoding.UTF8.GetBytes(json));
        req.downloadHandler = new DownloadHandlerBuffer();
        req.SetRequestHeader("Content-Type", "application/json");
        req.timeout = 5;
        yield return req.SendWebRequest();
    }

    IEnumerator WaitForSceneDone(float maxWait = 120f)
    {
        float waited = 0f;
        while (waited < maxWait)
        {
            using var req = UnityWebRequest.Get($"{BACKEND_URL}/demo/wait_scene_done");
            req.timeout = 5;
            yield return req.SendWebRequest();
            if (req.result == UnityWebRequest.Result.Success &&
                req.downloadHandler.text.Contains("\"done\":true"))
            { yield break; }
            yield return new WaitForSeconds(2f);
            waited += 2f;
        }
        Debug.LogWarning("[Demo] WaitForSceneDone timeout");
    }

    IEnumerator SetDemoMode(bool isDemo)
    {
        string json = "{\"is_demo\":" + (isDemo ? "true" : "false") + "}";
        using var req = new UnityWebRequest($"{BACKEND_URL}/set_demo_mode", "POST");
        req.uploadHandler   = new UploadHandlerRaw(System.Text.Encoding.UTF8.GetBytes(json));
        req.downloadHandler = new DownloadHandlerBuffer();
        req.SetRequestHeader("Content-Type", "application/json");
        req.timeout = 5;
        yield return req.SendWebRequest();
        if (req.result == UnityWebRequest.Result.Success)
            Debug.Log($"[ExperimentRunner] Demo mode → {isDemo}");
        else
            Debug.LogWarning($"[ExperimentRunner] set_demo_mode failed: {req.error}");
    }

    IEnumerator SetDeviceState(string label, string state)
    {
        string json = $"{{\"label\":\"{label}\",\"state\":\"{state}\"}}";
        using var req = new UnityWebRequest($"{BACKEND_URL}/set_device_state", "POST");
        req.uploadHandler   = new UploadHandlerRaw(System.Text.Encoding.UTF8.GetBytes(json));
        req.downloadHandler = new DownloadHandlerBuffer();
        req.SetRequestHeader("Content-Type", "application/json");
        req.timeout = 3;
        yield return req.SendWebRequest();
    }

    void PostVirtualHourFireAndForget(float hour) =>
        StartCoroutine(PostVirtualHourRoutine(hour));

    IEnumerator PostVirtualHourRoutine(float hour)
    {
        string json = $"{{\"virtual_hour\":{hour.ToString("F1", JsonUtil.Inv)}}}";
        using var req = new UnityWebRequest($"{BACKEND_URL}/set_virtual_hour", "POST");
        req.uploadHandler   = new UploadHandlerRaw(System.Text.Encoding.UTF8.GetBytes(json));
        req.downloadHandler = new DownloadHandlerBuffer();
        req.SetRequestHeader("Content-Type", "application/json");
        req.timeout = 3;
        yield return req.SendWebRequest();
    }

    void WarpUserToSpot(UserEntity user)
    {
        if (user == null || user.standingSpot == null) return;
        user.transform.position = user.standingSpot.position;
        user.transform.rotation = user.standingSpot.rotation;
        var ag = user.GetComponent<UnityEngine.AI.NavMeshAgent>();
        if (ag != null) ag.Warp(user.standingSpot.position);
    }

    void InitCamera()
    {
        if (cameraManager == null)
            cameraManager = StaticCameraManager.Instance
                         ?? FindObjectOfType<StaticCameraManager>();
        if (cameraManager == null) return;
        if (kitchenNodes?.Count    > 0) cameraManager.RegisterRoomCameras("Kitchen",    kitchenNodes);
        if (livingRoomNodes?.Count > 0) cameraManager.RegisterRoomCameras("LivingRoom", livingRoomNodes);
        if (dadRoomNodes?.Count    > 0) cameraManager.RegisterRoomCameras("DadRoom",    dadRoomNodes);
        if (virtualCameraBrain != null) cameraManager.virtualCameraBrain = virtualCameraBrain;
    }

    void SetUsersVirtualHour(float hour)
    {
        if (userMom != null) userMom.currentVirtualHour = hour;
        if (userDad != null) userDad.currentVirtualHour = hour;
    }

    string GetSlotName(float hour) =>
        hour >= 22f ? "Night"     :
        hour >= 18f ? "Evening"   :
        hour >= 14f ? "Afternoon" :
        hour >= 11f ? "Noon"      : "Morning";

    void OnGUI()
    {
        if (mode == RunMode.Demo)
        {
            GUI.Box(new Rect(10, Screen.height - 60, 600, 50), "");
            GUI.Label(new Rect(20, Screen.height - 50, 580, 40),
                $"Mami: {_demoMessage}");
            return;
        }

        string expLabel = autoRunAll ? "Auto All"
            : $"{experimentType} [{SystemModeFor(experimentType)}]";
        string status = isRunning ? "" :
            (flaskReady ? "[Ready] Press Space" : "[Waiting Flask...]");

        GUI.Label(
            new Rect(10, 10, 1400, 22),
            $"[{expLabel}] {GetSlotName(currentVirtualHour)} "
          + $"{currentVirtualHour:F0}:00  "
          + $"Day={CurrentVirtualDay}/{WeekPattern.Length}  "
          + $"Success={successRuns}  Skip={skippedRuns}  {status}");

        if (scheduleMode == ScheduleMode.MochiHandover)
        {
            GUI.Box(new Rect(10, 36, 1050, 36), "");
            GUI.Label(new Rect(20, 44, 1030, 24), _handoverStatus);
        }
        else if (IsElderCareLogMode())
        {
            GUI.Box(new Rect(10, 36, 1150, 58), "");
            GUI.Label(new Rect(20, 42, 1130, 24),
                $"[Elder Care PoC] {_elderCareModeName}  Day {CurrentVirtualDay}  "
              + $"Step {_elderCareStep}/{_elderCareStepCount}: {_elderCareStepName}");
            GUI.Label(new Rect(20, 65, 1130, 24),
                $"Structured JSON only | {_elderCareLogPath}");
        }
        else if (scheduleMode == ScheduleMode.MochiFunctionalMultiRoomDailyRoutine)
        {
            GUI.Box(new Rect(10, 36, 1150, 36), "");
            GUI.Label(new Rect(20, 44, 1130, 24),
                $"[Multi-Room V6] Step {CurrentMultiRoomStep}/"
              + $"{CurrentMultiRoomStepCount}: {CurrentMultiRoomStepName}");
        }
    }
}
