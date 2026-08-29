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
        if (EditorApplication.isPlayingOrWillChangePlaymode)
        {
            Debug.LogWarning("[MochiLauncher] Play mode is already active or pending.");
            return;
        }

        EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);
        Debug.Log("[MochiLauncher] Opened SampleScene; entering Play Mode for MOCHI_DUAL_001.");
        EditorApplication.isPlaying = true;
    }
}
