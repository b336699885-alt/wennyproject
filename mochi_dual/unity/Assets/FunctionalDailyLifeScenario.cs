using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Object-grounded daily-life routines for the generated FunctionalHome_V2 scene.
/// Every semantic label in this scenario is paired with visible hand contact,
/// prop motion, or an observable environment state change.
/// </summary>
public class FunctionalDailyLifeScenario : MonoBehaviour
{
    public static string CurrentRunId { get; private set; } = "";
    public static int CurrentVariantId { get; private set; }
    public static string CurrentVariantName { get; private set; } = "baseline";
    public static string CurrentEnvironmentProfile { get; private set; } = "standard";
    public static float CurrentLightIntensityMultiplier { get; private set; } = 1f;
    public static float CurrentOcclusionFraction { get; private set; }
    public static float CurrentStanceForwardOffset { get; private set; }
    public static float CurrentNavigationError { get; private set; } = -1f;
    public static float CurrentInteractionReachDistance { get; private set; } = -1f;
    public static int CurrentBodyCollisionCount { get; private set; }
    public static bool CurrentErgonomicPass { get; private set; } = true;

    [Header("Runtime References")]
    public ExperimentRunner runner;
    public UserEntity user;
    public StaticCameraManager cameraManager;

    [Header("Navigation Spots")]
    public Transform sinkApproachSpot;
    public Transform prepApproachSpot;
    public Transform dishRackApproachSpot;

    [Header("Sink Targets")]
    public Transform faucetTarget;
    public Transform sinkHandTarget;
    public Transform soapTarget;
    public Transform towelTarget;
    public Transform dirtyPlateTarget;
    public Transform dishRackTarget;
    public Transform spongeRestTarget;
    public Transform sinkWaterStart;
    public Transform sinkWaterEnd;

    [Header("Food Preparation Targets")]
    public Transform cuttingBoardTarget;
    public Transform knifeRestTarget;
    public Transform servingPlateTarget;
    public Transform teaKettleRestTarget;
    public Transform teaKettleGripTarget;
    public Transform teaCupTarget;
    public Transform teaBagTarget;

    [Header("Counter Cleaning Targets")]
    public Transform cleaningSprayTarget;
    public Transform cleaningClothTarget;
    public Transform counterWipeTarget;
    public Transform cleaningSprayLandingTarget;

    [Header("Interactive Props")]
    public GameObject sinkWaterObject;
    public GameObject towelObject;
    public GameObject appleObject;
    public GameObject applePieceA;
    public GameObject applePieceB;
    public GameObject knifeObject;
    public GameObject servingPlateObject;
    public GameObject dirtyPlateObject;
    public GameObject spongeObject;
    public GameObject teaKettleObject;
    public GameObject teaCupObject;
    public GameObject teaContainerObject;
    public GameObject cleaningSprayObject;
    public GameObject cleaningClothObject;

    [Min(0.4f)] public float stepHoldDuration = 1.0f;

    public int CompletedSteps { get; private set; }
    public int SkippedSteps { get; private set; }

    sealed class PropPose
    {
        public Transform parent;
        public Vector3 localPosition;
        public Quaternion localRotation;
        public Vector3 localScale;
        public bool active;
    }

    sealed class WorldPose
    {
        public Vector3 position;
        public Quaternion rotation;
    }

    sealed class LightPose
    {
        public float intensity;
        public Color color;
        public bool enabled;
    }

    struct VariantPreset
    {
        public string name;
        public Vector3 sinkApproachOffset;
        public Vector3 prepApproachOffset;
        public Vector3 sinkTargetOffset;
        public Vector3 prepTargetOffset;
        public Vector3 cameraOffset;
        public float cameraYaw;
        public float cameraFovDelta;
        public bool applyLighting;
        public float lightIntensityMultiplier;
        public Color lightColor;
        public Color ambientColor;
        public float occlusionFraction;
        public float occluderSide;
        public float approachForwardOffset;
    }

    readonly Dictionary<GameObject, PropPose> _initialPoses =
        new Dictionary<GameObject, PropPose>();
    readonly Dictionary<Transform, WorldPose> _initialVariantTransforms =
        new Dictionary<Transform, WorldPose>();
    readonly Dictionary<Camera, float> _initialCameraFovs =
        new Dictionary<Camera, float>();
    readonly Dictionary<Light, LightPose> _initialLights =
        new Dictionary<Light, LightPose>();
    Color _initialAmbientLight;
    bool _ambientLightCached;
    GameObject _runtimeOccluder;
    float _currentOccluderSide;
    float _pendingStepReachDistance = -1f;
    readonly HashSet<string> _qualityFailedSteps = new HashSet<string>();

    const float BodyClearanceRadius = 0.23f;
    const float MaximumNavigationError = 0.20f;
    const float MaximumInteractionReach = 0.72f;

    public bool IsConfigured(out string missing)
    {
        var missingNames = new List<string>();
        Require(runner, "runner", missingNames);
        Require(user, "user", missingNames);
        Require(sinkApproachSpot, "sinkApproachSpot", missingNames);
        Require(prepApproachSpot, "prepApproachSpot", missingNames);
        Require(dishRackApproachSpot, "dishRackApproachSpot", missingNames);
        Require(faucetTarget, "faucetTarget", missingNames);
        Require(sinkHandTarget, "sinkHandTarget", missingNames);
        Require(soapTarget, "soapTarget", missingNames);
        Require(towelTarget, "towelTarget", missingNames);
        Require(dirtyPlateTarget, "dirtyPlateTarget", missingNames);
        Require(dishRackTarget, "dishRackTarget", missingNames);
        Require(spongeRestTarget, "spongeRestTarget", missingNames);
        Require(sinkWaterStart, "sinkWaterStart", missingNames);
        Require(sinkWaterEnd, "sinkWaterEnd", missingNames);
        Require(cuttingBoardTarget, "cuttingBoardTarget", missingNames);
        Require(knifeRestTarget, "knifeRestTarget", missingNames);
        Require(servingPlateTarget, "servingPlateTarget", missingNames);
        Require(teaKettleRestTarget, "teaKettleRestTarget", missingNames);
        Require(teaKettleGripTarget, "teaKettleGripTarget", missingNames);
        Require(teaCupTarget, "teaCupTarget", missingNames);
        Require(teaBagTarget, "teaBagTarget", missingNames);
        Require(cleaningSprayTarget, "cleaningSprayTarget", missingNames);
        Require(cleaningClothTarget, "cleaningClothTarget", missingNames);
        Require(counterWipeTarget, "counterWipeTarget", missingNames);
        Require(cleaningSprayLandingTarget, "cleaningSprayLandingTarget", missingNames);
        Require(sinkWaterObject, "sinkWaterObject", missingNames);
        Require(towelObject, "towelObject", missingNames);
        Require(appleObject, "appleObject", missingNames);
        Require(applePieceA, "applePieceA", missingNames);
        Require(applePieceB, "applePieceB", missingNames);
        Require(knifeObject, "knifeObject", missingNames);
        Require(servingPlateObject, "servingPlateObject", missingNames);
        Require(dirtyPlateObject, "dirtyPlateObject", missingNames);
        Require(spongeObject, "spongeObject", missingNames);
        Require(teaKettleObject, "teaKettleObject", missingNames);
        Require(teaCupObject, "teaCupObject", missingNames);
        Require(teaContainerObject, "teaContainerObject", missingNames);
        Require(cleaningSprayObject, "cleaningSprayObject", missingNames);
        Require(cleaningClothObject, "cleaningClothObject", missingNames);
        missing = string.Join(", ", missingNames);
        return missingNames.Count == 0;
    }

    static void Require(UnityEngine.Object value, string name, List<string> missing)
    {
        if (value == null) missing.Add(name);
    }

    public IEnumerator Run()
    {
        yield return Run(0);
    }

    public IEnumerator Run(int variantId)
    {
        CompletedSteps = 0;
        SkippedSteps = 0;
        _qualityFailedSteps.Clear();
        _pendingStepReachDistance = -1f;
        CurrentNavigationError = -1f;
        CurrentInteractionReachDistance = -1f;
        CurrentBodyCollisionCount = 0;
        CurrentErgonomicPass = true;
        string missing;
        if (!IsConfigured(out missing))
        {
            SkippedSteps = 45;
            Debug.LogError($"[FunctionalDailyLife] Missing configuration: {missing}");
            yield break;
        }

        CacheInitialPoses();
        CacheInitialVariantState();
        RestoreInitialPoses();
        RestoreInitialVariantState();
        ApplyVariant(variantId);
        ConfigureSinkWater();
        user.gameObject.SetActive(true);

        string runId = DateTime.UtcNow.ToString("yyyyMMdd-HHmmssfff")
            + $"-v{CurrentVariantId}";
        CurrentRunId = runId;
        Debug.Log($"[FunctionalDailyLife] START id={runId} expectedSteps=45 "
                + $"variant={CurrentVariantName}");

        yield return StartCoroutine(RunHandwashingRoutine());
        yield return StartCoroutine(RunCounterCleaningRoutine());
        yield return StartCoroutine(RunTeaPreparationRoutine());
        yield return StartCoroutine(RunFruitPreparationRoutine());
        yield return StartCoroutine(RunDishwashingRoutine());

        SetSinkWater(false);
        HideRuntimeOccluder();
        user.EndObjectInteractionReach();
        user.EndTwoHandCarry();
        user.EndInteractionPose();
        RestoreInitialPoses();
        RestoreInitialVariantState();
        Debug.Log($"[FunctionalDailyLife] COMPLETE id={runId} "
                + $"variant={CurrentVariantName} "
                + $"success={CompletedSteps} skip={SkippedSteps}");
    }

    IEnumerator RunHandwashingRoutine()
    {
        Debug.Log("[FunctionalDailyLife] ROUTINE Handwashing START");
        yield return StartCoroutine(MoveUserTo(sinkApproachSpot));

        yield return StartCoroutine(RunReachStep(
            "TurningOnFaucet", "Opening", faucetTarget,
            faucetTarget.position, 7.80f, () => SetSinkWater(true)));

        yield return StartCoroutine(RunTwoHandStep(
            "WettingHands", sinkHandTarget.position + Vector3.up * 0.08f,
            7.82f, "Standing"));

        yield return StartCoroutine(RunReachStep(
            "ApplyingSoap", "PickingUp", soapTarget,
            soapTarget.position, 7.84f, null));

        Vector3 scrubCenter = user.transform.position + user.transform.forward * 0.30f
            + Vector3.up * 1.15f;
        yield return StartCoroutine(RunTwoHandStep(
            "ScrubbingHands", scrubCenter, 7.86f, "Standing"));

        yield return StartCoroutine(RunTwoHandStep(
            "RinsingHands", sinkHandTarget.position + Vector3.up * 0.05f,
            7.88f, "Standing"));

        yield return StartCoroutine(RunReachStep(
            "TurningOffFaucet", "Opening", faucetTarget,
            faucetTarget.position, 7.90f, () => SetSinkWater(false)));

        yield return StartCoroutine(PickUpProp(
            towelObject, towelTarget, "TakingTowel", 7.92f, Quaternion.identity));
        user.BeginInteractionPose("DryingHands", "Standing");
        user.BeginTwoHandCarry(scrubCenter, 0.055f);
        _pendingStepReachDistance = Vector3.Distance(
            user.transform.position + Vector3.up * 1.35f, scrubCenter);
        yield return StartCoroutine(CaptureStep("DryingHands", 7.94f, "sink"));
        user.EndTwoHandCarry();
        user.EndInteractionPose();
        yield return StartCoroutine(PlaceProp(
            towelObject, towelTarget, "ReturningTowel", 7.96f));
        towelObject.SetActive(false);

        Debug.Log("[FunctionalDailyLife] ROUTINE Handwashing COMPLETE");
    }

    IEnumerator RunFruitPreparationRoutine()
    {
        Debug.Log("[FunctionalDailyLife] ROUTINE FruitPreparation START");
        servingPlateObject.SetActive(true);
        yield return StartCoroutine(MoveUserTo(prepApproachSpot));

        yield return StartCoroutine(PickUpProp(
            appleObject, appleObject.transform, "PickingUpApple", 10.00f,
            Quaternion.identity));

        yield return StartCoroutine(MoveUserTo(sinkApproachSpot));
        SetSinkWater(true);
        user.BeginInteractionPose("WashingApple", "Standing");
        user.BeginObjectInteractionReach(
            sinkHandTarget, sinkHandTarget.position + Vector3.up * 0.07f);
        yield return StartCoroutine(RotateHeldProp(appleObject, 0.75f, 130f));
        _pendingStepReachDistance = user.CurrentObjectInteractionReachDistance();
        yield return StartCoroutine(CaptureStep("WashingApple", 10.05f, "sink"));
        user.EndObjectInteractionReach();
        user.EndInteractionPose();
        SetSinkWater(false);

        yield return StartCoroutine(MoveUserTo(prepApproachSpot));
        yield return StartCoroutine(PlaceProp(
            appleObject, cuttingBoardTarget, "PlacingAppleOnBoard", 10.10f));

        yield return StartCoroutine(PickUpProp(
            knifeObject, knifeRestTarget, "PickingUpKnife", 10.12f,
            Quaternion.Euler(0f, 0f, 90f)));

        user.BeginInteractionPose("CuttingFruit", "Cooking");
        user.BeginObjectInteractionReach(
            cuttingBoardTarget, cuttingBoardTarget.position + Vector3.up * 0.11f);
        yield return StartCoroutine(AnimateChopping(knifeObject, 4));
        appleObject.SetActive(false);
        ShowApplePiecesAt(cuttingBoardTarget.position);
        _pendingStepReachDistance = user.CurrentObjectInteractionReachDistance();
        yield return StartCoroutine(CaptureStep("CuttingFruit", 10.15f, "prep"));
        user.EndObjectInteractionReach();
        user.EndInteractionPose();

        yield return StartCoroutine(PlaceProp(
            knifeObject, knifeRestTarget, "PuttingKnifeDown", 10.17f));

        user.BeginInteractionPose("PlatingFruit", "PuttingDown");
        yield return StartCoroutine(MovePropToTarget(
            applePieceA, servingPlateTarget, new Vector3(-0.055f, 0.035f, 0f), 0.35f));
        yield return StartCoroutine(MovePropToTarget(
            applePieceB, servingPlateTarget, new Vector3(0.055f, 0.035f, 0f), 0.35f));
        yield return StartCoroutine(user.RecordHeldObjectPutdown("FunctionalApplePieces"));
        _pendingStepReachDistance = Vector3.Distance(
            user.transform.position + Vector3.up * 1.35f,
            servingPlateTarget.position);
        yield return StartCoroutine(CaptureStep("PlatingFruit", 10.20f, "prep"));
        user.EndInteractionPose();

        Debug.Log("[FunctionalDailyLife] ROUTINE FruitPreparation COMPLETE");
    }

    IEnumerator RunCounterCleaningRoutine()
    {
        Debug.Log("[FunctionalDailyLife] ROUTINE CounterCleaning START");
        cleaningSprayObject.SetActive(true);
        cleaningClothObject.SetActive(true);
        yield return StartCoroutine(MoveUserTo(prepApproachSpot));

        yield return StartCoroutine(PickUpProp(
            cleaningSprayObject, cleaningSprayTarget,
            "PickingUpCleaningSpray", 8.00f, Quaternion.identity));

        runner.SetFunctionalScenarioTime(8.03f);
        user.BeginInteractionPose("SprayingCounter", "Standing");
        bool sprayActive = user.BeginObjectInteractionReach(
            counterWipeTarget, counterWipeTarget.position + Vector3.up * 0.07f);
        yield return new WaitForSeconds(0.35f);
        float sprayReach = user.CurrentObjectInteractionReachDistance();
        float sprayLength = SetPropPourStream(
            cleaningSprayObject, cleaningSprayLandingTarget.gameObject, true);
        bool sprayPass = sprayActive && sprayReach >= 0f && sprayReach <= 0.72f
            && sprayLength >= 0.08f && sprayLength <= 0.80f;
        Debug.Log($"[DailyLifeCleaning] action=SprayingCounter "
                + $"reach={sprayReach:F3}m sprayLength={sprayLength:F3}m "
                + $"result={(sprayPass ? "PASS" : "FAIL")}");
        _pendingStepReachDistance = sprayReach;
        yield return StartCoroutine(CaptureStep("SprayingCounter", 8.03f, "prep"));
        if (!sprayPass)
            MarkQualityFailure("SprayingCounter",
                $"reach={sprayReach:F3}m sprayLength={sprayLength:F3}m");
        SetPropPourStream(cleaningSprayObject, cleaningSprayLandingTarget.gameObject, false);
        user.EndObjectInteractionReach();
        user.EndInteractionPose();

        yield return StartCoroutine(PlaceProp(
            cleaningSprayObject, cleaningSprayTarget,
            "ReturningCleaningSpray", 8.06f));

        yield return StartCoroutine(PickUpProp(
            cleaningClothObject, cleaningClothTarget,
            "PickingUpCleaningCloth", 8.09f, Quaternion.identity));

        runner.SetFunctionalScenarioTime(8.12f);
        user.BeginInteractionPose("WipingCounter", "Standing");
        bool wipeActive = user.BeginObjectInteractionReach(
            counterWipeTarget, counterWipeTarget.position + Vector3.up * 0.04f);
        yield return StartCoroutine(AnimateScrubbing(cleaningClothObject, 5));
        float wipeReach = user.CurrentObjectInteractionReachDistance();
        bool wipePass = wipeActive && wipeReach >= 0f && wipeReach <= 0.72f;
        Debug.Log($"[DailyLifeCleaning] action=WipingCounter "
                + $"reach={wipeReach:F3}m result={(wipePass ? "PASS" : "FAIL")}");
        _pendingStepReachDistance = wipeReach;
        yield return StartCoroutine(CaptureStep("WipingCounter", 8.12f, "prep"));
        if (!wipePass) MarkQualityFailure("WipingCounter", $"reach={wipeReach:F3}m");
        user.EndObjectInteractionReach();
        user.EndInteractionPose();

        yield return StartCoroutine(MoveUserTo(sinkApproachSpot));
        SetSinkWater(true);
        runner.SetFunctionalScenarioTime(8.15f);
        user.BeginInteractionPose("RinsingCleaningCloth", "Standing");
        bool rinseActive = user.BeginObjectInteractionReach(
            sinkHandTarget, sinkHandTarget.position + Vector3.up * 0.06f);
        yield return StartCoroutine(RotateHeldProp(cleaningClothObject, 0.70f, 45f));
        float rinseReach = user.CurrentObjectInteractionReachDistance();
        bool rinsePass = rinseActive && rinseReach >= 0f && rinseReach <= 0.72f;
        Debug.Log($"[DailyLifeCleaning] action=RinsingCleaningCloth "
                + $"reach={rinseReach:F3}m result={(rinsePass ? "PASS" : "FAIL")}");
        _pendingStepReachDistance = rinseReach;
        yield return StartCoroutine(CaptureStep("RinsingCleaningCloth", 8.15f, "sink"));
        if (!rinsePass)
            MarkQualityFailure("RinsingCleaningCloth", $"reach={rinseReach:F3}m");
        user.EndObjectInteractionReach();
        user.EndInteractionPose();
        SetSinkWater(false);

        yield return StartCoroutine(RunTwoHandStep(
            "WringingCleaningCloth", sinkHandTarget.position + Vector3.up * 0.10f,
            8.18f, "Standing"));

        yield return StartCoroutine(MoveUserTo(prepApproachSpot));
        yield return StartCoroutine(PlaceProp(
            cleaningClothObject, cleaningClothTarget,
            "ReturningCleaningCloth", 8.21f));
        cleaningSprayObject.SetActive(false);
        cleaningClothObject.SetActive(false);

        Debug.Log("[FunctionalDailyLife] ROUTINE CounterCleaning COMPLETE");
    }

    IEnumerator RunTeaPreparationRoutine()
    {
        Debug.Log("[FunctionalDailyLife] ROUTINE TeaPreparation START");
        teaKettleObject.SetActive(true);
        teaCupObject.SetActive(true);
        teaContainerObject.SetActive(true);
        yield return StartCoroutine(MoveUserTo(prepApproachSpot));

        yield return StartCoroutine(PickUpProp(
            teaKettleObject, teaKettleObject.transform, "PickingUpTeaKettle", 8.30f,
            Quaternion.Euler(0f, 0f, 0f), teaKettleGripTarget));

        yield return StartCoroutine(MoveUserTo(sinkApproachSpot));
        yield return StartCoroutine(RunReachStep(
            "TurningOnFaucetForKettle", "Opening", faucetTarget,
            faucetTarget.position, 8.32f, () => SetSinkWater(true)));

        user.BeginInteractionPose("FillingTeaKettle", "Standing");
        user.BeginObjectInteractionReach(
            sinkHandTarget, sinkHandTarget.position + Vector3.up * 0.07f);
        yield return StartCoroutine(RotateHeldPropAroundGrip(
            teaKettleObject, teaKettleGripTarget, 0.65f, 25f));
        float fillReach = user.CurrentObjectInteractionReachDistance();
        bool fillPass = fillReach >= 0f && fillReach <= 0.72f;
        Debug.Log($"[DailyLifeIK] action=FillingTeaKettle reach={fillReach:F3}m "
                + $"result={(fillPass ? "PASS" : "FAIL")}");
        _pendingStepReachDistance = fillReach;
        yield return StartCoroutine(CaptureStep("FillingTeaKettle", 8.34f, "sink"));
        if (!fillPass) MarkQualityFailure(
            "FillingTeaKettle", $"reach={fillReach:F3}m");
        user.EndObjectInteractionReach();
        user.EndInteractionPose();

        yield return StartCoroutine(RunReachStep(
            "TurningOffFaucetAfterKettle", "Opening", faucetTarget,
            faucetTarget.position, 8.36f, () => SetSinkWater(false)));

        yield return StartCoroutine(MoveUserTo(prepApproachSpot));
        yield return StartCoroutine(PlaceProp(
            teaKettleObject, teaKettleRestTarget, "PuttingFilledKettleDown", 8.38f));

        yield return StartCoroutine(RunReachStep(
            "AddingTeaBag", "PickingUp", teaBagTarget,
            teaBagTarget.position, 8.40f, null));

        yield return StartCoroutine(PickUpProp(
            teaKettleObject, teaKettleRestTarget, "PickingUpFilledKettle", 8.42f,
            Quaternion.identity, teaKettleGripTarget));

        runner.SetFunctionalScenarioTime(8.44f);
        user.BeginInteractionPose("PouringTea", "Cooking");
        Vector3 cupPosition = teaCupTarget.position;
        Vector3 towardUser = user.transform.position - cupPosition;
        towardUser.y = 0f;
        if (towardUser.sqrMagnitude < 0.001f) towardUser = -user.transform.forward;
        Vector3 pourHandTarget = cupPosition + towardUser.normalized * 0.20f
            + Vector3.up * 0.18f;
        user.BeginObjectInteractionReach(
            teaCupTarget, pourHandTarget);
        yield return new WaitForSeconds(0.22f);
        Transform pourHand = user.GetObjectInteractionHandTransform();
        Vector3 cupDirection = cupPosition - pourHand.position;
        if (cupDirection.sqrMagnitude < 0.001f)
            cupDirection = user.transform.forward;
        Quaternion cupFacing = Quaternion.LookRotation(
            cupDirection.normalized, Vector3.up) * Quaternion.Euler(0f, 90f, 0f);
        Quaternion ergonomicHandRotation = Quaternion.Slerp(
            pourHand.rotation, cupFacing, 0.35f);
        user.SetObjectInteractionHandRotation(ergonomicHandRotation, 0.55f);
        Debug.Log("[DailyLifeVisual] action=PouringTea "
                + "wristRotationControl=true weight=0.55");
        yield return new WaitForSeconds(0.18f);
        float pourReach = user.CurrentObjectInteractionReachDistance();
        bool pourPass = pourReach >= 0f && pourReach <= 0.72f;
        Debug.Log($"[DailyLifeIK] action=PouringTea reach={pourReach:F3}m "
                + $"result={(pourPass ? "PASS" : "FAIL")}");
        Quaternion kettlePourStart = teaKettleObject.transform.localRotation;
        yield return StartCoroutine(AnimateLocalRotationAroundGrip(
            teaKettleObject.transform, kettlePourStart,
            kettlePourStart * Quaternion.Euler(0f, 0f, -58f), 0.38f,
            teaKettleGripTarget));
        float streamLength = SetPropPourStream(
            teaKettleObject, teaCupObject, true);
        bool streamPass = streamLength >= 0.08f && streamLength <= 0.80f;
        Debug.Log($"[DailyLifeVisual] action=PouringTea "
                + $"streamLength={streamLength:F3}m "
                + $"result={(streamPass ? "PASS" : "FAIL")}");
        _pendingStepReachDistance = pourReach;
        yield return StartCoroutine(CaptureStep("PouringTea", 8.44f, "prep"));
        if (!streamPass || !pourPass)
            MarkQualityFailure(
                "PouringTea",
                $"reach={pourReach:F3}m streamLength={streamLength:F3}m");
        SetPropPourStream(teaKettleObject, teaCupObject, false);
        yield return StartCoroutine(AnimateLocalRotationAroundGrip(
            teaKettleObject.transform, teaKettleObject.transform.localRotation,
            kettlePourStart, 0.30f, teaKettleGripTarget));
        user.EndObjectInteractionReach();
        user.EndInteractionPose();

        yield return StartCoroutine(PlaceProp(
            teaKettleObject, teaKettleRestTarget, "ReturningTeaKettle", 8.46f));

        yield return StartCoroutine(PickUpProp(
            teaCupObject, teaCupTarget, "PickingUpTeaCup", 8.48f,
            Quaternion.identity));

        runner.SetFunctionalScenarioTime(8.50f);
        user.BeginInteractionPose("DrinkingTea", "Drinking");
        _pendingStepReachDistance = -1f;
        yield return StartCoroutine(CaptureStep("DrinkingTea", 8.50f, "prep"));
        user.EndInteractionPose();

        yield return StartCoroutine(PlaceProp(
            teaCupObject, teaCupTarget, "ReturningTeaCup", 8.52f));
        teaKettleObject.SetActive(false);
        teaCupObject.SetActive(false);
        teaContainerObject.SetActive(false);

        Debug.Log("[FunctionalDailyLife] ROUTINE TeaPreparation COMPLETE");
    }

    IEnumerator RunDishwashingRoutine()
    {
        Debug.Log("[FunctionalDailyLife] ROUTINE Dishwashing START");
        dirtyPlateObject.SetActive(true);
        spongeObject.SetActive(true);
        yield return StartCoroutine(MoveUserTo(sinkApproachSpot));

        yield return StartCoroutine(PickUpProp(
            dirtyPlateObject, dirtyPlateTarget, "PickingUpDirtyPlate", 13.50f,
            Quaternion.Euler(-90f, 0f, 0f)));

        yield return StartCoroutine(RunReachStep(
            "TurningOnFaucetForDishes", "Opening", faucetTarget,
            faucetTarget.position, 13.52f, () => SetSinkWater(true)));

        user.BeginInteractionPose("RinsingPlate", "Standing");
        user.BeginObjectInteractionReach(
            sinkHandTarget, sinkHandTarget.position + Vector3.up * 0.06f);
        _pendingStepReachDistance = user.CurrentObjectInteractionReachDistance();
        yield return StartCoroutine(CaptureStep("RinsingPlate", 13.54f, "sink"));
        user.EndObjectInteractionReach();
        user.EndInteractionPose();

        yield return StartCoroutine(PickUpProp(
            spongeObject, spongeRestTarget, "PickingUpSponge", 13.56f,
            Quaternion.identity));

        user.BeginInteractionPose("ScrubbingPlate", "Standing");
        user.BeginObjectInteractionReach(
            dirtyPlateTarget, sinkHandTarget.position + Vector3.up * 0.08f);
        yield return StartCoroutine(AnimateScrubbing(spongeObject, 5));
        _pendingStepReachDistance = user.CurrentObjectInteractionReachDistance();
        yield return StartCoroutine(CaptureStep("ScrubbingPlate", 13.58f, "sink"));
        user.EndObjectInteractionReach();
        user.EndInteractionPose();

        user.BeginInteractionPose("FinalRinsePlate", "Standing");
        user.BeginObjectInteractionReach(
            sinkHandTarget, sinkHandTarget.position + Vector3.up * 0.05f);
        _pendingStepReachDistance = user.CurrentObjectInteractionReachDistance();
        yield return StartCoroutine(CaptureStep("FinalRinsePlate", 13.60f, "sink"));
        user.EndObjectInteractionReach();
        user.EndInteractionPose();

        yield return StartCoroutine(PlaceProp(
            spongeObject, spongeRestTarget, "PuttingSpongeDown", 13.62f));

        yield return StartCoroutine(MoveUserTo(dishRackApproachSpot));
        yield return StartCoroutine(PlaceProp(
            dirtyPlateObject, dishRackTarget, "PuttingPlateInDishRack", 13.64f));

        yield return StartCoroutine(MoveUserTo(sinkApproachSpot));

        yield return StartCoroutine(RunReachStep(
            "TurningOffFaucetAfterDishes", "Opening", faucetTarget,
            faucetTarget.position, 13.66f, () => SetSinkWater(false)));

        Debug.Log("[FunctionalDailyLife] ROUTINE Dishwashing COMPLETE");
    }

    IEnumerator RunReachStep(
        string label, string animatorState, Transform anchor,
        Vector3 target, float virtualHour, Action atContact)
    {
        runner.SetFunctionalScenarioTime(virtualHour);
        user.BeginInteractionPose(label, animatorState);
        bool active = user.BeginObjectInteractionReach(anchor, target);
        yield return new WaitForSeconds(0.40f);
        float reach = user.CurrentObjectInteractionReachDistance();
        bool pass = active && reach >= 0f && reach <= 0.72f;
        Debug.Log($"[DailyLifeIK] action={label} reach={reach:F3}m "
                + $"result={(pass ? "PASS" : "FAIL")}");
        if (atContact != null) atContact();
        _pendingStepReachDistance = reach;
        yield return StartCoroutine(CaptureStep(label, virtualHour, "sink"));
        if (!pass) MarkQualityFailure(label, $"reach={reach:F3}m");
        user.EndObjectInteractionReach();
        yield return new WaitForSeconds(0.18f);
        user.EndInteractionPose();
    }

    IEnumerator RunTwoHandStep(
        string label, Vector3 center, float virtualHour, string animatorState)
    {
        runner.SetFunctionalScenarioTime(virtualHour);
        user.BeginInteractionPose(label, animatorState);
        user.BeginTwoHandCarry(center, 0.065f);
        yield return new WaitForSeconds(0.35f);
        float reach = Vector3.Distance(
            user.transform.position + Vector3.up * 1.35f, center);
        bool pass = reach <= 0.72f;
        Debug.Log($"[DailyLifeIK] action={label} approximateReach={reach:F3}m "
                + $"result={(pass ? "PASS" : "FAIL")}");
        _pendingStepReachDistance = reach;
        yield return StartCoroutine(CaptureStep(label, virtualHour, "sink"));
        if (!pass) MarkQualityFailure(label, $"approximateReach={reach:F3}m");
        user.EndTwoHandCarry();
        yield return new WaitForSeconds(0.18f);
        user.EndInteractionPose();
    }

    IEnumerator PickUpProp(
        GameObject prop, Transform target, string label,
        float virtualHour, Quaternion handRotation, Transform gripTarget = null)
    {
        if (prop == null || target == null)
        {
            Skip(label, "missing prop or target");
            yield break;
        }
        runner.SetFunctionalScenarioTime(virtualHour);
        prop.SetActive(true);
        user.BeginInteractionPose(label, "PickingUp");
        Vector3 contact = RendererCenter(prop);
        bool active = user.BeginObjectInteractionReach(target, contact);
        yield return new WaitForSeconds(0.42f);
        Transform hand = user.GetObjectInteractionHandTransform();
        prop.transform.SetParent(hand, true);
        prop.transform.localRotation = handRotation;
        if (gripTarget != null && gripTarget.IsChildOf(prop.transform))
        {
            Vector3 desiredGripPosition = hand.TransformPoint(
                new Vector3(0.015f, 0.020f, 0.035f));
            prop.transform.position += desiredGripPosition - gripTarget.position;
            float gripError = Vector3.Distance(
                gripTarget.position, desiredGripPosition);
            Debug.Log($"[DailyLifeGrip] prop={prop.name} grip={gripTarget.name} "
                    + $"alignmentError={gripError:F4}m");
        }
        else
        {
            prop.transform.localPosition = new Vector3(0.02f, 0.035f, 0.055f);
        }
        yield return StartCoroutine(user.RecordHeldObjectPickup(prop.name));
        float reach = user.CurrentObjectInteractionReachDistance();
        bool pass = active && reach >= 0f && reach <= 0.72f;
        Debug.Log($"[DailyLifeProp] pickup={prop.name} action={label} "
                + $"reach={reach:F3}m ik={active} result={(pass ? "PASS" : "FAIL")}");
        _pendingStepReachDistance = reach;
        yield return StartCoroutine(CaptureStep(label, virtualHour,
            IsDishRackActivity(label) ? "dishRack" :
            IsPrepActivity(label) ? "prep" : "sink"));
        if (!pass) MarkQualityFailure(label, $"pickupReach={reach:F3}m");
        user.EndObjectInteractionReach();
        user.EndInteractionPose();
    }

    IEnumerator PlaceProp(
        GameObject prop, Transform target, string label, float virtualHour)
    {
        if (prop == null || target == null)
        {
            Skip(label, "missing prop or target");
            yield break;
        }
        runner.SetFunctionalScenarioTime(virtualHour);
        user.BeginInteractionPose(label, "PuttingDown");
        user.BeginObjectInteractionReach(target, target.position + Vector3.up * 0.04f);
        yield return new WaitForSeconds(0.35f);
        float reach = user.CurrentObjectInteractionReachDistance();
        bool pass = reach >= 0f && reach <= 0.72f;
        Debug.Log($"[DailyLifeProp] putdown={prop.name} action={label} "
                + $"reach={reach:F3}m result={(pass ? "PASS" : "FAIL")}");
        yield return StartCoroutine(MovePropToTarget(
            prop, target, Vector3.up * 0.025f, 0.42f));
        yield return StartCoroutine(user.RecordHeldObjectPutdown(prop.name));
        _pendingStepReachDistance = reach;
        yield return StartCoroutine(CaptureStep(label, virtualHour,
            IsDishRackActivity(label) ? "dishRack" :
            IsPrepActivity(label) ? "prep" : "sink"));
        if (!pass) MarkQualityFailure(label, $"putdownReach={reach:F3}m");
        user.EndObjectInteractionReach();
        user.EndInteractionPose();
    }

    IEnumerator MovePropToTarget(
        GameObject prop, Transform target, Vector3 localOffset, float duration)
    {
        prop.SetActive(true);
        Transform value = prop.transform;
        value.SetParent(null, true);
        Vector3 startPosition = value.position;
        Quaternion startRotation = value.rotation;
        Vector3 endPosition = target.TransformPoint(localOffset);
        Quaternion endRotation = target.rotation;
        float elapsed = 0f;
        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / Mathf.Max(0.01f, duration));
            float smooth = t * t * (3f - 2f * t);
            value.position = Vector3.Lerp(startPosition, endPosition, smooth);
            value.rotation = Quaternion.Slerp(startRotation, endRotation, smooth);
            yield return null;
        }
        value.SetPositionAndRotation(endPosition, endRotation);
        value.SetParent(target, true);
    }

    static bool IsPrepActivity(string label)
    {
        if (string.IsNullOrEmpty(label)) return false;
        return label.IndexOf("Apple", StringComparison.OrdinalIgnoreCase) >= 0
            || label.IndexOf("Knife", StringComparison.OrdinalIgnoreCase) >= 0
            || label.IndexOf("Fruit", StringComparison.OrdinalIgnoreCase) >= 0
            || label.IndexOf("Tea", StringComparison.OrdinalIgnoreCase) >= 0
            || label.IndexOf("DishRack", StringComparison.OrdinalIgnoreCase) >= 0
            || label.IndexOf("Cleaning", StringComparison.OrdinalIgnoreCase) >= 0
            || label.IndexOf("Counter", StringComparison.OrdinalIgnoreCase) >= 0;
    }

    static bool IsDishRackActivity(string label)
    {
        return !string.IsNullOrEmpty(label)
            && label.IndexOf("DishRack", StringComparison.OrdinalIgnoreCase) >= 0;
    }

    IEnumerator CaptureStep(string label, float virtualHour, string area)
    {
        runner.SetFunctionalScenarioTime(virtualHour);
        yield return new WaitForSeconds(stepHoldDuration);

        CurrentInteractionReachDistance = _pendingStepReachDistance;
        CurrentBodyCollisionCount = CountBodyObstacleOverlaps();
        bool navigationPass = CurrentNavigationError < 0f
            || CurrentNavigationError <= MaximumNavigationError;
        bool reachPass = CurrentInteractionReachDistance < 0f
            || CurrentInteractionReachDistance <= MaximumInteractionReach;
        bool collisionPass = CurrentBodyCollisionCount == 0;
        CurrentErgonomicPass = navigationPass && reachPass && collisionPass;
        Debug.Log($"[DailyLifeErgonomics] action={label} "
                + $"stanceOffset={CurrentStanceForwardOffset:F3}m "
                + $"navigationError={CurrentNavigationError:F3}m "
                + $"reach={CurrentInteractionReachDistance:F3}m "
                + $"bodyCollisions={CurrentBodyCollisionCount} "
                + $"result={(CurrentErgonomicPass ? "PASS" : "FAIL")}");

        ConfigureRuntimeOccluder(area);
        if (cameraManager != null)
        {
            if (area == "dishRack")
                yield return StartCoroutine(cameraManager.TriggerNamedCapture(
                    user, label, "FunctionalDaily_DishRackClose", "FunctionalDining_KitchenFront"));
            else if (area == "prep")
                yield return StartCoroutine(cameraManager.TriggerNamedCapture(
                    user, label, "FunctionalDaily_PrepClose", "FunctionalDining_KitchenFront"));
            else
                yield return StartCoroutine(cameraManager.TriggerNamedCapture(
                    user, label, "FunctionalDaily_SinkClose", "FunctionalDining_KitchenFront"));
        }
        HideRuntimeOccluder();

        VirtualCameraBrain brain = cameraManager != null
            ? cameraManager.virtualCameraBrain : null;
        float userVisibilityMean = brain != null
            ? brain.LastCaptureUserVisibilityMean : -1f;
        float userVisibilityMin = brain != null
            ? brain.LastCaptureUserVisibilityMin : -1f;
        float userVisibilityMax = brain != null
            ? brain.LastCaptureUserVisibilityMax : -1f;
        float targetVisibility = brain != null
            ? brain.LastCaptureTargetVisibilityRatio : -1f;
        bool visibilityPass = CurrentOcclusionFraction <= 0.001f
            || (userVisibilityMean >= 0.40f
                && userVisibilityMax >= 0.55f
                && (targetVisibility < 0f || targetVisibility >= 0.35f));
        bool ergonomicsRequired = CurrentVariantId >= 10 && CurrentVariantId <= 12;
        bool qualityPass = visibilityPass
            && (!ergonomicsRequired || CurrentErgonomicPass);
        Debug.Log($"[DailyLifeVisibility] action={label} "
                + $"userMean={userVisibilityMean:F3} "
                + $"userMin={userVisibilityMin:F3} "
                + $"userMax={userVisibilityMax:F3} "
                + $"target={targetVisibility:F3} "
                + $"occlusion={CurrentOcclusionFraction:F2} "
                + $"result={(visibilityPass ? "PASS" : "FAIL")}");
        if (qualityPass)
            CompletedSteps++;
        else
        {
            SkippedSteps++;
            _qualityFailedSteps.Add(label);
            Debug.LogWarning($"[FunctionalDailyLife] QUALITY_FAIL {label}: "
                    + $"visibility mean={userVisibilityMean:F3} "
                    + $"min={userVisibilityMin:F3} max={userVisibilityMax:F3} "
                    + $"target={targetVisibility:F3} "
                    + $"navigationError={CurrentNavigationError:F3}m "
                    + $"reach={CurrentInteractionReachDistance:F3}m "
                    + $"bodyCollisions={CurrentBodyCollisionCount}");
        }
        Debug.Log($"[FunctionalDailyLife] STEP {label} complete "
                + $"count={CompletedSteps}");
        _pendingStepReachDistance = -1f;
    }

    void ConfigureRuntimeOccluder(string area)
    {
        if (CurrentOcclusionFraction <= 0.001f)
        {
            HideRuntimeOccluder();
            return;
        }

        string cameraName = area == "dishRack"
            ? "FunctionalDaily_DishRackClose"
            : area == "prep"
                ? "FunctionalDaily_PrepClose"
                : "FunctionalDaily_SinkClose";
        Camera captureCamera = null;
        foreach (CameraNode node in UnityEngine.Object.FindObjectsOfType<CameraNode>(true))
        {
            if (node == null || node.nodeName != cameraName) continue;
            captureCamera = node.GetComponentInChildren<Camera>(true);
            if (captureCamera != null) break;
        }
        if (captureCamera == null)
        {
            HideRuntimeOccluder();
            return;
        }

        if (_runtimeOccluder == null)
        {
            _runtimeOccluder = GameObject.CreatePrimitive(PrimitiveType.Cube);
            _runtimeOccluder.name = "FunctionalRuntimeForegroundOccluder";
            _runtimeOccluder.transform.SetParent(transform, true);
            BoxCollider collider = _runtimeOccluder.GetComponent<BoxCollider>();
            if (collider != null) collider.isTrigger = true;
            Renderer renderer = _runtimeOccluder.GetComponent<Renderer>();
            Shader shader = Shader.Find("Standard");
            if (renderer != null && shader != null)
            {
                Material material = new Material(shader);
                material.color = new Color(0.20f, 0.17f, 0.14f);
                material.SetFloat("_Glossiness", 0.10f);
                renderer.material = material;
            }
        }

        Bounds userBounds = RendererBounds(user.gameObject);
        Vector3 cameraPosition = captureCamera.transform.position;
        Vector3 focus = userBounds.center;
        Vector3 cameraToUser = focus - cameraPosition;
        float distance = Mathf.Max(0.5f, cameraToUser.magnitude);
        float normalized = Mathf.Clamp01(CurrentOcclusionFraction / 0.35f);
        float width = Mathf.Lerp(0.28f, 0.68f, normalized);
        float height = Mathf.Lerp(0.68f, 1.08f, normalized);
        float horizontalOffset = _currentOccluderSide * (0.18f + width * 0.30f);
        if (area == "dishRack")
        {
            width *= 0.62f;
            height *= 0.72f;
            horizontalOffset = 0.46f;
        }
        Vector3 position = cameraPosition
            + cameraToUser.normalized * (distance * 0.52f)
            + captureCamera.transform.right * horizontalOffset;
        position.y = user.transform.position.y + height * 0.5f;
        _runtimeOccluder.transform.SetPositionAndRotation(
            position,
            Quaternion.Euler(0f, captureCamera.transform.eulerAngles.y, 0f));
        _runtimeOccluder.transform.localScale = new Vector3(width, height, 0.16f);
        _runtimeOccluder.SetActive(true);
        Debug.Log($"[DailyLifeOccluder] camera={cameraName} "
                + $"fraction={CurrentOcclusionFraction:F2} side={_currentOccluderSide:F1} "
                + $"area={area} horizontalOffset={horizontalOffset:F2} "
                + $"position={position:F3} scale={_runtimeOccluder.transform.localScale:F3}");
    }

    void HideRuntimeOccluder()
    {
        if (_runtimeOccluder != null) _runtimeOccluder.SetActive(false);
    }

    IEnumerator MoveUserTo(Transform spot)
    {
        if (spot == null) yield break;
        yield return StartCoroutine(user.MoveToInteractionSpot(spot, false));
        Vector3 beforeAlignment = user.transform.position;
        Vector3 requestedPosition = spot.position;
        requestedPosition.y = beforeAlignment.y;
        float preAlignmentError = HorizontalDistance(
            beforeAlignment, requestedPosition);
        Vector3 safePosition = FindFurthestClearPosition(
            beforeAlignment, requestedPosition);
        float safeCorrection = HorizontalDistance(beforeAlignment, safePosition);
        if (preAlignmentError > 0.02f && safeCorrection > 0.005f)
        {
            user.AlignToInteractionPosition(safePosition);
            Debug.Log($"[DailyLifeNavigation] safe final alignment "
                    + $"spot={spot.name} correction={safeCorrection:F3}m "
                    + $"remaining={HorizontalDistance(safePosition, requestedPosition):F3}m");
        }
        if (preAlignmentError > 0.02f &&
            HorizontalDistance(safePosition, requestedPosition) > 0.005f)
        {
            int blockers = CountBodyObstacleOverlapsAt(requestedPosition, true);
            Debug.Log($"[DailyLifeNavigation] requested position limited by clearance "
                    + $"spot={spot.name} requestedCorrection={preAlignmentError:F3}m "
                    + $"appliedCorrection={safeCorrection:F3}m "
                    + $"targetBlockers={blockers}");
        }
        user.transform.rotation = spot.rotation;
        Vector3 requested = spot.position;
        Vector3 actual = user.transform.position;
        requested.y = 0f;
        actual.y = 0f;
        CurrentNavigationError = Vector3.Distance(requested, actual);
        Debug.Log($"[DailyLifeNavigation] spot={spot.name} requested={spot.position:F3} "
                + $"actual={user.transform.position:F3} "
                + $"error={CurrentNavigationError:F3}m");
    }

    int CountBodyObstacleOverlaps()
    {
        return user == null ? 0 : CountBodyObstacleOverlapsAt(
            user.transform.position, true);
    }

    Vector3 FindFurthestClearPosition(Vector3 start, Vector3 end)
    {
        Vector3 result = start;
        const int samples = 16;
        for (int i = 1; i <= samples; i++)
        {
            Vector3 sample = Vector3.Lerp(start, end, i / (float)samples);
            if (CountBodyObstacleOverlapsAt(sample, false) > 0) break;
            result = sample;
        }
        return result;
    }

    int CountBodyObstacleOverlapsAt(Vector3 basePosition, bool logObstacles)
    {
        Vector3 bottom = basePosition + Vector3.up * 0.30f;
        Vector3 top = basePosition + Vector3.up * 1.55f;
        Collider[] overlaps = Physics.OverlapCapsule(
            bottom, top, BodyClearanceRadius, ~0, QueryTriggerInteraction.Ignore);
        var obstacleIds = new HashSet<int>();
        var obstacleNames = new List<string>();
        foreach (Collider collider in overlaps)
        {
            if (ShouldIgnoreBodyCollider(collider, basePosition)) continue;
            if (!obstacleIds.Add(collider.GetInstanceID())) continue;
            obstacleNames.Add(collider.name);
        }

        if (logObstacles && obstacleNames.Count > 0)
            Debug.LogWarning("[DailyLifeCollision] body overlap="
                    + string.Join(",", obstacleNames));
        return obstacleNames.Count;
    }

    static float HorizontalDistance(Vector3 a, Vector3 b)
    {
        a.y = 0f;
        b.y = 0f;
        return Vector3.Distance(a, b);
    }

    bool ShouldIgnoreBodyCollider(Collider collider, Vector3 basePosition)
    {
        if (collider == null || collider.isTrigger) return true;
        Transform value = collider.transform;
        if (value == user.transform || value.IsChildOf(user.transform)) return true;
        if (_runtimeOccluder != null &&
            (value == _runtimeOccluder.transform ||
             value.IsChildOf(_runtimeOccluder.transform))) return true;

        Bounds bounds = collider.bounds;
        if (bounds.max.y <= basePosition.y + 0.20f) return true;
        if (bounds.size.y <= 0.40f && bounds.size.x >= 3f && bounds.size.z >= 3f)
            return true;

        foreach (GameObject prop in AllProps())
        {
            if (prop == null) continue;
            if (value == prop.transform || value.IsChildOf(prop.transform)) return true;
        }
        return false;
    }

    IEnumerator RotateHeldProp(GameObject prop, float duration, float degrees)
    {
        if (prop == null) yield break;
        Quaternion start = prop.transform.localRotation;
        float elapsed = 0f;
        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float phase = elapsed / Mathf.Max(0.01f, duration);
            prop.transform.localRotation = start * Quaternion.Euler(
                0f, Mathf.Sin(phase * Mathf.PI * 4f) * degrees, 0f);
            yield return null;
        }
        prop.transform.localRotation = start;
    }

    IEnumerator RotateHeldPropAroundGrip(
        GameObject prop, Transform gripTarget, float duration, float degrees)
    {
        if (prop == null || gripTarget == null) yield break;
        Quaternion start = prop.transform.localRotation;
        float elapsed = 0f;
        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float phase = elapsed / Mathf.Max(0.01f, duration);
            prop.transform.localRotation = start * Quaternion.Euler(
                0f, Mathf.Sin(phase * Mathf.PI * 4f) * degrees, 0f);
            AlignGripToHand(prop, gripTarget);
            yield return null;
        }
        prop.transform.localRotation = start;
        AlignGripToHand(prop, gripTarget);
    }

    IEnumerator AnimateChopping(GameObject knife, int strokes)
    {
        if (knife == null) yield break;
        Quaternion rest = knife.transform.localRotation;
        for (int i = 0; i < strokes; i++)
        {
            yield return StartCoroutine(AnimateLocalRotation(
                knife.transform, rest, rest * Quaternion.Euler(-38f, 0f, 0f), 0.16f));
            yield return StartCoroutine(AnimateLocalRotation(
                knife.transform, knife.transform.localRotation, rest, 0.16f));
        }
    }

    IEnumerator AnimateScrubbing(GameObject sponge, int strokes)
    {
        if (sponge == null) yield break;
        Vector3 rest = sponge.transform.localPosition;
        for (int i = 0; i < strokes; i++)
        {
            Vector3 side = rest + Vector3.right * (i % 2 == 0 ? 0.06f : -0.06f);
            yield return StartCoroutine(AnimateLocalPosition(
                sponge.transform, sponge.transform.localPosition, side, 0.14f));
        }
        yield return StartCoroutine(AnimateLocalPosition(
            sponge.transform, sponge.transform.localPosition, rest, 0.14f));
    }

    static IEnumerator AnimateLocalRotation(
        Transform target, Quaternion from, Quaternion to, float duration)
    {
        float elapsed = 0f;
        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            target.localRotation = Quaternion.Slerp(
                from, to, Mathf.Clamp01(elapsed / duration));
            yield return null;
        }
        target.localRotation = to;
    }

    IEnumerator AnimateLocalRotationAroundGrip(
        Transform target, Quaternion from, Quaternion to,
        float duration, Transform gripTarget)
    {
        float elapsed = 0f;
        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            target.localRotation = Quaternion.Slerp(
                from, to, Mathf.Clamp01(elapsed / duration));
            AlignGripToHand(target.gameObject, gripTarget);
            yield return null;
        }
        target.localRotation = to;
        AlignGripToHand(target.gameObject, gripTarget);
    }

    void AlignGripToHand(GameObject prop, Transform gripTarget)
    {
        if (prop == null || gripTarget == null ||
            !gripTarget.IsChildOf(prop.transform)) return;
        Transform hand = user.GetObjectInteractionHandTransform();
        Vector3 desiredGripPosition = hand.TransformPoint(
            new Vector3(0.015f, 0.020f, 0.035f));
        prop.transform.position += desiredGripPosition - gripTarget.position;
    }

    static IEnumerator AnimateLocalPosition(
        Transform target, Vector3 from, Vector3 to, float duration)
    {
        float elapsed = 0f;
        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            target.localPosition = Vector3.Lerp(
                from, to, Mathf.Clamp01(elapsed / duration));
            yield return null;
        }
        target.localPosition = to;
    }

    void ShowApplePiecesAt(Vector3 center)
    {
        applePieceA.SetActive(true);
        applePieceB.SetActive(true);
        applePieceA.transform.SetParent(cuttingBoardTarget, true);
        applePieceB.transform.SetParent(cuttingBoardTarget, true);
        applePieceA.transform.position = center + new Vector3(-0.055f, 0.035f, 0f);
        applePieceB.transform.position = center + new Vector3(0.055f, 0.035f, 0f);
        applePieceA.transform.rotation = Quaternion.Euler(0f, 0f, 18f);
        applePieceB.transform.rotation = Quaternion.Euler(0f, 0f, -18f);
    }

    void ConfigureSinkWater()
    {
        if (sinkWaterObject == null || sinkWaterStart == null || sinkWaterEnd == null)
            return;
        Renderer renderer = sinkWaterObject.GetComponent<Renderer>();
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
        PositionCylinder(sinkWaterObject.transform,
            sinkWaterStart.position, sinkWaterEnd.position, 0.016f);
        sinkWaterObject.SetActive(false);
    }

    void SetSinkWater(bool active)
    {
        if (sinkWaterObject == null) return;
        if (active)
            PositionCylinder(sinkWaterObject.transform,
                sinkWaterStart.position, sinkWaterEnd.position, 0.016f);
        sinkWaterObject.SetActive(active);
        Debug.Log($"[DailyLifeEnvironment] faucet={(active ? "on" : "off")}");
    }

    float SetPropPourStream(GameObject source, GameObject destination, bool active)
    {
        if (sinkWaterObject == null) return 0f;
        if (!active || source == null || destination == null)
        {
            sinkWaterObject.SetActive(false);
            return 0f;
        }

        Vector3 end = destination.transform.position + Vector3.up * 0.08f;
        Vector3 sourceOrigin = source.transform.position;
        Vector3 direction = end - sourceOrigin;
        float distance = direction.magnitude;
        Vector3 start = distance > 0.001f
            ? sourceOrigin + direction.normalized * Mathf.Min(0.05f, distance * 0.20f)
            : sourceOrigin;
        PositionCylinder(sinkWaterObject.transform, start, end, 0.014f);
        sinkWaterObject.SetActive(true);
        float length = Vector3.Distance(start, end);
        Debug.Log($"[DailyLifeEnvironment] pourStream=on "
                + $"length={length:F3}m");
        return length;
    }

    static void PositionCylinder(
        Transform cylinder, Vector3 start, Vector3 end, float diameter)
    {
        Vector3 direction = end - start;
        float length = direction.magnitude;
        cylinder.position = (start + end) * 0.5f;
        cylinder.rotation = length > 0.001f
            ? Quaternion.FromToRotation(Vector3.up, direction.normalized)
            : Quaternion.identity;
        cylinder.localScale = new Vector3(diameter, length * 0.5f, diameter);
    }

    static Vector3 RendererCenter(GameObject value)
    {
        return RendererBounds(value).center;
    }

    static Bounds RendererBounds(GameObject value)
    {
        Renderer[] renderers = value.GetComponentsInChildren<Renderer>(true);
        if (renderers.Length == 0)
            return new Bounds(value.transform.position, Vector3.one * 0.05f);
        Bounds bounds = renderers[0].bounds;
        for (int i = 1; i < renderers.Length; i++)
            bounds.Encapsulate(renderers[i].bounds);
        return bounds;
    }

    void CacheInitialVariantState()
    {
        if (_initialVariantTransforms.Count > 0) return;
        if (!_ambientLightCached)
        {
            _initialAmbientLight = RenderSettings.ambientLight;
            _ambientLightCached = true;
        }
        foreach (Light value in GetComponentsInChildren<Light>(true))
        {
            if (value == null || _initialLights.ContainsKey(value)) continue;
            _initialLights[value] = new LightPose
            {
                intensity = value.intensity,
                color = value.color,
                enabled = value.enabled,
            };
        }
        foreach (Transform value in VariantTransforms())
        {
            if (value == null || _initialVariantTransforms.ContainsKey(value)) continue;
            _initialVariantTransforms[value] = new WorldPose
            {
                position = value.position,
                rotation = value.rotation,
            };
        }

        CameraNode[] nodes = UnityEngine.Object.FindObjectsOfType<CameraNode>(true);
        foreach (CameraNode node in nodes)
        {
            if (node == null || !node.name.StartsWith(
                    "FunctionalDaily_", StringComparison.Ordinal)) continue;
            Transform value = node.transform;
            if (!_initialVariantTransforms.ContainsKey(value))
            {
                _initialVariantTransforms[value] = new WorldPose
                {
                    position = value.position,
                    rotation = value.rotation,
                };
            }
            Camera camera = node.GetComponentInChildren<Camera>(true);
            if (camera != null && !_initialCameraFovs.ContainsKey(camera))
                _initialCameraFovs[camera] = camera.fieldOfView;
        }
    }

    void RestoreInitialVariantState()
    {
        foreach (var pair in _initialVariantTransforms)
        {
            if (pair.Key == null) continue;
            pair.Key.SetPositionAndRotation(pair.Value.position, pair.Value.rotation);
        }
        foreach (var pair in _initialCameraFovs)
        {
            if (pair.Key != null) pair.Key.fieldOfView = pair.Value;
        }
        foreach (var pair in _initialLights)
        {
            if (pair.Key == null) continue;
            pair.Key.intensity = pair.Value.intensity;
            pair.Key.color = pair.Value.color;
            pair.Key.enabled = pair.Value.enabled;
        }
        if (_ambientLightCached) RenderSettings.ambientLight = _initialAmbientLight;
    }

    void ApplyVariant(int variantId)
    {
        CurrentVariantId = Mathf.Clamp(variantId, 0, 12);
        VariantPreset preset = GetVariantPreset(CurrentVariantId);
        CurrentVariantName = preset.name;
        CurrentEnvironmentProfile = "standard";
        CurrentLightIntensityMultiplier = 1f;
        CurrentOcclusionFraction = 0f;
        CurrentStanceForwardOffset = preset.approachForwardOffset;
        _currentOccluderSide = 0f;
        if (CurrentVariantId == 0)
        {
            Debug.Log("[DailyLifeVariant] baseline scene retained");
            return;
        }

        ShiftTransform(sinkApproachSpot, preset.sinkApproachOffset);
        ShiftTransform(dishRackApproachSpot, preset.sinkApproachOffset * 0.75f);
        ShiftTransform(prepApproachSpot, preset.prepApproachOffset);
        ShiftApproachForward(sinkApproachSpot, preset.approachForwardOffset);
        ShiftApproachForward(dishRackApproachSpot, preset.approachForwardOffset);
        ShiftApproachForward(prepApproachSpot, preset.approachForwardOffset);

        foreach (Transform value in SinkVariantTargets())
            ShiftTransform(value, preset.sinkTargetOffset);
        foreach (Transform value in PrepVariantTargets())
            ShiftTransform(value, preset.prepTargetOffset);

        foreach (GameObject prop in SinkVariantProps())
            ShiftProp(prop, preset.sinkTargetOffset, CurrentVariantId);
        foreach (GameObject prop in PrepVariantProps())
            ShiftProp(prop, preset.prepTargetOffset, CurrentVariantId);

        foreach (var pair in _initialCameraFovs)
        {
            Camera camera = pair.Key;
            if (camera == null) continue;
            Transform value = camera.GetComponentInParent<CameraNode>()?.transform
                ?? camera.transform;
            value.position += preset.cameraOffset;
            value.rotation = Quaternion.Euler(0f, preset.cameraYaw, 0f) * value.rotation;
            camera.fieldOfView = Mathf.Clamp(
                pair.Value + preset.cameraFovDelta, 40f, 78f);
        }

        if (preset.applyLighting)
        {
            CurrentEnvironmentProfile = preset.name;
            CurrentLightIntensityMultiplier = preset.lightIntensityMultiplier;
            foreach (var pair in _initialLights)
            {
                if (pair.Key == null) continue;
                pair.Key.enabled = true;
                pair.Key.intensity = Mathf.Max(
                    0.05f, pair.Value.intensity * preset.lightIntensityMultiplier);
                pair.Key.color = preset.lightColor;
            }
            RenderSettings.ambientLight = preset.ambientColor;
        }
        CurrentOcclusionFraction = preset.occlusionFraction;
        _currentOccluderSide = preset.occluderSide;

        Debug.Log($"[DailyLifeVariant] applied id={CurrentVariantId} "
                + $"name={CurrentVariantName} "
                + $"sinkApproach={preset.sinkApproachOffset:F3} "
                + $"sinkTargets={preset.sinkTargetOffset:F3} "
                + $"prepApproach={preset.prepApproachOffset:F3} "
                + $"prepTargets={preset.prepTargetOffset:F3} "
                + $"camera={preset.cameraOffset:F3} "
                + $"yaw={preset.cameraYaw:F1} fovDelta={preset.cameraFovDelta:F1} "
                + $"environment={CurrentEnvironmentProfile} "
                + $"lightMultiplier={CurrentLightIntensityMultiplier:F2} "
                + $"occlusion={CurrentOcclusionFraction:F2} "
                + $"occluderSide={_currentOccluderSide:F1} "
                + $"stanceForward={CurrentStanceForwardOffset:F3}m");
    }

    static VariantPreset GetVariantPreset(int variantId)
    {
        switch (variantId)
        {
            case 1:
                return new VariantPreset
                {
                    name = "offset_left_wide",
                    sinkApproachOffset = new Vector3(0.025f, 0f, -0.020f),
                    sinkTargetOffset = new Vector3(-0.015f, 0f, 0.015f),
                    prepApproachOffset = new Vector3(-0.025f, 0f, 0.020f),
                    prepTargetOffset = new Vector3(0.015f, 0f, -0.010f),
                    cameraOffset = new Vector3(0.12f, 0.03f, -0.10f),
                    cameraYaw = -3f,
                    cameraFovDelta = 4f,
                };
            case 2:
                return new VariantPreset
                {
                    name = "offset_right_tight",
                    sinkApproachOffset = new Vector3(-0.025f, 0f, 0.020f),
                    sinkTargetOffset = new Vector3(0.015f, 0f, -0.010f),
                    prepApproachOffset = new Vector3(0.025f, 0f, -0.020f),
                    prepTargetOffset = new Vector3(-0.015f, 0f, 0.010f),
                    cameraOffset = new Vector3(-0.14f, 0.06f, 0.10f),
                    cameraYaw = 4f,
                    cameraFovDelta = -5f,
                };
            case 3:
                return new VariantPreset
                {
                    name = "heldout_diagonal",
                    sinkApproachOffset = new Vector3(0.020f, 0f, 0.025f),
                    sinkTargetOffset = new Vector3(-0.020f, 0f, -0.015f),
                    prepApproachOffset = new Vector3(-0.020f, 0f, -0.025f),
                    prepTargetOffset = new Vector3(0.020f, 0f, 0.015f),
                    cameraOffset = new Vector3(0.18f, -0.03f, 0.14f),
                    cameraYaw = -5f,
                    cameraFovDelta = 7f,
                };
            case 4:
                return new VariantPreset
                {
                    name = "daylight_clear",
                    cameraOffset = new Vector3(0.10f, 0.08f, -0.08f),
                    cameraYaw = 2f,
                    cameraFovDelta = 2f,
                    applyLighting = true,
                    lightIntensityMultiplier = 1.20f,
                    lightColor = new Color(1.0f, 0.96f, 0.88f),
                    ambientColor = new Color(0.48f, 0.50f, 0.55f),
                };
            case 5:
                return new VariantPreset
                {
                    name = "warm_evening",
                    cameraOffset = new Vector3(-0.16f, 0.02f, 0.12f),
                    cameraYaw = -4f,
                    cameraFovDelta = -3f,
                    applyLighting = true,
                    lightIntensityMultiplier = 0.68f,
                    lightColor = new Color(1.0f, 0.72f, 0.50f),
                    ambientColor = new Color(0.24f, 0.18f, 0.15f),
                };
            case 6:
                return new VariantPreset
                {
                    name = "cool_low_light",
                    cameraOffset = new Vector3(0.20f, -0.05f, 0.18f),
                    cameraYaw = 5f,
                    cameraFovDelta = 6f,
                    applyLighting = true,
                    lightIntensityMultiplier = 0.55f,
                    lightColor = new Color(0.58f, 0.72f, 1.0f),
                    ambientColor = new Color(0.12f, 0.16f, 0.24f),
                };
            case 7:
                return new VariantPreset
                {
                    name = "foreground_left_20",
                    cameraOffset = new Vector3(0.08f, 0.02f, -0.06f),
                    cameraYaw = -2f,
                    cameraFovDelta = 2f,
                    occlusionFraction = 0.20f,
                    occluderSide = -1f,
                };
            case 8:
                return new VariantPreset
                {
                    name = "foreground_right_30",
                    cameraOffset = new Vector3(-0.10f, 0.04f, 0.08f),
                    cameraYaw = 3f,
                    cameraFovDelta = 4f,
                    occlusionFraction = 0.30f,
                    occluderSide = 1f,
                };
            case 9:
                return new VariantPreset
                {
                    name = "foreground_center_35",
                    cameraOffset = new Vector3(0.14f, -0.02f, 0.10f),
                    cameraYaw = -4f,
                    cameraFovDelta = 6f,
                    occlusionFraction = 0.35f,
                    occluderSide = 0f,
                };
            case 10:
                return new VariantPreset
                {
                    name = "stance_near_04",
                    approachForwardOffset = 0.04f,
                };
            case 11:
                return new VariantPreset
                {
                    name = "stance_nominal",
                    approachForwardOffset = 0f,
                };
            case 12:
                return new VariantPreset
                {
                    name = "stance_far_08",
                    approachForwardOffset = -0.08f,
                };
            default:
                return new VariantPreset { name = "baseline" };
        }
    }

    static void ShiftTransform(Transform value, Vector3 offset)
    {
        if (value != null) value.position += offset;
    }

    static void ShiftApproachForward(Transform value, float distance)
    {
        if (value == null || Mathf.Abs(distance) <= 0.0001f) return;
        Vector3 forward = value.forward;
        forward.y = 0f;
        if (forward.sqrMagnitude <= 0.0001f) return;
        value.position += forward.normalized * distance;
    }

    static void ShiftProp(GameObject prop, Vector3 offset, int variantId)
    {
        if (prop == null) return;
        prop.transform.position += offset + DeterministicJitter(prop.name, variantId);
    }

    static Vector3 DeterministicJitter(string value, int variantId)
    {
        int hash = 17 + variantId * 97;
        foreach (char c in value ?? "") hash = unchecked(hash * 31 + c);
        float x = (((hash & 255) / 255f) - 0.5f) * 0.036f;
        float z = ((((hash >> 8) & 255) / 255f) - 0.5f) * 0.036f;
        return new Vector3(x, 0f, z);
    }

    IEnumerable<Transform> VariantTransforms()
    {
        yield return sinkApproachSpot;
        yield return prepApproachSpot;
        yield return dishRackApproachSpot;
        foreach (Transform value in SinkVariantTargets()) yield return value;
        foreach (Transform value in PrepVariantTargets()) yield return value;
    }

    IEnumerable<Transform> SinkVariantTargets()
    {
        yield return faucetTarget;
        yield return sinkHandTarget;
        yield return soapTarget;
        yield return towelTarget;
        yield return dirtyPlateTarget;
        yield return dishRackTarget;
        yield return spongeRestTarget;
        yield return sinkWaterStart;
        yield return sinkWaterEnd;
    }

    IEnumerable<Transform> PrepVariantTargets()
    {
        yield return cuttingBoardTarget;
        yield return knifeRestTarget;
        yield return servingPlateTarget;
        yield return teaKettleRestTarget;
        yield return teaCupTarget;
        yield return teaBagTarget;
        yield return cleaningSprayTarget;
        yield return cleaningClothTarget;
        yield return counterWipeTarget;
        yield return cleaningSprayLandingTarget;
    }

    IEnumerable<GameObject> SinkVariantProps()
    {
        yield return towelObject;
        yield return dirtyPlateObject;
        yield return spongeObject;
    }

    IEnumerable<GameObject> PrepVariantProps()
    {
        yield return appleObject;
        yield return applePieceA;
        yield return applePieceB;
        yield return knifeObject;
        yield return servingPlateObject;
        yield return teaKettleObject;
        yield return teaCupObject;
        yield return teaContainerObject;
        yield return cleaningSprayObject;
        yield return cleaningClothObject;
    }

    void CacheInitialPoses()
    {
        if (_initialPoses.Count > 0) return;
        foreach (GameObject prop in AllProps())
        {
            if (prop == null || _initialPoses.ContainsKey(prop)) continue;
            _initialPoses[prop] = new PropPose
            {
                parent = prop.transform.parent,
                localPosition = prop.transform.localPosition,
                localRotation = prop.transform.localRotation,
                localScale = prop.transform.localScale,
                active = prop.activeSelf,
            };
        }
    }

    void RestoreInitialPoses()
    {
        foreach (var pair in _initialPoses)
        {
            GameObject prop = pair.Key;
            PropPose pose = pair.Value;
            if (prop == null) continue;
            prop.transform.SetParent(pose.parent, false);
            prop.transform.localPosition = pose.localPosition;
            prop.transform.localRotation = pose.localRotation;
            prop.transform.localScale = pose.localScale;
            prop.SetActive(pose.active);
        }
        if (sinkWaterObject != null) sinkWaterObject.SetActive(false);
    }

    IEnumerable<GameObject> AllProps()
    {
        yield return sinkWaterObject;
        yield return towelObject;
        yield return appleObject;
        yield return applePieceA;
        yield return applePieceB;
        yield return knifeObject;
        yield return servingPlateObject;
        yield return dirtyPlateObject;
        yield return spongeObject;
        yield return teaKettleObject;
        yield return teaCupObject;
        yield return teaContainerObject;
        yield return cleaningSprayObject;
        yield return cleaningClothObject;
    }

    void Skip(string label, string reason)
    {
        SkippedSteps++;
        Debug.LogWarning($"[FunctionalDailyLife] SKIP {label}: {reason}");
    }

    void MarkQualityFailure(string label, string reason)
    {
        if (!_qualityFailedSteps.Add(label))
        {
            Debug.LogWarning($"[FunctionalDailyLife] QUALITY_FAIL {label} "
                    + $"already counted; additional reason: {reason}");
            return;
        }
        CompletedSteps = Mathf.Max(0, CompletedSteps - 1);
        SkippedSteps++;
        Debug.LogWarning($"[FunctionalDailyLife] QUALITY_FAIL {label}: {reason}");
    }
}
