using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using UnityEngine.Networking;

public class VirtualCameraBrain : MonoBehaviour
{
    const string PREDICT_URL    = "http://127.0.0.1:5001/predict";
    const int    TOP_N          = 2;
    const int    BURST_COUNT    = 2;
    const float  BURST_INTERVAL = 0.3f;
    const int    RENDER_WIDTH   = 512;
    const int    RENDER_HEIGHT  = 512;

    static readonly HashSet<string> FunctionalDiningActivities =
        new HashSet<string>
        {
            "TakingMealFromCounter",
            "CarryingMeal",
            "PlacingMealOnTable",
            "SittingAtDiningTable",
            "EatingMeal",
            "StandingFromDiningTable",
            "ClearingTable",
            "PuttingDishInSink"
        };

    static readonly HashSet<string> FunctionalDailyLifeActivities =
        new HashSet<string>
        {
            "TurningOnFaucet", "WettingHands", "ApplyingSoap",
            "ScrubbingHands", "RinsingHands", "TurningOffFaucet",
            "TakingTowel", "DryingHands", "ReturningTowel",
            "PickingUpTeaKettle", "TurningOnFaucetForKettle",
            "FillingTeaKettle", "TurningOffFaucetAfterKettle",
            "PuttingFilledKettleDown", "AddingTeaBag",
            "PickingUpFilledKettle", "PouringTea", "ReturningTeaKettle",
            "PickingUpTeaCup", "DrinkingTea", "ReturningTeaCup",
            "PickingUpApple", "WashingApple", "PlacingAppleOnBoard",
            "PickingUpKnife", "CuttingFruit", "PuttingKnifeDown",
            "PlatingFruit", "PickingUpDirtyPlate",
            "TurningOnFaucetForDishes", "RinsingPlate",
            "PickingUpSponge", "ScrubbingPlate", "FinalRinsePlate",
            "PuttingSpongeDown", "PuttingPlateInDishRack",
            "TurningOffFaucetAfterDishes",
            "PickingUpCleaningSpray", "SprayingCounter",
            "ReturningCleaningSpray", "PickingUpCleaningCloth",
            "WipingCounter", "RinsingCleaningCloth",
            "WringingCleaningCloth", "ReturningCleaningCloth"
        };

    static readonly HashSet<string> FunctionalFridgeActivities =
        new HashSet<string>
        {
            "OpeningFridge", "TakingBottleFromFridge", "ClosingFridge"
        };

    static readonly HashSet<string> FunctionalMultiRoomActivities =
        new HashSet<string>
        {
            "SleepingInBed", "WakingUp", "MakingBed",
            "SittingAtDesk", "TypingAtDesk", "StandingFromDesk",
            "PickingUpRemote", "TurningOnTV", "SittingOnSofa",
            "WatchingTV", "DadSittingOnSofa", "WatchingTVTogether",
            "StandingFromSofa", "TurningOffTV", "ReturningRemote",
            "DadStandingFromSofa", "GoingToBed"
        };

    bool _tvOn = false;
    public void SetTVState(bool isOn) => _tvOn = isOn;
    public float LastCaptureUserVisibilityMean { get; private set; } = -1f;
    public float LastCaptureUserVisibilityMin { get; private set; } = -1f;
    public float LastCaptureUserVisibilityMax { get; private set; } = -1f;
    public float LastCaptureTargetVisibilityRatio { get; private set; } = -1f;

    public IEnumerator ExecuteMultiCapture(
        UserEntity user, List<CameraNode> sortedNodes, string activity)
    {
        if (sortedNodes == null || sortedNodes.Count == 0)
        {
            Debug.LogWarning("[VCB] sortedNodes is empty");
            yield break;
        }

        string snapshotExpMode = ExperimentRunner.CurrentExperimentMode;
        string snapshotRoomName = sortedNodes[0] != null
            ? sortedNodes[0].roomName : "";
        string tCapture        = DateTime.UtcNow.ToString("yyyy-MM-ddTHH:mm:ss.fff");
        int    captureCount    = Mathf.Min(TOP_N, sortedNodes.Count);

        var imageList  = new List<string>();
        var nodeNames  = new List<string>();
        var nodeScores = new List<float>();
        var userVisibilityValues = new List<float>();
        var targetVisibilityValues = new List<float>();

        LastCaptureUserVisibilityMean = -1f;
        LastCaptureUserVisibilityMin = -1f;
        LastCaptureUserVisibilityMax = -1f;
        LastCaptureTargetVisibilityRatio = -1f;

        for (int i = 0; i < captureCount; i++)
        {
            CameraNode node    = sortedNodes[i];
            Camera     nodeCam = node.GetComponentInChildren<Camera>(includeInactive: true);
            if (nodeCam == null)
            {
                Debug.LogWarning($"[VCB] No Camera under '{node.nodeName}'.");
                continue;
            }

            nodeCam.fieldOfView = node.fieldOfView;
            float userVisibility = EvaluateUserVisibility(nodeCam, user);
            float targetVisibility = EvaluateTargetVisibility(nodeCam, user);
            userVisibilityValues.Add(userVisibility);
            if (targetVisibility >= 0f)
                targetVisibilityValues.Add(targetVisibility);

            for (int b = 0; b < BURST_COUNT; b++)
            {
                if (b > 0) yield return new WaitForSeconds(BURST_INTERVAL);

                RenderTexture rt = new RenderTexture(RENDER_WIDTH, RENDER_HEIGHT, 24);
                nodeCam.targetTexture = rt;
                nodeCam.enabled       = true;
                nodeCam.Render();
                nodeCam.enabled       = false;
                nodeCam.targetTexture = null;

                RenderTexture.active = rt;
                var tex = new Texture2D(RENDER_WIDTH, RENDER_HEIGHT, TextureFormat.RGB24, false);
                tex.ReadPixels(new Rect(0, 0, RENDER_WIDTH, RENDER_HEIGHT), 0, 0);
                tex.Apply();
                RenderTexture.active = null;

                imageList.Add(Convert.ToBase64String(tex.EncodeToPNG()));
                nodeNames.Add($"{node.nodeName}_b{b}");
                nodeScores.Add(node.lastScore);

                rt.Release();
                Destroy(tex);
            }
        }

        LastCaptureUserVisibilityMean = Average(userVisibilityValues);
        LastCaptureUserVisibilityMin = Minimum(userVisibilityValues);
        LastCaptureUserVisibilityMax = Maximum(userVisibilityValues);
        LastCaptureTargetVisibilityRatio = targetVisibilityValues.Count > 0
            ? Average(targetVisibilityValues) : -1f;
        Debug.Log($"[VCBVisibility] {user.userID} | {activity} | "
                + $"userMean={LastCaptureUserVisibilityMean:F3} "
                + $"userMin={LastCaptureUserVisibilityMin:F3} "
                + $"userMax={LastCaptureUserVisibilityMax:F3} "
                + $"target={LastCaptureTargetVisibilityRatio:F3} "
                + $"occlusion={FunctionalDailyLifeScenario.CurrentOcclusionFraction:F2}");

        if (imageList.Count == 0)
        {
            Debug.LogWarning($"[VCB] No images for {user.userID} | {activity}.");
            yield break;
        }

        if (user.HasInteractionContext &&
            user.interactionPhase == "post_transfer" &&
            user.objectTransferSucceeded)
        {
            string captureDir = Path.GetFullPath(Path.Combine(
                Application.dataPath, "..", "HandoverCaptures"));
            Directory.CreateDirectory(captureDir);
            string capturePath = Path.Combine(
                captureDir,
                $"{user.interactionId}-{user.userID}-{activity}-camera-"
              + $"{DateTime.Now:yyyyMMdd-HHmmss}.png");
            File.WriteAllBytes(capturePath, Convert.FromBase64String(imageList[0]));
            Debug.Log($"[Handover] Camera screenshot saved: {capturePath}");
        }

        if (FunctionalDiningActivities.Contains(activity))
        {
            string captureDir = Path.GetFullPath(Path.Combine(
                Application.dataPath, "..", "DiningCaptures"));
            Directory.CreateDirectory(captureDir);
            for (int i = 0; i < imageList.Count; i++)
            {
                if (i >= nodeNames.Count || !nodeNames[i].EndsWith("_b0")) continue;
                string safeNodeName = nodeNames[i].Substring(
                    0, nodeNames[i].Length - 3).Replace(' ', '-');
                string capturePath = Path.Combine(
                    captureDir,
                    $"{DateTime.Now:yyyyMMdd-HHmmssfff}-{user.userID}-{activity}-"
                  + $"{safeNodeName}.png");
                File.WriteAllBytes(capturePath, Convert.FromBase64String(imageList[i]));
                Debug.Log($"[FunctionalDining] Evidence screenshot saved: {capturePath}");
            }
        }

        if (FunctionalDailyLifeActivities.Contains(activity))
        {
            string runId = string.IsNullOrEmpty(FunctionalDailyLifeScenario.CurrentRunId)
                ? DateTime.Now.ToString("yyyyMMdd-HHmmssfff")
                : FunctionalDailyLifeScenario.CurrentRunId;
            string captureDir = Path.GetFullPath(Path.Combine(
                Application.dataPath, "..", "DailyLifeCaptures", runId));
            Directory.CreateDirectory(captureDir);
            for (int i = 0; i < imageList.Count; i++)
            {
                if (i >= nodeNames.Count || !nodeNames[i].EndsWith("_b0")) continue;
                string safeNodeName = nodeNames[i].Substring(
                    0, nodeNames[i].Length - 3).Replace(' ', '-');
                string safeActivity = activity.Replace(' ', '-');
                string capturePath = Path.Combine(
                    captureDir,
                    $"{DateTime.Now:HHmmssfff}-{user.userID}-{safeActivity}-"
                  + $"{safeNodeName}.png");
                File.WriteAllBytes(capturePath, Convert.FromBase64String(imageList[i]));
                Debug.Log($"[FunctionalDailyLife] Evidence screenshot saved: {capturePath}");
            }
        }

        if (FunctionalFridgeActivities.Contains(activity) &&
            !string.IsNullOrEmpty(ExperimentRunner.CurrentFridgeTestRunId))
        {
            string captureDir = Path.GetFullPath(Path.Combine(
                Application.dataPath, "..", "FridgeDoorCaptures",
                ExperimentRunner.CurrentFridgeTestRunId));
            Directory.CreateDirectory(captureDir);
            for (int i = 0; i < imageList.Count; i++)
            {
                if (i >= nodeNames.Count || !nodeNames[i].EndsWith("_b0")) continue;
                string safeNodeName = nodeNames[i].Substring(
                    0, nodeNames[i].Length - 3).Replace(' ', '-');
                string capturePath = Path.Combine(
                    captureDir,
                    $"{DateTime.Now:HHmmssfff}-{activity}-{safeNodeName}.png");
                File.WriteAllBytes(capturePath, Convert.FromBase64String(imageList[i]));
                Debug.Log($"[FunctionalFridgeDoor] Evidence screenshot saved: {capturePath}");
            }
        }

        if (FunctionalMultiRoomActivities.Contains(activity) &&
            !string.IsNullOrEmpty(ExperimentRunner.CurrentMultiRoomRunId))
        {
            string captureDir = Path.GetFullPath(Path.Combine(
                Application.dataPath, "..", "MultiRoomCaptures",
                ExperimentRunner.CurrentMultiRoomRunId));
            Directory.CreateDirectory(captureDir);
            for (int i = 0; i < imageList.Count; i++)
            {
                if (i >= nodeNames.Count || !nodeNames[i].EndsWith("_b0")) continue;
                string safeNodeName = nodeNames[i].Substring(
                    0, nodeNames[i].Length - 3).Replace(' ', '-');
                string capturePath = Path.Combine(
                    captureDir,
                    $"{ExperimentRunner.CurrentMultiRoomStep:D2}-{activity}-"
                  + $"{safeNodeName}.png");
                File.WriteAllBytes(capturePath, Convert.FromBase64String(imageList[i]));
                Debug.Log($"[MultiRoomV6] Evidence screenshot saved: {capturePath}");
            }
        }

        yield return StartCoroutine(
            PostPredict(user, activity, imageList, nodeNames, nodeScores,
                        tCapture, snapshotExpMode, snapshotRoomName));
    }

    public IEnumerator ExecuteCaptureSequence(
        UserEntity user, CameraNode camNode, string activity)
    {
        yield return StartCoroutine(
            ExecuteMultiCapture(user, new List<CameraNode> { camNode }, activity));
    }

    IEnumerator PostPredict(
        UserEntity   user,
        string       activity,
        List<string> imageList,
        List<string> nodeNames,
        List<float>  nodeScores,
        string       tCapture,
        string       snapshotExpMode = "",
        string       snapshotRoomName = "")
    {
        string roomName = snapshotRoomName;
        if (string.IsNullOrEmpty(roomName) && nodeNames.Count > 0)
        {
            string firstName = nodeNames[0].Split('_')[0] + "_" + nodeNames[0].Split('_')[1];
            int    camIdx    = firstName.LastIndexOf("_Cam");
            roomName = camIdx > 0 ? firstName.Substring(0, camIdx) : firstName;
        }

        Vector3 pos = user.transform.position;
        Vector3 fwd = user.transform.forward;
        string objectInteractionAnchor = user.CurrentObjectInteractionAnchorName;
        string objectEventKind = user.PendingObjectEventKind;
        string objectEventName = user.PendingObjectEventName;

        var    sk       = user.GetComponent<SkeletonHelper>();
        string skelJson = sk != null ? sk.ToJsonFragment() : "";

        if (sk != null)
            Debug.Log($"[SKEL] {user.userID} | {activity} | "
                    + $"axis={sk.BodyAxisAngle():F1} knee={sk.KneeHipRatio():F2} "
                    + $"pitch={sk.HeadPitch():F1} r_h2h={sk.HandToHead(false):F3}");
        else
            Debug.LogWarning($"[SKEL] {user.userID} | SkeletonHelper NOT FOUND");

        string expModeField = !string.IsNullOrEmpty(ExperimentRunner.CurrentExperimentMode)
            ? $"\"experiment_mode\":\"{JsonUtil.Esc(ExperimentRunner.CurrentExperimentMode)}\"," : "";

        string systemModeField =
            $"\"system_mode\":\"{JsonUtil.Esc(ExperimentRunner.CurrentSystemMode)}\",";

        string virtualTimeFields =
              $"\"virtual_hour\":{ExperimentRunner.CurrentVirtualHour.ToString("F1", JsonUtil.Inv)},"
            + $"\"virtual_day\":{ExperimentRunner.CurrentVirtualDay},"
            + $"\"time_slot\":\"{JsonUtil.Esc(ExperimentRunner.CurrentTimeSlot)}\","
            + $"\"scenario_variant\":{FunctionalDailyLifeScenario.CurrentVariantId},"
            + $"\"scenario_variant_name\":\"{JsonUtil.Esc(FunctionalDailyLifeScenario.CurrentVariantName)}\","
            + $"\"scenario_run_id\":\"{JsonUtil.Esc(FunctionalDailyLifeScenario.CurrentRunId)}\",";
        virtualTimeFields +=
              $"\"scenario_environment_profile\":\"{JsonUtil.Esc(FunctionalDailyLifeScenario.CurrentEnvironmentProfile)}\","
            + $"\"scenario_light_intensity_multiplier\":{FunctionalDailyLifeScenario.CurrentLightIntensityMultiplier.ToString("F2", JsonUtil.Inv)},"
            + $"\"scenario_occlusion_fraction\":{FunctionalDailyLifeScenario.CurrentOcclusionFraction.ToString("F2", JsonUtil.Inv)},"
            + $"\"scenario_stance_forward_offset\":{FunctionalDailyLifeScenario.CurrentStanceForwardOffset.ToString("F3", JsonUtil.Inv)},"
            + $"\"navigation_error\":{FunctionalDailyLifeScenario.CurrentNavigationError.ToString("F3", JsonUtil.Inv)},"
            + $"\"interaction_reach_distance\":{FunctionalDailyLifeScenario.CurrentInteractionReachDistance.ToString("F3", JsonUtil.Inv)},"
            + $"\"body_collision_count\":{FunctionalDailyLifeScenario.CurrentBodyCollisionCount},"
            + $"\"ergonomic_pass\":{(FunctionalDailyLifeScenario.CurrentErgonomicPass ? "true" : "false")},"
            + $"\"user_visibility_mean\":{LastCaptureUserVisibilityMean.ToString("F3", JsonUtil.Inv)},"
            + $"\"user_visibility_min\":{LastCaptureUserVisibilityMin.ToString("F3", JsonUtil.Inv)},"
            + $"\"user_visibility_max\":{LastCaptureUserVisibilityMax.ToString("F3", JsonUtil.Inv)},"
            + $"\"interaction_target_visibility_ratio\":{LastCaptureTargetVisibilityRatio.ToString("F3", JsonUtil.Inv)},";
        virtualTimeFields +=
              $"\"fridge_test_run_id\":\"{JsonUtil.Esc(ExperimentRunner.CurrentFridgeTestRunId)}\","
            + $"\"fridge_test_variant\":{ExperimentRunner.CurrentFridgeTestVariant},"
            + $"\"fridge_test_variant_name\":\"{JsonUtil.Esc(ExperimentRunner.CurrentFridgeTestVariantName)}\","
            + $"\"fridge_door_target_angle\":{user.LastFridgeDoorTargetAngle.ToString("F2", JsonUtil.Inv)},"
            + $"\"fridge_door_achieved_angle\":{user.CurrentFridgeDoorAngle.ToString("F2", JsonUtil.Inv)},"
            + $"\"fridge_door_minimum_clearance\":{user.LastFridgeDoorMinimumClearance.ToString("F3", JsonUtil.Inv)},"
            + $"\"fridge_door_blocked\":{(user.LastFridgeDoorBlocked ? "true" : "false")},"
            + $"\"interaction_placement_error\":{user.LastInteractionPlacementError.ToString("F3", JsonUtil.Inv)},";
        virtualTimeFields +=
              $"\"multi_room_run_id\":\"{JsonUtil.Esc(ExperimentRunner.CurrentMultiRoomRunId)}\","
            + $"\"multi_room_step\":{ExperimentRunner.CurrentMultiRoomStep},"
            + $"\"multi_room_step_count\":{ExperimentRunner.CurrentMultiRoomStepCount},"
            + $"\"multi_room_step_name\":\"{JsonUtil.Esc(ExperimentRunner.CurrentMultiRoomStepName)}\",";

        string posJson = $"\"user_pos\":{{\"x\":{pos.x.ToString("F3", JsonUtil.Inv)},"
                       + $"\"y\":{pos.y.ToString("F3", JsonUtil.Inv)},"
                       + $"\"z\":{pos.z.ToString("F3", JsonUtil.Inv)}}}";
        string fwdJson = $"\"user_forward\":{{\"x\":{fwd.x.ToString("F3", JsonUtil.Inv)},"
                       + $"\"y\":{fwd.y.ToString("F3", JsonUtil.Inv)},"
                       + $"\"z\":{fwd.z.ToString("F3", JsonUtil.Inv)}}}";

        string interactionFields = "";
        if (user.HasInteractionContext)
        {
            UserEntity partner = user.interactionPartner;
            Vector3 partnerPos = partner.transform.position;
            Vector3 partnerFwd = partner.transform.forward;
            interactionFields =
                  $",\"interaction_id\":\"{JsonUtil.Esc(user.interactionId)}\""
                + $",\"interaction_phase\":\"{JsonUtil.Esc(user.interactionPhase)}\""
                + $",\"expected_joint_action\":\"{JsonUtil.Esc(user.expectedJointAction)}\""
                + $",\"partner_user_id\":\"{JsonUtil.Esc(partner.userID)}\""
                + $",\"object_id\":\"{JsonUtil.Esc(user.interactionObjectId)}\""
                + $",\"object_owner_before\":\"{JsonUtil.Esc(user.objectOwnerBefore)}\""
                + $",\"object_owner_after\":\"{JsonUtil.Esc(user.objectOwnerAfter)}\""
                + $",\"object_transfer_success\":{(user.objectTransferSucceeded ? "true" : "false")}"
                + $",\"partner_distance\":{user.InteractionPartnerDistance().ToString("F3", JsonUtil.Inv)}"
                + $",\"hands_distance\":{user.InteractionHandsDistance().ToString("F3", JsonUtil.Inv)}"
                + $",\"hands_close\":{(user.InteractionHandsClose() ? "true" : "false")}"
                + $",\"facing_partner\":{(user.FacesInteractionPartner() ? "true" : "false")}"
                + $",\"facing_each_other\":{(user.FacesEachOther() ? "true" : "false")}"
                + $",\"partner_pos\":{{\"x\":{partnerPos.x.ToString("F3", JsonUtil.Inv)},"
                + $"\"y\":{partnerPos.y.ToString("F3", JsonUtil.Inv)},"
                + $"\"z\":{partnerPos.z.ToString("F3", JsonUtil.Inv)}}}"
                + $",\"partner_forward\":{{\"x\":{partnerFwd.x.ToString("F3", JsonUtil.Inv)},"
                + $"\"y\":{partnerFwd.y.ToString("F3", JsonUtil.Inv)},"
                + $"\"z\":{partnerFwd.z.ToString("F3", JsonUtil.Inv)}}}";
        }

        string json = "{"
            + $"\"userID\":\"{JsonUtil.Esc(user.userID)}\","
            + $"\"activity\":\"{JsonUtil.Esc(activity)}\","
            + $"\"room_name\":\"{JsonUtil.Esc(roomName)}\","
            + $"\"t_capture\":\"{tCapture}\","
            + virtualTimeFields
            + expModeField
            + systemModeField
            + $"\"tv_on\":{(_tvOn ? "true" : "false")},"
            + skelJson
            + $"\"image_count\":{imageList.Count},"
            + $"\"image_list\":{StrArrayJson(imageList)},"
            + $"\"source_nodes\":{StrArrayJson(nodeNames)},"
            + $"\"node_scores\":{FloatArrayJson(nodeScores)},"
            + posJson + ","
            + fwdJson
            + $",\"interaction_anchor\":\"{JsonUtil.Esc(objectInteractionAnchor)}\""
            + $",\"object_event_kind\":\"{JsonUtil.Esc(objectEventKind)}\""
            + $",\"object_event_object\":\"{JsonUtil.Esc(objectEventName)}\""
            + interactionFields
            + "}";

        using var req = new UnityWebRequest(PREDICT_URL, "POST");
        byte[] body = System.Text.Encoding.UTF8.GetBytes(json);
        req.uploadHandler   = new UploadHandlerRaw(body);
        req.downloadHandler = new DownloadHandlerBuffer();
        req.SetRequestHeader("Content-Type", "application/json");
        req.timeout = 120;
        yield return req.SendWebRequest();
        user.ConsumePendingObjectEvent();

        if (req.result == UnityWebRequest.Result.Success)
            Debug.Log($"[VCB] ok | {user.userID} | {activity} | "
                    + $"day={ExperimentRunner.CurrentVirtualDay} "
                    + $"slot={ExperimentRunner.CurrentTimeSlot} "
                    + $"tv={_tvOn} system={ExperimentRunner.CurrentSystemMode}");
        else
            Debug.LogWarning($"[VCB] failed: {req.error} | {user.userID} | {activity}");
    }

    static string StrArrayJson(List<string> list)
    {
        var sb = new System.Text.StringBuilder("[");
        for (int i = 0; i < list.Count; i++)
        {
            if (i > 0) sb.Append(',');
            sb.Append('"').Append(JsonUtil.Esc(list[i])).Append('"');
        }
        return sb.Append(']').ToString();
    }

    static string FloatArrayJson(List<float> list)
    {
        var parts = new List<string>();
        foreach (var f in list) parts.Add(f.ToString("F4", JsonUtil.Inv));
        return "[" + string.Join(",", parts) + "]";
    }

    static float EvaluateUserVisibility(Camera camera, UserEntity user)
    {
        if (camera == null || user == null) return -1f;
        Renderer[] renderers = user.GetComponentsInChildren<Renderer>(true);
        if (renderers.Length == 0) return -1f;
        Bounds bounds = renderers[0].bounds;
        for (int i = 1; i < renderers.Length; i++)
            bounds.Encapsulate(renderers[i].bounds);

        Vector3 center = bounds.center;
        Vector3 extents = bounds.extents;
        Vector3[] samples =
        {
            center,
            center + Vector3.up * extents.y,
            center - Vector3.up * extents.y,
            center + Vector3.right * extents.x,
            center - Vector3.right * extents.x,
            center + Vector3.forward * extents.z,
            center - Vector3.forward * extents.z,
            center + new Vector3(extents.x, extents.y * 0.45f, 0f),
            center + new Vector3(-extents.x, extents.y * 0.45f, 0f),
        };

        int visible = 0;
        foreach (Vector3 sample in samples)
        {
            if (!IsProjected(camera, sample)) continue;
            if (HasLineOfSight(camera.transform.position, sample, user.transform))
                visible++;
        }
        return visible / (float)samples.Length;
    }

    static float EvaluateTargetVisibility(Camera camera, UserEntity user)
    {
        Transform target = user != null
            ? user.CurrentObjectInteractionAnchorTransform : null;
        if (camera == null || target == null) return -1f;
        Vector3 point = target.position;
        if (!IsProjected(camera, point)) return 0f;
        return HasLineOfSight(camera.transform.position, point, target) ? 1f : 0f;
    }

    static bool IsProjected(Camera camera, Vector3 point)
    {
        Vector3 viewport = camera.WorldToViewportPoint(point);
        return viewport.z > camera.nearClipPlane
            && viewport.x >= 0f && viewport.x <= 1f
            && viewport.y >= 0f && viewport.y <= 1f;
    }

    static bool HasLineOfSight(Vector3 origin, Vector3 point, Transform acceptedRoot)
    {
        Vector3 delta = point - origin;
        float distance = delta.magnitude;
        if (distance <= 0.001f) return true;
        RaycastHit hit;
        if (!Physics.Raycast(
                origin, delta / distance, out hit, distance,
                ~0, QueryTriggerInteraction.Collide))
            return true;
        if (acceptedRoot != null &&
            (hit.transform == acceptedRoot
             || hit.transform.IsChildOf(acceptedRoot)
             || acceptedRoot.IsChildOf(hit.transform)))
            return true;
        return hit.distance >= distance - 0.15f;
    }

    static float Average(List<float> values)
    {
        if (values == null || values.Count == 0) return -1f;
        float total = 0f;
        foreach (float value in values) total += value;
        return total / values.Count;
    }

    static float Minimum(List<float> values)
    {
        if (values == null || values.Count == 0) return -1f;
        float result = values[0];
        for (int i = 1; i < values.Count; i++)
            result = Mathf.Min(result, values[i]);
        return result;
    }

    static float Maximum(List<float> values)
    {
        if (values == null || values.Count == 0) return -1f;
        float result = values[0];
        for (int i = 1; i < values.Count; i++)
            result = Mathf.Max(result, values[i]);
        return result;
    }
}
