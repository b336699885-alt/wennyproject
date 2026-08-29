using System;
using System.IO;
using System.Linq;
using System.Text;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

public static class CameraFixTool
{
    const string ScenePath = "Assets/Scenes/SampleScene.unity";
    const string InspectionPath = "CAMERA_INSPECTION.txt";

    [Serializable]
    class CameraState
    {
        public string hierarchyPath;
        public bool activeSelf;
        public bool activeInHierarchy;
        public bool enabled;
        public string tag;
        public Vector3 position;
        public Vector3 eulerAngles;
        public float fieldOfView;
        public float nearClip;
        public float farClip;
        public int cullingMask;
        public float depth;
        public int targetDisplay;
        public string targetTexture;
    }

    static string PathOf(Transform t)
    {
        var path = t.name;
        while (t.parent != null) { t = t.parent; path = t.name + "/" + path; }
        return path;
    }

    static CameraState State(Camera c) => new CameraState {
        hierarchyPath = PathOf(c.transform), activeSelf = c.gameObject.activeSelf,
        activeInHierarchy = c.gameObject.activeInHierarchy, enabled = c.enabled,
        tag = c.tag, position = c.transform.position, eulerAngles = c.transform.eulerAngles,
        fieldOfView = c.fieldOfView, nearClip = c.nearClipPlane, farClip = c.farClipPlane,
        cullingMask = c.cullingMask, depth = c.depth, targetDisplay = c.targetDisplay,
        targetTexture = c.targetTexture == null ? "null" : c.targetTexture.name
    };

    public static void Inspect()
    {
        var scene = EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);
        var cameras = Resources.FindObjectsOfTypeAll<Camera>()
            .Where(c => c.gameObject.scene == scene).OrderBy(c => PathOf(c.transform)).ToArray();
        var renderers = Resources.FindObjectsOfTypeAll<Renderer>()
            .Where(r => r.gameObject.scene == scene && r.gameObject.activeInHierarchy && r.enabled).ToArray();
        var bounds = renderers.Length > 0 ? renderers[0].bounds : new Bounds(Vector3.zero, Vector3.zero);
        foreach (var r in renderers.Skip(1)) bounds.Encapsulate(r.bounds);

        var sb = new StringBuilder();
        sb.AppendLine("SCENE=" + ScenePath);
        sb.AppendLine($"RENDERERS={renderers.Length}");
        sb.AppendLine($"BOUNDS_CENTER={bounds.center:F4}");
        sb.AppendLine($"BOUNDS_SIZE={bounds.size:F4}");
        sb.AppendLine($"BOUNDS_MIN={bounds.min:F4}");
        sb.AppendLine($"BOUNDS_MAX={bounds.max:F4}");
        foreach (var r in renderers.OrderByDescending(r => r.bounds.size.magnitude).Take(30))
            sb.AppendLine($"RENDERER={PathOf(r.transform)} CENTER={r.bounds.center:F4} SIZE={r.bounds.size:F4}");
        var taggedMain = cameras.FirstOrDefault(c => c.CompareTag("MainCamera") && c.enabled && c.gameObject.activeInHierarchy);
        sb.AppendLine("EDITMODE_CAMERA_MAIN=" + (taggedMain == null ? "null" : PathOf(taggedMain.transform)));
        foreach (var c in cameras) sb.AppendLine("CAMERA=" + JsonUtility.ToJson(State(c)));
        File.WriteAllText(Path.Combine(Directory.GetCurrentDirectory(), InspectionPath), sb.ToString());
        Debug.Log(sb.ToString());
    }

    public static void ApplyFix()
    {
        var scene = EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);
        var cameras = Resources.FindObjectsOfTypeAll<Camera>()
            .Where(c => c.gameObject.scene == scene).ToArray();
        var snapshot = cameras.FirstOrDefault(c => PathOf(c.transform) == "[System]/SceneSyncManager/SnapshotCamera");
        var main = cameras.FirstOrDefault(c => PathOf(c.transform) == "Main Camera");
        if (snapshot == null || main == null)
            throw new InvalidOperationException("Required SampleScene cameras were not found.");

        // SnapshotCamera is rendered explicitly by SceneSyncManager.CaptureFromPivot().
        // Keeping it enabled makes it clear Display 1 after the Main Camera every frame.
        snapshot.enabled = false;
        main.gameObject.SetActive(true);
        main.enabled = true;
        main.targetDisplay = 0;
        main.targetTexture = null;
        main.cullingMask = ~0;

        EditorUtility.SetDirty(snapshot);
        EditorUtility.SetDirty(main);
        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);
        Debug.Log("Camera fix applied: SnapshotCamera disabled; Main Camera owns Display 1.");
    }

    public static void BeginPlayModeValidation()
    {
        EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);
        SessionState.SetBool("Env3CameraValidation", true);
        SessionState.SetString("Env3CameraValidationStart", "");
        EditorApplication.isPlaying = true;
    }

    public static void BeginCalendarExperiment()
    {
        EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);
        Debug.Log("[CAL_EXP_001] Editor automation entering Play Mode.");
        EditorApplication.isPlaying = true;
    }
}

[InitializeOnLoad]
public static class CameraPlayModeValidator
{
    const string ResultPath = "GAME_VIEW_VALIDATION.txt";
    const string ImagePath = "GAME_VIEW_VALIDATION.png";

    static CameraPlayModeValidator()
    {
        EditorApplication.update -= Update;
        EditorApplication.update += Update;
    }

    static void Update()
    {
        if (!SessionState.GetBool("Env3CameraValidation", false) || !EditorApplication.isPlaying)
            return;

        var startText = SessionState.GetString("Env3CameraValidationStart", "");
        if (string.IsNullOrEmpty(startText))
        {
            SessionState.SetString("Env3CameraValidationStart", EditorApplication.timeSinceStartup.ToString("R"));
            return;
        }
        if (!double.TryParse(startText, out var start) || EditorApplication.timeSinceStartup - start < 8.0)
            return;

        var camera = Camera.main;
        var root = Directory.GetCurrentDirectory();
        if (camera == null)
        {
            File.WriteAllText(Path.Combine(root, ResultPath), "PASS=false\nERROR=Camera.main is null\n");
        }
        else
        {
            const int width = 1280;
            const int height = 720;
            var rt = RenderTexture.GetTemporary(width, height, 24, RenderTextureFormat.ARGB32);
            var oldTarget = camera.targetTexture;
            var oldActive = RenderTexture.active;
            camera.targetTexture = rt;
            camera.Render();
            RenderTexture.active = rt;
            var tex = new Texture2D(width, height, TextureFormat.RGB24, false);
            tex.ReadPixels(new Rect(0, 0, width, height), 0, 0);
            tex.Apply();
            File.WriteAllBytes(Path.Combine(root, ImagePath), tex.EncodeToPNG());

            var pixels = tex.GetPixels32();
            long sum = 0, sumSq = 0;
            int dark = 0;
            foreach (var p in pixels)
            {
                var y = (p.r * 54 + p.g * 183 + p.b * 19) >> 8;
                sum += y; sumSq += y * y;
                if (y < 90) dark++;
            }
            var mean = (double)sum / pixels.Length;
            var variance = (double)sumSq / pixels.Length - mean * mean;
            var snapshot = UnityEngine.Object.FindObjectsOfType<Camera>(true)
                .FirstOrDefault(c => c.name == "SnapshotCamera");
            var renderers = UnityEngine.Object.FindObjectsOfType<Renderer>(true)
                .Where(r => r.enabled && r.gameObject.activeInHierarchy).ToArray();
            var runtimeBounds = renderers.Length == 0 ? new Bounds() : renderers[0].bounds;
            foreach (var renderer in renderers.Skip(1)) runtimeBounds.Encapsulate(renderer.bounds);
            var largest = string.Join(" | ", renderers.OrderByDescending(r => r.bounds.size.magnitude).Take(15)
                .Select(r => $"{r.name}:{r.bounds.center:F2}/{r.bounds.size:F2}"));
            var result = $"PASS={variance > 150.0 && dark > pixels.Length / 100}\n" +
                $"CAMERA={camera.name}\nPOSITION={camera.transform.position:F4}\n" +
                $"ROTATION={camera.transform.eulerAngles:F4}\nTARGET_DISPLAY={camera.targetDisplay}\n" +
                $"SNAPSHOT_ENABLED={(snapshot != null && snapshot.enabled)}\n" +
                $"RENDERER_COUNT={renderers.Length}\nRUNTIME_BOUNDS_CENTER={runtimeBounds.center:F4}\n" +
                $"RUNTIME_BOUNDS_SIZE={runtimeBounds.size:F4}\nLARGEST_RENDERERS={largest}\n" +
                $"LUMINANCE_MEAN={mean:F3}\nLUMINANCE_VARIANCE={variance:F3}\nDARK_PIXELS={dark}\n";
            File.WriteAllText(Path.Combine(root, ResultPath), result);
            camera.targetTexture = oldTarget;
            RenderTexture.active = oldActive;
            RenderTexture.ReleaseTemporary(rt);
            UnityEngine.Object.DestroyImmediate(tex);
        }

        SessionState.SetBool("Env3CameraValidation", false);
        EditorApplication.isPlaying = false;
        EditorApplication.delayCall += () => EditorApplication.Exit(0);
    }
}
