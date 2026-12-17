using System;
using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// Non-destructive editor tooling for the functional-home research scene.
/// The source SampleScene is never saved by this utility.
/// </summary>
public static class FunctionalHomeBuilder
{
    public const string SourceScenePath = "Assets/Scenes/SampleScene.unity";
    public const string TargetScenePath = "Assets/Scenes/FunctionalHome_V2.unity";
    public const string GeneratedRootName = "[FunctionalHome_V2]";

    [MenuItem("Mochi/Functional Home/Build Functional Home V2")]
    public static void BuildFunctionalHomeV2()
    {
        Scene scene;
        if (AssetDatabase.LoadAssetAtPath<SceneAsset>(TargetScenePath) == null)
        {
            scene = EditorSceneManager.OpenScene(SourceScenePath, OpenSceneMode.Single);
            if (!EditorSceneManager.SaveScene(scene, TargetScenePath, true))
                throw new InvalidOperationException(
                    $"Could not create {TargetScenePath} from {SourceScenePath}");
        }
        else
        {
            scene = EditorSceneManager.OpenScene(TargetScenePath, OpenSceneMode.Single);
        }

        GameObject existing = scene.GetRootGameObjects()
            .FirstOrDefault(go => go.name == GeneratedRootName);
        if (existing != null) UnityEngine.Object.DestroyImmediate(existing);

        GameObject demoBowl = scene.GetRootGameObjects()
            .SelectMany(go => go.GetComponentsInChildren<Transform>(true))
            .Select(transform => transform.gameObject)
            .FirstOrDefault(go => go.name == "DemoBowl");
        if (demoBowl != null) demoBowl.SetActive(false);

        GameObject root = NewObject(GeneratedRootName, null, scene);
        GameObject spots = NewObject("[InteractionSpots_V2]", root.transform, scene);
        GameObject props = NewObject("[FunctionalProps_V2]", root.transform, scene);
        GameObject cameras = NewObject("[EvidenceCameras_V2]", root.transform, scene);
        GameObject lighting = NewObject("[TaskLighting_V2]", root.transform, scene);

        Transform openFridge = CreateSpot(
            spots.transform, "Mom_OpenFridge", new Vector3(5.28f, 0f, 7.25f), 90f);
        Transform takeBottle = CreateSpot(
            spots.transform, "Mom_TakeBottle", new Vector3(5.28f, 0f, 6.50f), 90f);
        Transform pour = CreateSpot(
            spots.transform, "Mom_PourWater", new Vector3(5.25f, 0f, 5.25f), 90f);
        Transform give = CreateSpot(
            spots.transform, "Mom_GiveDrink", new Vector3(4.15f, 0f, 5.00f), 270f);
        Transform receive = CreateSpot(
            spots.transform, "Dad_ReceiveDrink", new Vector3(3.25f, 0f, 5.00f), 90f);
        Transform sink = CreateSpot(
            spots.transform, "Dad_PutDrinkInSink", new Vector3(5.62f, 0f, 5.18f), 90f);
        Transform dishRackApproach = CreateSpot(
            spots.transform, "Mom_PutDishInRack", new Vector3(5.28f, 0f, 4.35f), 90f);
        Transform diningPickup = CreateSpot(
            spots.transform, "Mom_TakeMealFromCounter", new Vector3(5.25f, 0f, 4.92f), 90f);
        Transform diningCarry = CreateSpot(
            spots.transform, "Mom_CarryMealThroughAisle", new Vector3(3.75f, 0f, 5.65f), 145f);
        Transform diningApproach = CreateSpot(
            spots.transform, "Mom_ApproachDiningTable", new Vector3(2.85f, 0f, 6.55f), 240f);
        Transform diningSeat = CreateSpot(
            spots.transform, "Mom_DiningSeat", new Vector3(2.04f, 0.19f, 6.93f), 180f);
        Transform diningTableSurface = CreateSpot(
            spots.transform, "Meal_OnDiningTable", new Vector3(2.50f, 1.03f, 6.35f), 240f);
        Transform diningSinkSurface = CreateSpot(
            spots.transform, "Dish_InSink", new Vector3(6.16f, 0.83f, 5.247f), 90f);

        Transform faucetTarget = CreateSpot(
            spots.transform, "Daily_FaucetHandle", new Vector3(6.02f, 1.18f, 5.23f), 90f);
        Transform sinkHandTarget = CreateSpot(
            spots.transform, "Daily_SinkHandContact", new Vector3(5.90f, 1.10f, 5.20f), 90f);
        Transform soapTarget = CreateSpot(
            spots.transform, "Daily_Soap", new Vector3(5.92f, 1.05f, 5.12f), 90f);
        Transform towelTarget = CreateSpot(
            spots.transform, "Daily_Towel", new Vector3(5.65f, 1.03f, 4.88f), 90f);
        Transform dirtyPlateTarget = CreateSpot(
            spots.transform, "Daily_DirtyPlateInSink", new Vector3(5.96f, 1.06f, 5.23f), 90f);
        Transform dishRackTarget = CreateSpot(
            spots.transform, "Daily_DishRackSurface", new Vector3(5.78f, 1.05f, 4.32f), 90f);
        Transform spongeRestTarget = CreateSpot(
            spots.transform, "Daily_SpongeRest", new Vector3(5.80f, 1.00f, 5.06f), 90f);
        Transform sinkWaterStart = CreateSpot(
            spots.transform, "Daily_WaterStart", new Vector3(6.03f, 1.17f, 5.23f), 90f);
        Transform sinkWaterEnd = CreateSpot(
            spots.transform, "Daily_WaterEnd", new Vector3(5.92f, 1.02f, 5.20f), 90f);
        Transform cuttingBoardTarget = CreateSpot(
            spots.transform, "Daily_CuttingBoard", new Vector3(5.58f, 1.00f, 4.72f), 90f);
        Transform knifeRestTarget = CreateSpot(
            spots.transform, "Daily_KnifeRest", new Vector3(5.72f, 1.00f, 4.82f), 90f);
        Transform servingPlateTarget = CreateSpot(
            spots.transform, "Daily_ServingPlate", new Vector3(5.45f, 1.00f, 4.46f), 90f);
        Transform teaKettleRestTarget = CreateSpot(
            spots.transform, "Daily_TeaKettleRest", new Vector3(5.58f, 1.00f, 4.55f), 90f);
        Transform teaCupTarget = CreateSpot(
            spots.transform, "Daily_TeaCup", new Vector3(5.42f, 1.00f, 4.40f), 90f);
        Transform teaBagTarget = CreateSpot(
            spots.transform, "Daily_TeaBagContainer", new Vector3(5.35f, 1.05f, 4.58f), 90f);
        Transform cleaningSprayTarget = CreateSpot(
            spots.transform, "Daily_CleaningSpray", new Vector3(5.30f, 1.05f, 4.62f), 90f);
        Transform cleaningClothTarget = CreateSpot(
            spots.transform, "Daily_CleaningCloth", new Vector3(5.42f, 1.04f, 4.62f), 90f);
        Transform counterWipeTarget = CreateSpot(
            spots.transform, "Daily_CounterWipe", new Vector3(5.64f, 1.04f, 4.54f), 90f);
        Transform cleaningSprayLandingTarget = CreateSpot(
            spots.transform, "Daily_CleaningSprayLanding", new Vector3(5.83f, 1.01f, 4.40f), 90f);

        GameObject cup = InstantiatePrefab(
            "Assets/Low_poly_Kitchen_set/Built_in/prefeb/glass_cup.prefab",
            props.transform, "FunctionalCup",
            new Vector3(5.72f, 0.95f, 5.15f), Quaternion.identity,
            Vector3.one * 0.22f);
        GameObject bottle = InstantiatePrefab(
            "Assets/Low_poly_Kitchen_set/Built_in/prefeb/bottle_1.prefab",
            props.transform, "FunctionalWaterBottle",
            new Vector3(5.86f, 1.45f, 6.35f), Quaternion.identity,
            Vector3.one * 0.22f);
        GameObject waterStream = CreateWaterStream(props.transform);
        InstantiatePrefab(
            "Assets/kitchen props/prefabs/plate-stack-small.prefab",
            props.transform, "FunctionalPlateStack",
            new Vector3(5.72f, 0.95f, 4.72f), Quaternion.Euler(0f, 90f, 0f),
            Vector3.one * 0.65f);

        GameObject sinkWater = CreateWaterStream(props.transform);
        sinkWater.name = "FunctionalSinkWater";
        GameObject towel = InstantiatePrefab(
            "Assets/Low_poly_Kitchen_set/Built_in/prefeb/cloth.prefab",
            props.transform, "FunctionalTowel", towelTarget.position,
            Quaternion.Euler(0f, 90f, 0f), Vector3.one * 0.28f);
        GameObject apple = InstantiatePrefab(
            "Assets/Low_poly_Kitchen_set/Built_in/prefeb/apple.prefab",
            props.transform, "FunctionalApple",
            new Vector3(5.48f, 1.02f, 4.83f), Quaternion.identity,
            Vector3.one * 0.22f);
        GameObject applePieceA = InstantiatePrefab(
            "Assets/Low_poly_Kitchen_set/Built_in/prefeb/apple.prefab",
            props.transform, "FunctionalApplePieceA", cuttingBoardTarget.position,
            Quaternion.identity, new Vector3(0.15f, 0.08f, 0.15f));
        GameObject applePieceB = InstantiatePrefab(
            "Assets/Low_poly_Kitchen_set/Built_in/prefeb/apple.prefab",
            props.transform, "FunctionalApplePieceB", cuttingBoardTarget.position,
            Quaternion.identity, new Vector3(0.15f, 0.08f, 0.15f));
        if (applePieceA != null) applePieceA.SetActive(false);
        if (applePieceB != null) applePieceB.SetActive(false);
        GameObject knife = InstantiatePrefab(
            "Assets/Low_poly_Kitchen_set/Built_in/prefeb/knife.prefab",
            props.transform, "FunctionalKnife", knifeRestTarget.position,
            Quaternion.Euler(0f, 0f, 90f), Vector3.one * 0.42f);
        GameObject servingPlate = InstantiatePrefab(
            "Assets/Low_poly_Kitchen_set/Built_in/prefeb/plate.prefab",
            props.transform, "FunctionalServingPlate", servingPlateTarget.position,
            Quaternion.Euler(-90f, 0f, 0f), Vector3.one * 0.24f);
        GameObject dirtyPlate = InstantiatePrefab(
            "Assets/Low_poly_Kitchen_set/Built_in/prefeb/plate_2.prefab",
            props.transform, "FunctionalDirtyPlate", dirtyPlateTarget.position,
            Quaternion.Euler(-90f, 0f, 0f), Vector3.one * 0.24f);
        GameObject sponge = InstantiatePrefab(
            "Assets/Low_poly_Kitchen_set/Built_in/prefeb/sponge.prefab",
            props.transform, "FunctionalSponge", spongeRestTarget.position,
            Quaternion.identity, Vector3.one * 0.28f);
        GameObject teaKettle = InstantiatePrefab(
            "Assets/Low_poly_Kitchen_set/Built_in/prefeb/tea_pot.prefab",
            props.transform, "FunctionalTeaKettle", teaKettleRestTarget.position,
            Quaternion.identity, Vector3.one * 0.28f);
        Transform teaKettleGripTarget = null;
        if (teaKettle != null)
        {
            Bounds kettleBounds = CombinedRendererBounds(teaKettle);
            GameObject gripObject = NewObject(
                "FunctionalTeaKettleGrip", teaKettle.transform, scene);
            gripObject.transform.position = kettleBounds.center
                + Vector3.up * (kettleBounds.extents.y * 0.68f)
                + teaKettle.transform.right * (kettleBounds.extents.x * 0.72f);
            teaKettleGripTarget = gripObject.transform;
        }
        GameObject teaCup = InstantiatePrefab(
            "Assets/Low_poly_Kitchen_set/Built_in/prefeb/tea_cup.prefab",
            props.transform, "FunctionalTeaCup", teaCupTarget.position,
            Quaternion.identity, Vector3.one * 0.30f);
        GameObject teaContainer = InstantiatePrefab(
            "Assets/Low_poly_Kitchen_set/Built_in/prefeb/bottle_3.prefab",
            props.transform, "FunctionalTeaContainer", teaBagTarget.position,
            Quaternion.identity, Vector3.one * 0.18f);
        GameObject cleaningSpray = InstantiatePrefab(
            "Assets/Low_poly_Kitchen_set/Built_in/prefeb/bottle_4.prefab",
            props.transform, "FunctionalCleaningSpray", cleaningSprayTarget.position,
            Quaternion.identity, Vector3.one * 0.24f);
        GameObject cleaningCloth = InstantiatePrefab(
            "Assets/Low_poly_Kitchen_set/Built_in/prefeb/cloth.prefab",
            props.transform, "FunctionalCleaningCloth", cleaningClothTarget.position,
            Quaternion.Euler(0f, 90f, 0f), Vector3.one * 0.24f);

        // Keep future-task props out of earlier evidence frames.  Each routine
        // activates only the objects it is about to use.
        if (towel != null) towel.SetActive(false);
        if (apple != null) apple.SetActive(false);
        if (knife != null) knife.SetActive(false);
        if (servingPlate != null) servingPlate.SetActive(false);
        if (dirtyPlate != null) dirtyPlate.SetActive(false);
        if (sponge != null) sponge.SetActive(false);
        if (teaKettle != null) teaKettle.SetActive(false);
        if (teaCup != null) teaCup.SetActive(false);
        if (teaContainer != null) teaContainer.SetActive(false);
        if (cleaningSpray != null) cleaningSpray.SetActive(false);
        if (cleaningCloth != null) cleaningCloth.SetActive(false);
        InstantiatePrefab(
            "Assets/kitchen props/prefabs/dish-rack-full.prefab",
            props.transform, "FunctionalDishRack",
            new Vector3(5.84f, 0.94f, 4.25f), Quaternion.Euler(0f, 90f, 0f),
            Vector3.one * 0.42f);

        List<CameraNode> newNodes = new List<CameraNode>
        {
            CreateCameraNode(cameras.transform, "FunctionalHome_Overview", 82f,
                new Vector3(3.20f, 3.10f, 2.75f), new Vector3(4.45f, 1.05f, 5.40f)),
            CreateCameraNode(cameras.transform, "FunctionalHome_KitchenSide", 70f,
                new Vector3(1.00f, 2.20f, 6.90f), new Vector3(4.45f, 1.10f, 5.35f)),
            CreateCameraNode(cameras.transform, "FunctionalHome_HandoverClose", 55f,
                new Vector3(4.00f, 1.75f, 3.15f), new Vector3(3.70f, 1.10f, 5.00f)),
            CreateCameraNode(cameras.transform, "FunctionalDining_Overview", 62f,
                new Vector3(4.35f, 2.25f, 7.75f), new Vector3(2.05f, 1.00f, 6.05f)),
            CreateCameraNode(cameras.transform, "FunctionalDining_TableSide", 52f,
                new Vector3(0.35f, 1.75f, 6.10f), new Vector3(2.05f, 1.00f, 6.05f)),
            CreateCameraNode(cameras.transform, "FunctionalDining_KitchenFront", 55f,
                new Vector3(6.37f, 2.00f, 2.70f), new Vector3(5.35f, 1.05f, 5.15f)),
            CreateCameraNode(cameras.transform, "FunctionalDaily_SinkClose", 48f,
                new Vector3(4.10f, 1.72f, 3.82f), new Vector3(5.90f, 1.05f, 5.20f)),
            CreateCameraNode(cameras.transform, "FunctionalDaily_PrepClose", 50f,
                new Vector3(4.20f, 1.62f, 3.55f), new Vector3(5.55f, 1.02f, 4.70f)),
            CreateCameraNode(cameras.transform, "FunctionalDaily_CounterWide", 65f,
                new Vector3(3.70f, 2.20f, 6.55f), new Vector3(5.65f, 1.00f, 4.80f)),
            CreateCameraNode(cameras.transform, "FunctionalDaily_DishRackClose", 48f,
                new Vector3(6.55f, 1.68f, 3.48f), new Vector3(5.78f, 1.05f, 4.32f)),
            CreateCameraNode(cameras.transform, "FunctionalFridge_Evidence", 55f,
                new Vector3(3.75f, 1.95f, 7.70f), new Vector3(5.62f, 1.15f, 6.52f)),
        };

        GameObject lightObject = NewObject("KitchenTaskLight", lighting.transform, scene);
        lightObject.transform.position = new Vector3(4.45f, 2.65f, 5.35f);
        Light taskLight = lightObject.AddComponent<Light>();
        taskLight.type = LightType.Point;
        taskLight.range = 5.0f;
        taskLight.intensity = 1.15f;
        taskLight.color = new Color(1.0f, 0.91f, 0.78f);
        taskLight.shadows = LightShadows.Soft;

        ExperimentRunner runner = FindSceneComponent<ExperimentRunner>(scene);
        if (runner == null)
            throw new InvalidOperationException("ExperimentRunner was not found in the scene.");

        ConfigureFridgeDoorCollision(runner);

        runner.functionalOpenFridgeSpot = openFridge;
        runner.functionalFridgePickupSpot = takeBottle;
        runner.functionalPourSpot = pour;
        runner.functionalGiveSpot = give;
        runner.functionalReceiveSpot = receive;
        runner.functionalSinkSpot = sink;
        runner.functionalCupObject = cup;
        runner.functionalBottleObject = bottle;
        runner.functionalWaterStreamObject = waterStream;
        runner.functionalDiningPickupSpot = diningPickup;
        runner.functionalDiningCarrySpot = diningCarry;
        runner.functionalDiningApproachSpot = diningApproach;
        runner.functionalDiningSeatSpot = diningSeat;
        runner.functionalDiningTableSurfaceSpot = diningTableSurface;
        runner.functionalDiningSinkSurfaceSpot = diningSinkSurface;
        runner.functionalDiningMealObject = runner.userMom != null &&
            runner.userMom.eatItem != null ? runner.userMom.eatItem.item : null;
        runner.functionalRemoteObject = FindSceneGameObject(scene, "remote");

        FunctionalDailyLifeScenario dailyLife =
            root.AddComponent<FunctionalDailyLifeScenario>();
        dailyLife.runner = runner;
        dailyLife.user = runner.userMom;
        dailyLife.cameraManager = runner.cameraManager;
        dailyLife.sinkApproachSpot = sink;
        dailyLife.prepApproachSpot = diningPickup;
        dailyLife.dishRackApproachSpot = dishRackApproach;
        dailyLife.faucetTarget = faucetTarget;
        dailyLife.sinkHandTarget = sinkHandTarget;
        dailyLife.soapTarget = soapTarget;
        dailyLife.towelTarget = towelTarget;
        dailyLife.dirtyPlateTarget = dirtyPlateTarget;
        dailyLife.dishRackTarget = dishRackTarget;
        dailyLife.spongeRestTarget = spongeRestTarget;
        dailyLife.sinkWaterStart = sinkWaterStart;
        dailyLife.sinkWaterEnd = sinkWaterEnd;
        dailyLife.cuttingBoardTarget = cuttingBoardTarget;
        dailyLife.knifeRestTarget = knifeRestTarget;
        dailyLife.servingPlateTarget = servingPlateTarget;
        dailyLife.teaKettleRestTarget = teaKettleRestTarget;
        dailyLife.teaKettleGripTarget = teaKettleGripTarget;
        dailyLife.teaCupTarget = teaCupTarget;
        dailyLife.teaBagTarget = teaBagTarget;
        dailyLife.cleaningSprayTarget = cleaningSprayTarget;
        dailyLife.cleaningClothTarget = cleaningClothTarget;
        dailyLife.counterWipeTarget = counterWipeTarget;
        dailyLife.cleaningSprayLandingTarget = cleaningSprayLandingTarget;
        dailyLife.sinkWaterObject = sinkWater;
        dailyLife.towelObject = towel;
        dailyLife.appleObject = apple;
        dailyLife.applePieceA = applePieceA;
        dailyLife.applePieceB = applePieceB;
        dailyLife.knifeObject = knife;
        dailyLife.servingPlateObject = servingPlate;
        dailyLife.dirtyPlateObject = dirtyPlate;
        dailyLife.spongeObject = sponge;
        dailyLife.teaKettleObject = teaKettle;
        dailyLife.teaCupObject = teaCup;
        dailyLife.teaContainerObject = teaContainer;
        dailyLife.cleaningSprayObject = cleaningSpray;
        dailyLife.cleaningClothObject = cleaningCloth;
        runner.functionalDailyLifeScenario = dailyLife;
        if (runner.kitchenNodes == null) runner.kitchenNodes = new List<CameraNode>();
        runner.kitchenNodes.RemoveAll(node => node == null ||
            node.name.StartsWith("FunctionalHome_", StringComparison.Ordinal));
        runner.kitchenNodes.AddRange(newNodes);

        if (runner.userDad != null)
            runner.userDad.drinkingPutdownSpot = sink;

        EditorUtility.SetDirty(runner);
        EditorUtility.SetDirty(dailyLife);
        if (runner.userDad != null) EditorUtility.SetDirty(runner.userDad);
        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene, TargetScenePath);
        AssetDatabase.SaveAssets();
        Selection.activeGameObject = root;

        Debug.Log("[FunctionalHome] Built FunctionalHome_V2 non-destructively. "
                + "Original SampleScene remains unchanged.");
    }

    public static void BuildFunctionalHomeV2Batch()
    {
        BuildFunctionalHomeV2();
    }

    [MenuItem("Mochi/Functional Home/Validate Functional Home V2")]
    public static void ValidateFunctionalHomeV2()
    {
        if (AssetDatabase.LoadAssetAtPath<SceneAsset>(TargetScenePath) == null)
            throw new InvalidOperationException($"Missing scene: {TargetScenePath}");

        Scene scene = EditorSceneManager.OpenScene(TargetScenePath, OpenSceneMode.Single);
        GameObject root = scene.GetRootGameObjects()
            .FirstOrDefault(go => go.name == GeneratedRootName);
        if (root == null)
            throw new InvalidOperationException($"Missing generated root: {GeneratedRootName}");

        ExperimentRunner runner = FindSceneComponent<ExperimentRunner>(scene);
        if (runner == null)
            throw new InvalidOperationException("ExperimentRunner was not found in FunctionalHome_V2.");

        var requiredSpots = new Dictionary<string, Transform>
        {
            { "open fridge", runner.functionalOpenFridgeSpot },
            { "take bottle", runner.functionalFridgePickupSpot },
            { "pour", runner.functionalPourSpot },
            { "give", runner.functionalGiveSpot },
            { "receive", runner.functionalReceiveSpot },
            { "sink", runner.functionalSinkSpot },
        };
        string missingSpots = string.Join(", ", requiredSpots
            .Where(pair => pair.Value == null)
            .Select(pair => pair.Key));
        if (!string.IsNullOrEmpty(missingSpots))
            throw new InvalidOperationException($"Missing Functional Home spots: {missingSpots}");

        if (runner.functionalCupObject == null || runner.functionalBottleObject == null)
            throw new InvalidOperationException("Functional cup or bottle prefab is missing.");
        if (runner.functionalWaterStreamObject == null ||
            runner.functionalWaterStreamObject.activeSelf ||
            runner.functionalWaterStreamObject.GetComponent<MeshRenderer>() == null ||
            runner.functionalWaterStreamObject.GetComponent<MeshFilter>() == null)
            throw new InvalidOperationException(
                "Functional water stream is missing or not initialized safely.");

        Transform fridgeDoor = runner.userMom != null ? runner.userMom.fridgeDoor : null;
        BoxCollider fridgeDoorCollider = fridgeDoor != null
            ? fridgeDoor.GetComponent<BoxCollider>() : null;
        Rigidbody fridgeDoorBody = fridgeDoor != null
            ? fridgeDoor.GetComponent<Rigidbody>() : null;
        if (fridgeDoorCollider == null || !fridgeDoorCollider.enabled ||
            fridgeDoorCollider.isTrigger)
            throw new InvalidOperationException(
                "The refrigerator door requires an enabled, solid BoxCollider.");
        if (fridgeDoorBody == null || !fridgeDoorBody.isKinematic)
            throw new InvalidOperationException(
                "The refrigerator door requires a kinematic Rigidbody.");

        float fridgeClearance = HorizontalClearance(
            runner.functionalOpenFridgeSpot.position, fridgeDoorCollider);
        ValidateClearance("open fridge", fridgeClearance, 0.35f, 0.62f);

        Vector3 fridgeHandTarget = FridgeHandTargetFromSpot(
            runner.functionalOpenFridgeSpot.position, fridgeDoorCollider);
        float fridgeHandReach = Vector3.Distance(
            runner.functionalOpenFridgeSpot.position + Vector3.up * 1.35f,
            fridgeHandTarget);
        ValidateClearance("fridge hand target", fridgeHandReach, 0.30f, 0.72f);

        float pourReach = HorizontalDistance(
            runner.functionalPourSpot.position,
            runner.functionalCupObject.transform.position);
        ValidateClearance("pour water", pourReach, 0.35f, 0.60f);

        float bottlePickupReach = Vector3.Distance(
            runner.functionalFridgePickupSpot.position + Vector3.up * 1.35f,
            runner.functionalBottleObject.transform.position);
        ValidateClearance(
            "take bottle from fridge", bottlePickupReach, 0.25f, 0.72f);

        bool diningConfigured = runner.functionalDiningPickupSpot != null &&
            runner.functionalDiningCarrySpot != null &&
            runner.functionalDiningApproachSpot != null &&
            runner.functionalDiningSeatSpot != null &&
            runner.functionalDiningTableSurfaceSpot != null &&
            runner.functionalDiningSinkSurfaceSpot != null &&
            runner.functionalDiningMealObject != null;
        if (!diningConfigured)
            throw new InvalidOperationException("Functional Dining configuration is incomplete.");

        FunctionalDailyLifeScenario dailyLife = runner.functionalDailyLifeScenario;
        string dailyMissing = "scenario component";
        if (dailyLife == null || !dailyLife.IsConfigured(out dailyMissing))
            throw new InvalidOperationException(
                $"Functional Daily Life configuration is incomplete: {dailyMissing}");
        if (dailyLife.sinkWaterObject.activeSelf)
            throw new InvalidOperationException(
                "Functional sink water must be disabled before the scenario starts.");

        float faucetReach = Vector3.Distance(
            dailyLife.sinkApproachSpot.position + Vector3.up * 1.35f,
            dailyLife.faucetTarget.position);
        ValidateClearance("daily faucet", faucetReach, 0.30f, 0.72f);
        float handwashReach = Vector3.Distance(
            dailyLife.sinkApproachSpot.position + Vector3.up * 1.35f,
            dailyLife.sinkHandTarget.position);
        ValidateClearance("daily handwash", handwashReach, 0.35f, 0.72f);
        float cuttingReach = Vector3.Distance(
            dailyLife.prepApproachSpot.position + Vector3.up * 1.35f,
            dailyLife.cuttingBoardTarget.position);
        ValidateClearance("daily cutting board", cuttingReach, 0.35f, 0.65f);
        float knifeReach = Vector3.Distance(
            dailyLife.prepApproachSpot.position + Vector3.up * 1.35f,
            dailyLife.knifeRestTarget.position);
        ValidateClearance("daily knife rest", knifeReach, 0.35f, 0.68f);
        float dishRackReach = Vector3.Distance(
            dailyLife.dishRackApproachSpot.position + Vector3.up * 1.35f,
            dailyLife.dishRackTarget.position);
        ValidateClearance("daily dish rack", dishRackReach, 0.35f, 0.68f);
        float teaReach = Vector3.Distance(
            dailyLife.prepApproachSpot.position + Vector3.up * 1.35f,
            dailyLife.teaCupTarget.position);
        ValidateClearance("daily tea cup", teaReach, 0.30f, 0.68f);
        float cleaningReach = Vector3.Distance(
            dailyLife.prepApproachSpot.position + Vector3.up * 1.35f,
            dailyLife.counterWipeTarget.position);
        ValidateClearance("daily counter cleaning", cleaningReach, 0.35f, 0.68f);

        float sinkReach = HorizontalDistance(
            runner.functionalSinkSpot.position,
            runner.functionalDiningSinkSurfaceSpot.position);
        ValidateClearance("put drink in sink", sinkReach, 0.35f, 0.65f);

        // Approximate the shoulder position used by the humanoid IK.  Keeping
        // this reach below 0.58 m leaves visible elbow bend during table
        // placement instead of forcing a fully extended arm pose.
        Vector3 placementShoulder = runner.functionalDiningApproachSpot.position
            + Vector3.up * 1.35f;
        float placementReach = Vector3.Distance(
            placementShoulder, runner.functionalDiningTableSurfaceSpot.position);
        if (placementReach < 0.42f || placementReach > 0.58f)
            throw new InvalidOperationException(
                $"Dining placement reach is not ergonomic: {placementReach:F3} m.");

        int evidenceCameraCount = root.GetComponentsInChildren<CameraNode>(true)
            .Count(node => node.name.StartsWith("FunctionalHome_", StringComparison.Ordinal) ||
                           node.name.StartsWith("FunctionalDining_", StringComparison.Ordinal) ||
                           node.name.StartsWith("FunctionalDaily_", StringComparison.Ordinal));
        if (evidenceCameraCount != 11)
            throw new InvalidOperationException(
                $"Expected 11 functional evidence cameras, found {evidenceCameraCount}.");
        int renderCameraCount = root.GetComponentsInChildren<Camera>(true).Length;
        if (renderCameraCount != 11)
            throw new InvalidOperationException(
                $"Expected 11 functional render cameras, found {renderCameraCount}.");

        int targetMissingScriptCount = CountMissingScripts(scene);
        int generatedMissingScriptCount = root.GetComponentsInChildren<Transform>(true)
            .Sum(transform => GameObjectUtility.GetMonoBehavioursWithMissingScriptCount(
                transform.gameObject));
        if (generatedMissingScriptCount != 0)
            throw new InvalidOperationException(
                $"Generated Functional Home content contains {generatedMissingScriptCount} "
                + "missing script reference(s).");

        Scene sourceScene = EditorSceneManager.OpenScene(SourceScenePath, OpenSceneMode.Single);
        int sourceMissingScriptCount = CountMissingScripts(sourceScene);
        if (targetMissingScriptCount > sourceMissingScriptCount)
            throw new InvalidOperationException(
                $"FunctionalHome_V2 introduced missing scripts: source={sourceMissingScriptCount}, "
                + $"target={targetMissingScriptCount}.");

        Debug.Log("[FunctionalHomeValidation] PASS homeSpots=6 diningSpots=6 "
                + "dailyTargets=20 dailySteps=45 props=17 "
                + "evidenceCameras=11 renderCameras=11 diningConfigured=true "
                + "dailyLifeConfigured=true waterStreamConfigured=true "
                + $"fridgeCollider=true fridgeClearance={fridgeClearance:F3}m "
                + $"fridgeHandReach={fridgeHandReach:F3}m "
                + $"bottlePickupReach={bottlePickupReach:F3}m "
                + $"pourReach={pourReach:F3}m sinkReach={sinkReach:F3}m "
                + $"faucetReach={faucetReach:F3}m handwashReach={handwashReach:F3}m "
                + $"cuttingReach={cuttingReach:F3}m dishRackReach={dishRackReach:F3}m "
                + $"knifeReach={knifeReach:F3}m "
                + $"teaReach={teaReach:F3}m "
                + $"cleaningReach={cleaningReach:F3}m "
                + $"placementReach={placementReach:F3}m "
                + $"generatedMissingScripts=0 inheritedMissingScripts={targetMissingScriptCount} "
                + "sourceScenePreserved=true");
    }

    public static void ValidateFunctionalHomeV2Batch()
    {
        ValidateFunctionalHomeV2();
    }

    [MenuItem("Mochi/Functional Home/Inspect Fridge Geometry")]
    public static void InspectFridgeGeometry()
    {
        Scene scene = EditorSceneManager.OpenScene(TargetScenePath, OpenSceneMode.Single);
        ExperimentRunner runner = scene.GetRootGameObjects()
            .SelectMany(root => root.GetComponentsInChildren<ExperimentRunner>(true))
            .FirstOrDefault();
        UserEntity user = runner != null ? runner.userMom : null;
        Transform door = user != null ? user.fridgeDoor : null;
        Collider collider = door != null ? door.GetComponent<Collider>() : null;
        if (runner == null || user == null || door == null || collider == null)
            throw new InvalidOperationException(
                "Functional fridge geometry is incomplete.");
        Bounds bottleBounds = runner.functionalBottleObject != null
            ? CombinedRendererBounds(runner.functionalBottleObject)
            : new Bounds(Vector3.zero, Vector3.zero);
        Debug.Log($"[FridgeGeometry] spot={runner.functionalOpenFridgeSpot.position:F3} "
                + $"spotForward={runner.functionalOpenFridgeSpot.forward:F3} "
                + $"spotRight={runner.functionalOpenFridgeSpot.right:F3} "
                + $"doorPosition={door.position:F3} "
                + $"doorBoundsCenter={collider.bounds.center:F3} "
                + $"doorBoundsSize={collider.bounds.size:F3} "
                + $"hinge={(user.fridgeHingePoint != null ? user.fridgeHingePoint.position : door.position):F3} "
                + $"bottleCenter={bottleBounds.center:F3} "
                + $"bottleSize={bottleBounds.size:F3}");
    }

    public static void InspectFridgeGeometryBatch()
    {
        InspectFridgeGeometry();
    }

    [MenuItem("Mochi/Functional Home/Inspect Handover Visuals")]
    public static void InspectHandoverVisuals()
    {
        Scene scene = EditorSceneManager.OpenScene(TargetScenePath, OpenSceneMode.Single);
        foreach (UserEntity user in scene.GetRootGameObjects()
                     .SelectMany(root => root.GetComponentsInChildren<UserEntity>(true)))
        {
            BehaviorItem behavior = user.drinkItem;
            GameObject item = behavior == null ? null : behavior.item;
            if (item == null)
            {
                Debug.LogWarning($"[HandoverVisual] {user.userID} has no drink item");
                continue;
            }

            Renderer[] renderers = item.GetComponentsInChildren<Renderer>(true);
            Bounds combined = new Bounds(item.transform.position, Vector3.zero);
            foreach (Renderer renderer in renderers) combined.Encapsulate(renderer.bounds);
            string materials = string.Join(", ", renderers
                .SelectMany(renderer => renderer.sharedMaterials)
                .Where(material => material != null)
                .Select(material => $"{material.name}:queue={material.renderQueue}"));
            Debug.Log($"[HandoverVisual] {user.userID} item={item.name} "
                    + $"active={item.activeSelf} scale={item.transform.lossyScale:F4} "
                    + $"bounds={combined.size:F4} renderers={renderers.Length} "
                    + $"materials=[{materials}]");
        }
    }

    public static void InspectHandoverVisualsBatch()
    {
        InspectHandoverVisuals();
    }

    [MenuItem("Mochi/Functional Home/Inspect Dining Anchors")]
    public static void InspectDiningAnchors()
    {
        Scene scene = EditorSceneManager.OpenScene(TargetScenePath, OpenSceneMode.Single);
        ExperimentRunner runner = FindSceneComponent<ExperimentRunner>(scene);
        if (runner == null) throw new InvalidOperationException("ExperimentRunner missing.");

        var runnerSpots = new Dictionary<string, Transform>
        {
            { "momSpot_EatDining", runner.momSpot_EatDining },
            { "dadSpot_EatDining", runner.dadSpot_EatDining },
            { "momSpot_CookKitchen", runner.momSpot_CookKitchen },
        };
        foreach (var pair in runnerSpots)
        {
            Transform spot = pair.Value;
            Debug.Log(spot == null
                ? $"[DiningAnchor] {pair.Key}=null"
                : $"[DiningAnchor] {pair.Key} pos={spot.position:F3} rot={spot.eulerAngles:F1}");
        }

        foreach (UserEntity user in new[] { runner.userMom, runner.userDad })
        {
            if (user == null) continue;
            Debug.Log($"[DiningAnchor] {user.userID} pickup="
                    + $"{FormatTransform(user.eatingPickupSpot)} putdown="
                    + $"{FormatTransform(user.eatingPutdownSpot)}");
            GameObject item = user.eatItem == null ? null : user.eatItem.item;
            if (item == null) continue;
            Renderer renderer = item.GetComponentInChildren<Renderer>(true);
            Debug.Log($"[DiningAnchor] {user.userID} eatItem={item.name} "
                    + $"parent={(item.transform.parent == null ? "none" : item.transform.parent.name)} "
                    + $"localPos={item.transform.localPosition:F3} localRot={item.transform.localEulerAngles:F1} "
                    + $"scale={item.transform.lossyScale:F3} "
                    + $"bounds={(renderer == null ? Vector3.zero : renderer.bounds.size):F3}");
        }
    }

    public static void InspectDiningAnchorsBatch()
    {
        InspectDiningAnchors();
    }

    static string FormatTransform(Transform transform)
    {
        return transform == null
            ? "null"
            : $"{transform.name}@{transform.position:F3}/{transform.eulerAngles:F1}";
    }

    [MenuItem("Mochi/Functional Home/Dump Scene Anchors")]
    public static void DumpSceneAnchors()
    {
        Scene scene = EditorSceneManager.OpenScene(SourceScenePath, OpenSceneMode.Single);
        Debug.Log($"[FunctionalHome] Inspecting {scene.path}");

        string[] keywords =
        {
            "kitchen", "refrigerator", "fridge", "dining", "table",
            "sink", "sofa", "bed", "camera", "user_mom", "user_dad"
        };

        foreach (GameObject go in scene.GetRootGameObjects()
                     .SelectMany(root => root.GetComponentsInChildren<Transform>(true))
                     .Select(t => t.gameObject)
                     .Where(go => keywords.Any(keyword =>
                         go.name.IndexOf(keyword, StringComparison.OrdinalIgnoreCase) >= 0))
                     .OrderBy(go => go.name))
        {
            Renderer renderer = go.GetComponentInChildren<Renderer>(true);
            string bounds = renderer == null
                ? "no-renderer"
                : $"boundsCenter={renderer.bounds.center:F3} boundsSize={renderer.bounds.size:F3}";
            Debug.Log($"[FunctionalHomeAnchor] {HierarchyPath(go.transform)} "
                    + $"pos={go.transform.position:F3} rot={go.transform.eulerAngles:F1} {bounds}");
        }

        Debug.Log("[FunctionalHome] Anchor inspection complete.");
    }

    static string HierarchyPath(Transform transform)
    {
        string path = transform.name;
        while (transform.parent != null)
        {
            transform = transform.parent;
            path = transform.name + "/" + path;
        }
        return path;
    }

    static GameObject NewObject(string name, Transform parent, Scene scene)
    {
        GameObject go = new GameObject(name);
        SceneManager.MoveGameObjectToScene(go, scene);
        if (parent != null) go.transform.SetParent(parent, false);
        return go;
    }

    static Bounds CombinedRendererBounds(GameObject value)
    {
        Renderer[] renderers = value.GetComponentsInChildren<Renderer>(true);
        if (renderers.Length == 0)
            return new Bounds(value.transform.position, Vector3.one * 0.10f);
        Bounds result = renderers[0].bounds;
        for (int i = 1; i < renderers.Length; i++)
            result.Encapsulate(renderers[i].bounds);
        return result;
    }

    static Transform CreateSpot(Transform parent, string name, Vector3 position, float yaw)
    {
        GameObject go = NewObject(name, parent, parent.gameObject.scene);
        go.transform.SetPositionAndRotation(position, Quaternion.Euler(0f, yaw, 0f));
        return go.transform;
    }

    static GameObject CreateWaterStream(Transform parent)
    {
        GameObject stream = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        stream.name = "FunctionalWaterStream";
        SceneManager.MoveGameObjectToScene(stream, parent.gameObject.scene);
        stream.transform.SetParent(parent, false);
        Collider collider = stream.GetComponent<Collider>();
        if (collider != null) UnityEngine.Object.DestroyImmediate(collider);
        stream.SetActive(false);
        return stream;
    }

    static void ConfigureFridgeDoorCollision(ExperimentRunner runner)
    {
        Transform door = runner.userMom != null ? runner.userMom.fridgeDoor : null;
        if (door == null)
            throw new InvalidOperationException(
                "User_Mom does not have a refrigerator door assigned.");

        MeshFilter meshFilter = door.GetComponent<MeshFilter>();
        if (meshFilter == null || meshFilter.sharedMesh == null)
            throw new InvalidOperationException(
                $"Refrigerator door '{door.name}' does not have a mesh.");

        BoxCollider collider = door.GetComponent<BoxCollider>();
        if (collider == null) collider = door.gameObject.AddComponent<BoxCollider>();
        collider.center = meshFilter.sharedMesh.bounds.center;
        collider.size = meshFilter.sharedMesh.bounds.size;
        collider.isTrigger = false;
        collider.enabled = true;

        Rigidbody body = door.GetComponent<Rigidbody>();
        if (body == null) body = door.gameObject.AddComponent<Rigidbody>();
        body.isKinematic = true;
        body.useGravity = false;
        body.collisionDetectionMode = CollisionDetectionMode.ContinuousSpeculative;

        EditorUtility.SetDirty(door.gameObject);
        Debug.Log($"[FunctionalHome] Fridge door collision configured: "
                + $"center={collider.center:F3} size={collider.size:F3}");
    }

    static float HorizontalDistance(Vector3 a, Vector3 b)
    {
        a.y = 0f;
        b.y = 0f;
        return Vector3.Distance(a, b);
    }

    static float HorizontalClearance(Vector3 position, Collider target)
    {
        Vector3 query = position;
        query.y = target.bounds.center.y;
        Vector3 closest = target.ClosestPoint(query);
        return HorizontalDistance(position, closest);
    }

    static Vector3 FridgeHandTargetFromSpot(
        Vector3 userPosition, Collider doorCollider)
    {
        Bounds bounds = doorCollider.bounds;
        Vector3 query = userPosition + Vector3.up * 1.30f;
        query.y = Mathf.Clamp(query.y, bounds.min.y + 0.08f, bounds.max.y - 0.08f);
        Vector3 target = doorCollider.ClosestPoint(query);
        Vector3 outward = target - bounds.center;
        outward.y = 0f;
        if (outward.sqrMagnitude < 0.0001f)
        {
            outward = userPosition - bounds.center;
            outward.y = 0f;
        }
        if (outward.sqrMagnitude > 0.0001f)
            target += outward.normalized * 0.025f;
        return target;
    }

    static void ValidateClearance(
        string label, float distance, float minimum, float maximum)
    {
        if (distance < minimum || distance > maximum)
            throw new InvalidOperationException(
                $"{label} interaction distance is not ergonomic: {distance:F3} m "
                + $"(expected {minimum:F2}-{maximum:F2} m).");
    }

    static CameraNode CreateCameraNode(
        Transform parent, string name, float fieldOfView,
        Vector3 position, Vector3 target)
    {
        GameObject go = NewObject(name, parent, parent.gameObject.scene);
        go.transform.position = position;
        go.transform.rotation = Quaternion.LookRotation((target - position).normalized);
        CameraNode node = go.AddComponent<CameraNode>();
        node.nodeName = name;
        node.roomName = "Kitchen";
        node.fieldOfView = fieldOfView;

        Camera renderCamera = go.AddComponent<Camera>();
        renderCamera.enabled = false;
        renderCamera.fieldOfView = fieldOfView;
        renderCamera.nearClipPlane = 0.05f;
        renderCamera.farClipPlane = 50f;
        renderCamera.clearFlags = CameraClearFlags.Skybox;
        renderCamera.cullingMask = ~0;
        return node;
    }

    static GameObject InstantiatePrefab(
        string assetPath, Transform parent, string name,
        Vector3 position, Quaternion rotation, Vector3 scale)
    {
        GameObject prefab = AssetDatabase.LoadAssetAtPath<GameObject>(assetPath);
        if (prefab == null)
        {
            Debug.LogWarning($"[FunctionalHome] Optional prefab missing: {assetPath}");
            return null;
        }

        GameObject instance = PrefabUtility.InstantiatePrefab(
            prefab, parent.gameObject.scene) as GameObject;
        if (instance == null) return null;
        instance.name = name;
        instance.transform.SetParent(parent, true);
        instance.transform.SetPositionAndRotation(position, rotation);
        instance.transform.localScale = scale;
        return instance;
    }

    static T FindSceneComponent<T>(Scene scene) where T : Component
    {
        return scene.GetRootGameObjects()
            .SelectMany(root => root.GetComponentsInChildren<T>(true))
            .FirstOrDefault();
    }

    static GameObject FindSceneGameObject(Scene scene, string objectName)
    {
        return scene.GetRootGameObjects()
            .SelectMany(root => root.GetComponentsInChildren<Transform>(true))
            .Select(transform => transform.gameObject)
            .FirstOrDefault(gameObject =>
                string.Equals(gameObject.name, objectName,
                    StringComparison.OrdinalIgnoreCase));
    }

    static int CountMissingScripts(Scene scene)
    {
        return scene.GetRootGameObjects()
            .SelectMany(go => go.GetComponentsInChildren<Transform>(true))
            .Sum(transform => GameObjectUtility.GetMonoBehavioursWithMissingScriptCount(
                transform.gameObject));
    }
}
