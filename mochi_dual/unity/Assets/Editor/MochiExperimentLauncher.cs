using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

/// <summary>Mochi-only editor entry point; never exists in the Wenny source project.</summary>
[InitializeOnLoad]
public static class MochiExperimentLauncher
{
    private const string ScenePath = "Assets/Scenes/SampleScene.unity";
    private const string RequestPath = "/home/mochi/pros/MOCHI_MULTI_PERSON_001/RUN_MOCHI_DUAL_001.request";

    [InitializeOnLoadMethod]
    private static void QueueRequestedExperiment()
    {
        Debug.Log("[MochiLauncher] Initialization; request=" + System.IO.File.Exists(RequestPath));
        EditorApplication.update += RunRequestedExperimentOnce;
    }

    private static void RunRequestedExperimentOnce()
    {
        EditorApplication.update -= RunRequestedExperimentOnce;
        RunRequestedExperiment();
    }

    private static void RunRequestedExperiment()
    {
        if (!System.IO.File.Exists(RequestPath)) return;
        string consumed = RequestPath + ".consumed_" + System.DateTime.UtcNow.ToString("yyyyMMddTHHmmssZ");
        System.IO.File.Move(RequestPath, consumed);
        RunDualExperiment();
    }

    [MenuItem("Mochi/Run MOCHI_DUAL_001 %m")]
    public static void RunDualExperiment()
    {
        RunExperiment(ExperimentRunner.ScheduleMode.MochiDualUser, "MOCHI_DUAL_001");
    }

    [MenuItem("Mochi/Run Handover Interaction")]
    public static void RunHandoverExperiment()
    {
        RunExperiment(ExperimentRunner.ScheduleMode.MochiHandover, "MOCHI_HANDOVER_001");
    }

    [MenuItem("Mochi/Run Integrated Daily Scenario")]
    public static void RunIntegratedDailyScenario()
    {
        RunExperiment(
            ExperimentRunner.ScheduleMode.MochiIntegratedDay,
            "MOCHI_INTEGRATED_DAY_001");
    }

    [MenuItem("Mochi/Run Functional Home V2")]
    public static void RunFunctionalHomeV2()
    {
        if (AssetDatabase.LoadAssetAtPath<SceneAsset>(
                FunctionalHomeBuilder.TargetScenePath) == null)
        {
            Debug.LogWarning(
                "[MochiLauncher] FunctionalHome_V2 does not exist yet; building it now.");
            FunctionalHomeBuilder.BuildFunctionalHomeV2();
        }

        RunExperiment(
            ExperimentRunner.ScheduleMode.MochiFunctionalHome,
            "MOCHI_FUNCTIONAL_HOME_002",
            FunctionalHomeBuilder.TargetScenePath);
    }

    [MenuItem("Mochi/Run Functional Dining V1")]
    public static void RunFunctionalDiningV1()
    {
        if (AssetDatabase.LoadAssetAtPath<SceneAsset>(
                FunctionalHomeBuilder.TargetScenePath) == null)
            FunctionalHomeBuilder.BuildFunctionalHomeV2();

        RunExperiment(
            ExperimentRunner.ScheduleMode.MochiFunctionalDining,
            "MOCHI_FUNCTIONAL_DINING_003",
            FunctionalHomeBuilder.TargetScenePath);
    }

    [MenuItem("Mochi/Run Functional Daily Life V1")]
    public static void RunFunctionalDailyLifeV1()
    {
        if (AssetDatabase.LoadAssetAtPath<SceneAsset>(
                FunctionalHomeBuilder.TargetScenePath) == null)
            FunctionalHomeBuilder.BuildFunctionalHomeV2();

        RunExperiment(
            ExperimentRunner.ScheduleMode.MochiFunctionalDailyLife,
            "MOCHI_FUNCTIONAL_DAILY_LIFE_004",
            FunctionalHomeBuilder.TargetScenePath);
    }

    [MenuItem("Mochi/Run Daily Life Robustness V1 (3 Variants)")]
    public static void RunFunctionalDailyLifeRobustnessV1()
    {
        if (AssetDatabase.LoadAssetAtPath<SceneAsset>(
                FunctionalHomeBuilder.TargetScenePath) == null)
            FunctionalHomeBuilder.BuildFunctionalHomeV2();

        RunExperiment(
            ExperimentRunner.ScheduleMode.MochiFunctionalDailyLifeRobustness,
            "MOCHI_FUNCTIONAL_DAILY_LIFE_ROBUSTNESS_005",
            FunctionalHomeBuilder.TargetScenePath);
    }

    [MenuItem("Mochi/Run Daily Life Visual Robustness V2 (3 Lighting Profiles)")]
    public static void RunFunctionalDailyLifeVisualRobustnessV2()
    {
        if (AssetDatabase.LoadAssetAtPath<SceneAsset>(
                FunctionalHomeBuilder.TargetScenePath) == null)
            FunctionalHomeBuilder.BuildFunctionalHomeV2();

        RunExperiment(
            ExperimentRunner.ScheduleMode.MochiFunctionalDailyLifeVisualRobustness,
            "MOCHI_FUNCTIONAL_DAILY_LIFE_VISUAL_ROBUSTNESS_006",
            FunctionalHomeBuilder.TargetScenePath);
    }

    [MenuItem("Mochi/Run Daily Life Occlusion Robustness V3 (3 Levels)")]
    public static void RunFunctionalDailyLifeOcclusionRobustnessV3()
    {
        if (AssetDatabase.LoadAssetAtPath<SceneAsset>(
                FunctionalHomeBuilder.TargetScenePath) == null)
            FunctionalHomeBuilder.BuildFunctionalHomeV2();

        RunExperiment(
            ExperimentRunner.ScheduleMode.MochiFunctionalDailyLifeOcclusionRobustness,
            "MOCHI_FUNCTIONAL_DAILY_LIFE_OCCLUSION_ROBUSTNESS_007",
            FunctionalHomeBuilder.TargetScenePath);
    }

    [MenuItem("Mochi/Run Daily Life Ergonomics Robustness V4 (3 Stances)")]
    public static void RunFunctionalDailyLifeErgonomicsRobustnessV4()
    {
        if (AssetDatabase.LoadAssetAtPath<SceneAsset>(
                FunctionalHomeBuilder.TargetScenePath) == null)
            FunctionalHomeBuilder.BuildFunctionalHomeV2();

        RunExperiment(
            ExperimentRunner.ScheduleMode.MochiFunctionalDailyLifeErgonomicsRobustness,
            "MOCHI_FUNCTIONAL_DAILY_LIFE_ERGONOMICS_ROBUSTNESS_008",
            FunctionalHomeBuilder.TargetScenePath);
    }

    [MenuItem("Mochi/Run Fridge Door Collision Robustness V5 (3 Angles)")]
    public static void RunFunctionalFridgeDoorRobustnessV5()
    {
        if (AssetDatabase.LoadAssetAtPath<SceneAsset>(
                FunctionalHomeBuilder.TargetScenePath) == null)
            FunctionalHomeBuilder.BuildFunctionalHomeV2();

        RunExperiment(
            ExperimentRunner.ScheduleMode.MochiFunctionalFridgeDoorRobustness,
            "MOCHI_FUNCTIONAL_FRIDGE_DOOR_ROBUSTNESS_009",
            FunctionalHomeBuilder.TargetScenePath);
    }

    [MenuItem("Mochi/Run Multi-Room Daily Routine V6 (17 Steps)")]
    public static void RunFunctionalMultiRoomDailyRoutineV6()
    {
        if (AssetDatabase.LoadAssetAtPath<SceneAsset>(
                FunctionalHomeBuilder.TargetScenePath) == null)
            FunctionalHomeBuilder.BuildFunctionalHomeV2();

        RunExperiment(
            ExperimentRunner.ScheduleMode.MochiFunctionalMultiRoomDailyRoutine,
            "MOCHI_FUNCTIONAL_MULTI_ROOM_DAILY_ROUTINE_010",
            FunctionalHomeBuilder.TargetScenePath);
    }

    [MenuItem("Mochi/Elder Care PoC/Run Normal Days 1-5 (With Medicine)")]
    public static void RunElderCareNormalDays1To5()
    {
        if (AssetDatabase.LoadAssetAtPath<SceneAsset>(
                FunctionalHomeBuilder.TargetScenePath) == null)
            FunctionalHomeBuilder.BuildFunctionalHomeV2();

        RunExperiment(
            ExperimentRunner.ScheduleMode.ElderCareNormalDays1To5,
            "ELDER_CARE_NORMAL_DAYS_1_TO_5",
            FunctionalHomeBuilder.TargetScenePath);
    }

    [MenuItem("Mochi/Elder Care PoC/Run Anomaly Day 6 (Skip Medicine)")]
    public static void RunElderCareMissingMedicineDay6()
    {
        if (AssetDatabase.LoadAssetAtPath<SceneAsset>(
                FunctionalHomeBuilder.TargetScenePath) == null)
            FunctionalHomeBuilder.BuildFunctionalHomeV2();

        RunExperiment(
            ExperimentRunner.ScheduleMode.ElderCareMissingMedicineDay6,
            "ELDER_CARE_ANOMALY_DAY_6_MISSING_MEDICINE",
            FunctionalHomeBuilder.TargetScenePath);
    }

    private static void RunExperiment(
        ExperimentRunner.ScheduleMode scheduleMode,
        string label,
        string scenePath = ScenePath)
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode)
        {
            Debug.LogWarning("[MochiLauncher] Play mode is already active or pending.");
            return;
        }

        EditorSceneManager.OpenScene(scenePath, OpenSceneMode.Single);
        ExperimentRunner runner = Object.FindObjectOfType<ExperimentRunner>();
        if (runner == null)
        {
            Debug.LogError($"[MochiLauncher] ExperimentRunner was not found in {scenePath}.");
            return;
        }
        runner.mode = ExperimentRunner.RunMode.Experiment;
        runner.scheduleMode = scheduleMode;
        runner.autoRunAll = false;
        Debug.Log($"[MochiLauncher] Opened {scenePath}; entering Play Mode for {label}.");
        EditorApplication.isPlaying = true;
    }
}
