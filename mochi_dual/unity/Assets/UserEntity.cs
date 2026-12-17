using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.Networking;

[System.Serializable]
public class BehaviorItem
{
    [HideInInspector] public string     activity          = "";
    public                   GameObject item;
    public                   GameObject item2;
    public                   GameObject sceneCounterpart;
    public                   GameObject sceneCounterpart2;
}

public class HandoverObjectState
{
    public string objectId;
    public string objectName;
    public GameObject item;
    public Transform originalParent;
    public Vector3 originalLocalPosition;
    public Quaternion originalLocalRotation;
    public Vector3 originalLocalScale;
    public BehaviorItem sourceBehaviorItem;
    public GameObject receiverTemplate;
    public string ownerBefore;
    public string ownerAfter;
    public bool transferSucceeded;
}

[RequireComponent(typeof(Animator))]
[RequireComponent(typeof(NavMeshAgent))]
public class UserEntity : MonoBehaviour
{
    [Header("User ID")]
    public string userID = "User_Mom";

    [Header("Common")]
    public Transform standingSpot;

    [Header("Pickup & Putdown Spots")]
    public Transform cleaningPickupSpot;
    public Transform cleaningPutdownSpot;
    public Transform cookingPickupSpot;
    public Transform cookingPutdownSpot;
    public Transform eatingPickupSpot;
    public Transform eatingPutdownSpot;
    public Transform drinkingPickupSpot;
    public Transform drinkingPutdownSpot;
    public Transform readingPickupSpot;
    public Transform readingPutdownSpot;
    public Transform phonePickupSpot;
    public Transform phonePutdownSpot;

    [Header("TV")]
    public GameObject[] tvScreenObjects;

    [Header("Fridge Door")]
    public Transform fridgeDoor;
    public Transform fridgeHingePoint;
    public float     fridgeOpenAngle = -90f;
    public float     fridgeOpenSpeed = 90f;
    public bool      stopFridgeDoorOnCharacterCollision = true;

    [Header("Action Durations (seconds)")]
    public float drinkDuration        = 2.0f;
    public float eatDuration          = 3.0f;
    public float cookDuration         = 3.0f;
    public float openDuration         = 2.0f;
    public float cleanDuration        = 3.0f;
    public float standUpDuration      = 0.8f;
    public float activityHoldDuration = 3.0f;

    [Header("Held Items (drag only)")]
    public BehaviorItem drinkItem;
    public BehaviorItem sittingDrinkItem;
    public BehaviorItem eatItem;
    public BehaviorItem cookItem;
    public BehaviorItem cleanItem;
    public BehaviorItem readItem;
    public BehaviorItem phoneItem;

    [Header("Backend")]
    public string backendUrl = "http://localhost:5001";

    [Header("Handover Animation")]
    [Range(0f, 1f)] public float handoverIKWeight = 0.95f;
    [Min(0.4f)] public float handoverTransferDuration = 1.2f;
    [Min(0.5f)] public float handoverContactHeight = 1.05f;
    [Min(0.05f)] public float handoverHandsCloseThreshold = 0.28f;

    [Header("Environment Interaction IK")]
    [Range(0f, 1f)] public float objectInteractionIKWeight = 0.88f;
    [Min(0.5f)] public float objectInteractionIKBlendSpeed = 4.5f;

    [HideInInspector] public float     pickupMissRate       = 0.0f;
    [HideInInspector] public float     putdownMissRate      = 0.0f;
    [HideInInspector] public bool      skipReturnToStanding = false;
    [HideInInspector] public Transform overrideSpot         = null;
    [HideInInspector] public float     currentVirtualHour   = -1f;
    [HideInInspector] public string    lastAssignedActivity = "";
    [HideInInspector] public string    interactionId        = "";
    [HideInInspector] public string    interactionPhase     = "";
    [HideInInspector] public string    expectedJointAction  = "";
    [HideInInspector] public UserEntity interactionPartner  = null;
    [HideInInspector] public string    interactionObjectId  = "";
    [HideInInspector] public string    objectOwnerBefore    = "";
    [HideInInspector] public string    objectOwnerAfter     = "";
    [HideInInspector] public bool      objectTransferSucceeded = false;
    [HideInInspector] public bool      handoverQualityPassed = false;
    [HideInInspector] public bool      handoverObjectSupported = false;
    [HideInInspector] public bool      handoverArmReachValid = false;
    [HideInInspector] public bool      handoverObstructionFree = false;
    [HideInInspector] public string    handoverQualityReason = "not_evaluated";

    public string GroundTruthLabel =>
        JsonUtil.ToGroundTruthLabel(
            !string.IsNullOrEmpty(lastAssignedActivity)
                ? lastAssignedActivity
                : currentActivity);

    const float WALK_SPEED        = 1.4f;
    const float ARRIVAL_THRESHOLD = 0.15f;
    const float ROTATION_SPEED    = 8f;
    const float NAV_SAMPLE_RADIUS = 3.0f;
    const float SHADOW_INTERVAL   = 0.5f;
    const float JITTER_RADIUS     = 0.1f;
    const float INTERACTION_NAV_SAMPLE_RADIUS = 0.45f;

    const string STATE_STANDING        = "Standing";
    const string STATE_WALK            = "Walking";
    const string STATE_DRINK           = "Drinking";
    const string STATE_DRINKING_SEATED = "SeatedDrinking";
    const string STATE_SITTING         = "Sitting";
    const string STATE_STAND_UP        = "StandUp";
    const string STATE_LAYING          = "Laying";
    const string STATE_READING         = "Reading";
    const string STATE_TYPING          = "Typing";
    const string STATE_WATCHING        = "Watching";
    const string STATE_USING_PHONE     = "UsingPhone";
    const string STATE_EATING          = "Eating";
    const string STATE_COOKING         = "Cooking";
    const string STATE_CLEANING        = "Cleaning";
    const string STATE_OPENING         = "Opening";
    const string STATE_PICKING_UP      = "PickingUp";
    const string STATE_PUTTING_DOWN    = "PuttingDown";

    public string currentActivity { get; private set; } = "Standing";
    public bool   IsBusy          { get; private set; } = false;

    public Vector3        GetAimPosition()   => transform.position + Vector3.up * 1.2f;
    public void           ResetBusy()        => IsBusy = false;
    public BehaviorItem[] GetBehaviorItems() => _allItems;
    public bool           HasHandoverObject  => _handoverObjectState != null &&
                                                  _handoverObjectState.item != null;

    public void SetSkeletonNoise(bool enabled, float std = 15f)
    {
        if (_skeletonHelper != null)
            _skeletonHelper.SetSkeletonNoise(enabled, std);
    }

    Animator           anim;
    NavMeshAgent       agent;
    bool               isSitting    = false;
    float              _shadowTimer = 0f;
    BehaviorItem[]     _allItems;
    DynamicSyncManager _dsm;
    SkeletonHelper     _skeletonHelper;
    HandoverObjectState _handoverObjectState;
    bool                 _handoverIKActive;
    float                _handoverIKCurrentWeight;
    float                _handoverIKTargetWeight;
    Vector3              _handoverIKTarget;
    Vector3              _handoverElbowTarget;
    AvatarIKGoal         _handoverIKGoal = AvatarIKGoal.RightHand;
    AvatarIKHint         _handoverIKHint = AvatarIKHint.RightElbow;
    bool                 _objectIKActive;
    float                _objectIKCurrentWeight;
    float                _objectIKTargetWeight;
    Transform            _objectIKAnchor;
    Vector3              _objectIKTargetLocal;
    Vector3              _objectIKTargetWorld;
    AvatarIKGoal         _objectIKGoal = AvatarIKGoal.RightHand;
    AvatarIKHint         _objectIKHint = AvatarIKHint.RightElbow;
    bool                 _objectIKUseRotation;
    Quaternion           _objectIKRotation = Quaternion.identity;
    float                _objectIKRotationWeight;
    bool                 _twoHandCarryIKActive;
    float                _twoHandCarryIKCurrentWeight;
    float                _twoHandCarryIKTargetWeight;
    Vector3              _twoHandCarryCenterLocal;
    float                _twoHandCarryHalfWidth = 0.11f;
    bool                 _preserveHeldItems;
    float                _fridgeDoorCurrentAngle;

    public float CurrentFridgeDoorAngle => _fridgeDoorCurrentAngle;
    public float LastFridgeDoorTargetAngle { get; private set; }
    public float LastFridgeDoorMinimumClearance { get; private set; } = -1f;
    public bool LastFridgeDoorBlocked { get; private set; }
    public float LastInteractionPlacementError { get; private set; } = -1f;

    public Vector3 CurrentHandoverContactPoint { get; private set; }

    static readonly HashSet<string> SeatActions = new HashSet<string>
    {
        "Sitting", "SeatedDrinking", "Eating", "Laying",
        "Watching", "Typing", "Reading"
    };

    static readonly HashSet<string> HeldActions = new HashSet<string>
    {
        "SeatedDrinking", "Drinking", "Eating", "Cooking",
        "Reading", "UsingPhone"
    };

    void Start()
    {
        anim  = GetComponent<Animator>();
        agent = GetComponent<NavMeshAgent>();

        agent.speed          = 0f;
        agent.angularSpeed   = 0f;
        agent.acceleration   = 0f;
        agent.autoBraking    = false;
        agent.updatePosition = false;
        agent.updateRotation = false;
        agent.updateUpAxis   = false;
        agent.enabled        = true;
        agent.Warp(transform.position);

        _dsm            = FindObjectOfType<DynamicSyncManager>();
        _skeletonHelper = GetComponent<SkeletonHelper>();

        InitBehaviorItems();
        ResetAllItems();
        StartCoroutine(InitAnim());
    }

    void LateUpdate()
    {
        if (_handoverIKActive && _handoverObjectState != null &&
            _handoverObjectState.item != null)
            MakeCurrentHandoverObjectUpright();
    }

    void InitBehaviorItems()
    {
        drinkItem.activity        = "Drinking";
        sittingDrinkItem.activity = "SeatedDrinking";
        eatItem.activity          = "Eating";
        cookItem.activity         = "Cooking";
        cleanItem.activity        = "Cleaning";
        readItem.activity         = "Reading";
        phoneItem.activity        = "UsingPhone";

        _allItems = new BehaviorItem[]
        {
            drinkItem, sittingDrinkItem, eatItem,
            cookItem,  cleanItem,        readItem, phoneItem,
        };
    }

    void ResetAllItems()
    {
        if (_allItems == null) return;
        foreach (var bi in _allItems)
        {
            if (bi.item              != null) bi.item.SetActive(false);
            if (bi.item2             != null) bi.item2.SetActive(false);
            if (bi.sceneCounterpart  != null) bi.sceneCounterpart.SetActive(true);
            if (bi.sceneCounterpart2 != null) bi.sceneCounterpart2.SetActive(true);
        }
    }

    IEnumerator InitAnim()
    {
        yield return null;
        PlayAnim(STATE_STANDING);
    }

    Transform ConsumeOverride(Transform fallback = null)
    {
        Transform result = overrideSpot != null ? overrideSpot : fallback;
        overrideSpot = null;
        return result;
    }

    string ActionToAnimState(string action) => action switch
    {
        "Cooking"        => STATE_COOKING,
        "Eating"         => STATE_EATING,
        "Sitting"        => STATE_SITTING,
        "SeatedDrinking" => STATE_DRINKING_SEATED,
        "Drinking"       => STATE_DRINK,
        "Watching"       => STATE_WATCHING,
        "Typing"         => STATE_TYPING,
        "Reading"        => STATE_READING,
        "Laying"         => STATE_LAYING,
        "UsingPhone"     => STATE_USING_PHONE,
        "Cleaning"       => STATE_CLEANING,
        "Opening"        => STATE_OPENING,
        _                => STATE_STANDING,
    };

    public IEnumerator SwitchActivity(string activity)
    {
        if (IsBusy) yield break;
        IsBusy = true;

        string actLower = activity.ToLower().Trim();
        if (actLower != "watch" && actLower != "watching")
        {
            SetTVActive(false);
            StartCoroutine(PostDeviceState("tv", "off"));
        }

        switch (actLower)
        {
            case "drink":
            case "drinking":
                lastAssignedActivity = "Drinking";
                yield return StartCoroutine(DoDrink());
                lastAssignedActivity = "";
                break;

            case "seateddrinking":
                lastAssignedActivity = "SeatedDrinking";
                yield return StartCoroutine(DoSittingDrink());
                lastAssignedActivity = "";
                break;

            case "sitting":
                lastAssignedActivity = "Sitting";
                yield return StartCoroutine(DoSitting());
                lastAssignedActivity = "";
                break;

            case "standup":
            case "stand up":
                lastAssignedActivity = "StandUp";
                yield return StartCoroutine(DoStandUp());
                lastAssignedActivity = "";
                break;

            case "eat":
            case "eating":
                lastAssignedActivity = "Eating";
                yield return StartCoroutine(DoEat());
                lastAssignedActivity = "";
                break;

            case "cook":
            case "cooking":
                lastAssignedActivity = "Cooking";
                yield return StartCoroutine(DoCook());
                lastAssignedActivity = "";
                break;

            case "open":
            case "opening":
                lastAssignedActivity = "Opening";
                yield return StartCoroutine(DoOpen());
                lastAssignedActivity = "";
                break;

            case "laying":
            case "sleep":
                lastAssignedActivity = "Laying";
                yield return StartCoroutine(DoLaying());
                lastAssignedActivity = "";
                break;

            case "watch":
            case "watching":
                lastAssignedActivity = "Watching";
                yield return StartCoroutine(DoWatching());
                lastAssignedActivity = "";
                break;

            case "read":
            case "reading":
            case "dadreading":
                lastAssignedActivity = "Reading";
                yield return StartCoroutine(DoReading());
                lastAssignedActivity = "";
                break;

            case "clean":
            case "cleaning":
            case "dadclean":
            case "dadcleaning":
                lastAssignedActivity = "Cleaning";
                yield return StartCoroutine(DoCleaning());
                lastAssignedActivity = "";
                break;

            case "phone":
            case "usingphone":
            case "dadphone":
                lastAssignedActivity = "UsingPhone";
                yield return StartCoroutine(DoPhoneUse());
                lastAssignedActivity = "";
                break;

            case "type":
            case "typing":
                lastAssignedActivity = "Typing";
                yield return StartCoroutine(DoTyping());
                lastAssignedActivity = "";
                break;

            case "pickup":
            case "pickingup":
                lastAssignedActivity = "PickingUp";
                yield return StartCoroutine(DoPickUp());
                lastAssignedActivity = "";
                break;

            case "putdown":
            case "puttingdown":
                lastAssignedActivity = "PuttingDown";
                yield return StartCoroutine(DoPutDown());
                lastAssignedActivity = "";
                break;

            case "standing":
                lastAssignedActivity = "Standing";
                yield return StartCoroutine(DoReturnToStanding());
                lastAssignedActivity = "";
                break;

            default:
                Debug.LogWarning($"[{userID}] Unknown activity: {activity}");
                break;
        }

        IsBusy = false;
    }

    public IEnumerator ReturnToStanding()
    {
        IsBusy = true;
        yield return StartCoroutine(DoReturnToStanding());
        if (_dsm != null) _dsm.ForceObjectSync();
        IsBusy = false;
    }

    public bool HasInteractionContext =>
        !string.IsNullOrEmpty(interactionId) && interactionPartner != null;

    public void SetInteractionContext(
        string id, string phase, string jointAction, UserEntity partner)
    {
        interactionId       = id ?? "";
        interactionPhase    = phase ?? "";
        expectedJointAction = jointAction ?? "";
        interactionPartner  = partner;
        handoverQualityPassed = false;
        handoverObjectSupported = false;
        handoverArmReachValid = false;
        handoverObstructionFree = false;
        handoverQualityReason = "not_evaluated";
    }

    public void SetInteractionPhase(string phase)
    {
        interactionPhase = phase ?? "";
    }

    public void SetVerifiedTransferContext(
        string id, string phase, string jointAction, UserEntity partner,
        string objectId, string ownerBefore, string ownerAfter)
    {
        SetInteractionContext(id, phase, jointAction, partner);
        SetObjectTransferEvidence(
            objectId, ownerBefore, ownerAfter, true);
    }

    public void ClearInteractionContext()
    {
        interactionId       = "";
        interactionPhase    = "";
        expectedJointAction = "";
        interactionPartner  = null;
        interactionObjectId = "";
        objectOwnerBefore   = "";
        objectOwnerAfter    = "";
        objectTransferSucceeded = false;
        handoverQualityPassed = false;
        handoverObjectSupported = false;
        handoverArmReachValid = false;
        handoverObstructionFree = false;
        handoverQualityReason = "not_evaluated";
    }

    BehaviorItem FindBehaviorItem(string activityName)
    {
        if (_allItems == null) return null;
        foreach (var bi in _allItems)
        {
            if (bi != null && string.Equals(
                bi.activity, activityName, StringComparison.OrdinalIgnoreCase))
                return bi;
        }
        return null;
    }

    void SetObjectTransferEvidence(
        string objectId, string ownerBefore, string ownerAfter, bool succeeded)
    {
        interactionObjectId     = objectId ?? "";
        objectOwnerBefore       = ownerBefore ?? "";
        objectOwnerAfter        = ownerAfter ?? "";
        objectTransferSucceeded = succeeded;
    }

    public IEnumerator BeginHandoverObject(string activityName, string objectId)
    {
        BehaviorItem source = FindBehaviorItem(activityName);
        if (source == null || source.item == null)
        {
            Debug.LogError($"[Handover] {userID} has no held item for {activityName}.");
            yield break;
        }

        GameObject item = source.item;
        _handoverObjectState = new HandoverObjectState
        {
            objectId             = objectId,
            objectName           = item.name,
            item                 = item,
            originalParent       = item.transform.parent,
            originalLocalPosition = item.transform.localPosition,
            originalLocalRotation = item.transform.localRotation,
            originalLocalScale    = item.transform.localScale,
            sourceBehaviorItem    = source,
            ownerBefore           = userID,
            ownerAfter            = "",
            transferSucceeded     = false,
        };

        item.SetActive(true);
        if (source.item2 != null) source.item2.SetActive(false);
        if (source.sceneCounterpart != null) source.sceneCounterpart.SetActive(false);
        if (source.sceneCounterpart2 != null) source.sceneCounterpart2.SetActive(false);
        SetObjectTransferEvidence(objectId, userID, "", false);

        yield return StartCoroutine(PostPickupEvent(item.name, objectId, interactionId));
        if (_dsm != null) _dsm.ForceObjectSync();
        Debug.Log($"[Handover] {objectId} initial owner={userID}");
    }

    public IEnumerator TransferHandoverObjectTo(
        UserEntity receiver, string receiverActivityName,
        Action onContact = null)
    {
        HandoverObjectState state = _handoverObjectState;
        if (state == null || state.item == null || receiver == null)
        {
            Debug.LogError("[Handover] Cannot transfer: source object or receiver is missing.");
            yield break;
        }

        BehaviorItem target = receiver.FindBehaviorItem(receiverActivityName);
        if (target == null || target.item == null || target.item.transform.parent == null)
        {
            Debug.LogError($"[Handover] {receiver.userID} has no target hand item for {receiverActivityName}.");
            yield break;
        }

        state.receiverTemplate = target.item;
        target.item.SetActive(false);

        // The object stays supported by a hand for the entire exchange.  It is
        // held by the giver until contact, then re-parented directly to the
        // receiver's hand and eased into that hand's authored grip pose.
        Transform receiverParent = target.item.transform.parent;
        onContact?.Invoke();
        yield return new WaitForSeconds(0.20f);

        state.item.transform.SetParent(receiverParent, true);
        Vector3 startLocalPosition = state.item.transform.localPosition;
        Quaternion supportedLocalRotation = state.item.transform.localRotation;
        Vector3 targetLocalPosition = target.item.transform.localPosition;

        float duration = Mathf.Clamp(handoverTransferDuration * 0.25f, 0.18f, 0.35f);
        float elapsed = 0f;
        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / duration);
            float smooth = t * t * (3f - 2f * t);
            state.item.transform.localPosition = Vector3.Lerp(
                startLocalPosition, targetLocalPosition, smooth);
            state.item.transform.localRotation = supportedLocalRotation;
            yield return null;
        }

        state.item.transform.localPosition = targetLocalPosition;
        state.item.transform.localRotation = supportedLocalRotation;
        state.item.transform.localScale    = target.item.transform.localScale;
        state.ownerAfter = receiver.userID;

        _handoverObjectState = null;
        receiver._handoverObjectState = state;
        SetObjectTransferEvidence(state.objectId, state.ownerBefore, state.ownerAfter, false);
        receiver.SetObjectTransferEvidence(
            state.objectId, state.ownerBefore, state.ownerAfter, false);

        yield return StartCoroutine(PostHandoverTransferEvent(state, receiver));
        SetObjectTransferEvidence(
            state.objectId, state.ownerBefore, state.ownerAfter, state.transferSucceeded);
        receiver.SetObjectTransferEvidence(
            state.objectId, state.ownerBefore, state.ownerAfter, state.transferSucceeded);

        if (_dsm != null) _dsm.ForceObjectSync();
        if (receiver._dsm != null) receiver._dsm.ForceObjectSync();
        Debug.Log($"[Handover] id={interactionId} object={state.objectId} "
                + $"owner {state.ownerBefore}->{state.ownerAfter} "
                + $"verified={state.transferSucceeded}");
    }

    public IEnumerator RecordHandoverPutdownEvent()
    {
        HandoverObjectState state = _handoverObjectState;
        if (state == null || state.item == null) yield break;
        yield return StartCoroutine(PostPutdownEvent(state.objectId, false));
    }

    public IEnumerator EndHandoverObject(bool postPutdownEvent = true)
    {
        HandoverObjectState state = _handoverObjectState;
        if (state == null || state.item == null) yield break;

        if (postPutdownEvent)
            yield return StartCoroutine(PostPutdownEvent(state.objectId, false));

        state.item.transform.SetParent(state.originalParent, false);
        state.item.transform.localPosition = state.originalLocalPosition;
        state.item.transform.localRotation = state.originalLocalRotation;
        state.item.transform.localScale    = state.originalLocalScale;
        state.item.SetActive(false);
        if (state.receiverTemplate != null) state.receiverTemplate.SetActive(false);
        if (state.sourceBehaviorItem != null)
        {
            if (state.sourceBehaviorItem.sceneCounterpart != null)
                state.sourceBehaviorItem.sceneCounterpart.SetActive(true);
            if (state.sourceBehaviorItem.sceneCounterpart2 != null)
                state.sourceBehaviorItem.sceneCounterpart2.SetActive(true);
        }
        _handoverObjectState = null;
        if (_dsm != null) _dsm.ForceObjectSync();
    }

    public float InteractionPartnerDistance()
    {
        if (interactionPartner == null) return -1f;
        Vector3 a = transform.position;
        Vector3 b = interactionPartner.transform.position;
        a.y = b.y = 0f;
        return Vector3.Distance(a, b);
    }

    public Transform GetHandoverHandTransform()
    {
        if (anim != null && anim.isHuman)
        {
            HumanBodyBones bone = _handoverIKGoal == AvatarIKGoal.LeftHand
                ? HumanBodyBones.LeftHand : HumanBodyBones.RightHand;
            Transform hand = anim.GetBoneTransform(bone);
            if (hand != null) return hand;
        }
        return transform;
    }

    bool IsUnder(Transform child, Transform ancestor)
    {
        if (child == null || ancestor == null) return false;
        for (Transform t = child; t != null; t = t.parent)
            if (t == ancestor) return true;
        return false;
    }

    void SelectHandoverHand(GameObject handItem)
    {
        if (anim == null || !anim.isHuman || handItem == null) return;
        Transform left = anim.GetBoneTransform(HumanBodyBones.LeftHand);
        Transform right = anim.GetBoneTransform(HumanBodyBones.RightHand);
        bool useLeft = IsUnder(handItem.transform, left);
        if (!useLeft && !IsUnder(handItem.transform, right) && left != null && right != null)
        {
            useLeft = Vector3.Distance(handItem.transform.position, left.position)
                    < Vector3.Distance(handItem.transform.position, right.position);
        }
        _handoverIKGoal = useLeft ? AvatarIKGoal.LeftHand : AvatarIKGoal.RightHand;
        _handoverIKHint = useLeft ? AvatarIKHint.LeftElbow : AvatarIKHint.RightElbow;
    }

    public bool SelectHandoverHandForCurrentObject()
    {
        if (_handoverObjectState == null || _handoverObjectState.item == null)
            return false;
        SelectHandoverHand(_handoverObjectState.item);
        return GetHandoverHandTransform() != transform;
    }

    public void MakeCurrentHandoverObjectUpright()
    {
        if (_handoverObjectState == null || _handoverObjectState.item == null) return;
        GameObject item = _handoverObjectState.item;
        MeshFilter[] meshes = item.GetComponentsInChildren<MeshFilter>(true);
        MeshFilter longestMesh = null;
        Vector3 longestAxis = Vector3.up;
        float longestSize = 0f;
        foreach (MeshFilter mesh in meshes)
        {
            if (mesh == null || mesh.sharedMesh == null) continue;
            Vector3 size = mesh.sharedMesh.bounds.size;
            float candidate = Mathf.Max(size.x, Mathf.Max(size.y, size.z));
            if (candidate <= longestSize) continue;
            longestSize = candidate;
            longestMesh = mesh;
            longestAxis = size.x >= size.y && size.x >= size.z ? Vector3.right
                : (size.y >= size.z ? Vector3.up : Vector3.forward);
        }
        if (longestMesh == null) return;
        Vector3 worldAxis = longestMesh.transform.TransformDirection(longestAxis).normalized;
        if (Vector3.Dot(worldAxis, Vector3.up) < 0f) worldAxis = -worldAxis;
        item.transform.rotation = Quaternion.FromToRotation(worldAxis, Vector3.up)
                                * item.transform.rotation;
    }

    public bool TryGetCurrentHandoverObjectCenter(out Vector3 center)
    {
        center = transform.position + Vector3.up * handoverContactHeight;
        if (_handoverObjectState == null || _handoverObjectState.item == null)
            return false;

        Renderer[] renderers = _handoverObjectState.item
            .GetComponentsInChildren<Renderer>(true);
        Renderer first = null;
        foreach (Renderer renderer in renderers)
        {
            if (renderer == null) continue;
            first = renderer;
            break;
        }
        if (first == null)
        {
            center = _handoverObjectState.item.transform.position;
            return true;
        }

        Bounds bounds = first.bounds;
        foreach (Renderer renderer in renderers)
        {
            if (renderer == null || renderer == first)
                continue;
            bounds.Encapsulate(renderer.bounds);
        }
        center = bounds.center;
        return true;
    }

    public bool TryGetCurrentHandoverFocus(out Vector3 center)
    {
        return TryGetCurrentHandoverObjectCenter(out center);
    }

    public bool AlignCurrentHandoverObjectCenter(Vector3 targetCenter)
    {
        if (_handoverObjectState == null || _handoverObjectState.item == null)
            return false;
        MakeCurrentHandoverObjectUpright();
        Vector3 currentCenter;
        if (!TryGetCurrentHandoverObjectCenter(out currentCenter)) return false;
        Vector3 offset = targetCenter - currentCenter;
        _handoverObjectState.item.transform.position += offset;
        Debug.Log($"[HandoverVisual] Aligned {_handoverObjectState.item.name} "
                + $"center {currentCenter:F3}->{targetCenter:F3} offset={offset:F3}");
        return true;
    }

    public bool PlaceCurrentHandoverObjectAt(Vector3 targetCenter)
    {
        if (_handoverObjectState == null || _handoverObjectState.item == null)
            return false;

        GameObject item = _handoverObjectState.item;
        item.transform.SetParent(null, true);
        bool aligned = AlignCurrentHandoverObjectCenter(targetCenter);
        if (aligned)
        {
            Debug.Log($"[PutdownVisual] {userID} placed {item.name} "
                    + $"at sink center={targetCenter:F3}");
        }
        return aligned;
    }

    public void EnsureCurrentHandoverObjectVisible()
    {
        if (_handoverObjectState == null || _handoverObjectState.item == null) return;
        GameObject item = _handoverObjectState.item;
        Color visibleWater = new Color(0.12f, 0.58f, 0.95f, 1f);
        int changedMaterials = 0;
        int enabledRenderers = 0;
        foreach (Renderer renderer in item.GetComponentsInChildren<Renderer>(true))
        {
            if (!renderer.gameObject.activeSelf)
                renderer.gameObject.SetActive(true);
            renderer.enabled = true;
            enabledRenderers++;
            Material[] materials = renderer.materials;
            for (int i = 0; i < materials.Length; i++)
            {
                Material material = materials[i];
                if (material == null || material.renderQueue < 2500) continue;
                if (material.HasProperty("_Color"))
                    material.SetColor("_Color", visibleWater);
                if (material.HasProperty("_BaseColor"))
                    material.SetColor("_BaseColor", visibleWater);
                if (material.HasProperty("_Mode")) material.SetFloat("_Mode", 0f);
                if (material.HasProperty("_Surface")) material.SetFloat("_Surface", 0f);
                if (material.HasProperty("_SrcBlend")) material.SetFloat("_SrcBlend", 1f);
                if (material.HasProperty("_DstBlend")) material.SetFloat("_DstBlend", 0f);
                if (material.HasProperty("_ZWrite")) material.SetFloat("_ZWrite", 1f);
                material.DisableKeyword("_ALPHABLEND_ON");
                material.DisableKeyword("_ALPHAPREMULTIPLY_ON");
                material.DisableKeyword("_SURFACE_TYPE_TRANSPARENT");
                material.renderQueue = 2000;
                changedMaterials++;
            }
            renderer.materials = materials;
        }
        Debug.Log($"[HandoverVisual] Enhanced tracked object {item.name}; "
                + $"enabledRenderers={enabledRenderers} opaqueMaterials={changedMaterials}");
    }

    public bool SelectHandoverHandForActivity(string activityName)
    {
        BehaviorItem item = FindBehaviorItem(activityName);
        if (item == null || item.item == null) return false;
        SelectHandoverHand(item.item);
        return GetHandoverHandTransform() != transform;
    }

    public Vector3 GetHandoverHandPosition()
    {
        Transform hand = GetHandoverHandTransform();
        if (hand != transform) return hand.position;
        return transform.position + Vector3.up * handoverContactHeight
             + transform.forward * 0.35f;
    }

    public Vector3 GetHandoverContactPoint(UserEntity partner)
    {
        if (partner == null) return GetHandoverHandPosition();
        Vector3 point = (GetHandoverHandPosition() +
                         partner.GetHandoverHandPosition()) * 0.5f;
        float floorY = (transform.position.y + partner.transform.position.y) * 0.5f;
        point.y = Mathf.Max(point.y, floorY + handoverContactHeight);
        return point;
    }

    public float InteractionHandsDistance()
    {
        if (interactionPartner == null) return -1f;
        return Vector3.Distance(
            GetHandoverHandPosition(),
            interactionPartner.GetHandoverHandPosition());
    }

    public bool InteractionHandsClose()
    {
        float distance = InteractionHandsDistance();
        return distance >= 0f && distance <= handoverHandsCloseThreshold;
    }

    public void BeginHandoverReach(Vector3 handTarget)
    {
        CurrentHandoverContactPoint = handTarget;
        _handoverIKTarget = handTarget;
        Transform shoulder = GetHandoverShoulderTransform();
        float side = _handoverIKGoal == AvatarIKGoal.LeftHand ? -1f : 1f;
        Vector3 basePoint = shoulder != null
            ? shoulder.position : transform.position + Vector3.up * 1.35f;
        _handoverElbowTarget = basePoint + transform.right * (0.34f * side)
            + transform.forward * 0.20f - Vector3.up * 0.12f;
        _handoverIKTargetWeight = handoverIKWeight;
        _handoverIKActive = true;
    }

    public bool BeginObjectInteractionReach(
        Transform targetAnchor, Vector3 worldTarget)
    {
        if (anim == null || !anim.isHuman || targetAnchor == null)
            return false;

        Vector3 targetInCharacterSpace = transform.InverseTransformPoint(worldTarget);
        bool useLeftHand = targetInCharacterSpace.x < -0.08f;
        _objectIKGoal = useLeftHand
            ? AvatarIKGoal.LeftHand : AvatarIKGoal.RightHand;
        _objectIKHint = useLeftHand
            ? AvatarIKHint.LeftElbow : AvatarIKHint.RightElbow;
        _objectIKAnchor = targetAnchor;
        _objectIKTargetLocal = targetAnchor.InverseTransformPoint(worldTarget);
        _objectIKTargetWorld = worldTarget;
        _objectIKTargetWeight = objectInteractionIKWeight;
        _objectIKUseRotation = false;
        _objectIKRotationWeight = 0f;
        _objectIKActive = true;

        Debug.Log($"[ObjectIK] {userID} begin "
                + $"hand={(useLeftHand ? "left" : "right")} "
                + $"target={worldTarget:F3} anchor={targetAnchor.name}");
        return true;
    }

    public void EndObjectInteractionReach()
    {
        _objectIKTargetWeight = 0f;
        _objectIKUseRotation = false;
        _objectIKRotationWeight = 0f;
    }

    public void SetObjectInteractionHandRotation(
        Quaternion worldRotation, float weight = 0.55f)
    {
        _objectIKRotation = worldRotation;
        _objectIKRotationWeight = Mathf.Clamp01(weight);
        _objectIKUseRotation = _objectIKRotationWeight > 0f;
    }

    public float CurrentObjectInteractionReachDistance()
    {
        Transform shoulder = GetObjectInteractionShoulderTransform();
        if (shoulder == null) return -1f;
        return Vector3.Distance(shoulder.position, CurrentObjectInteractionTarget());
    }

    public string CurrentObjectInteractionAnchorName =>
        _objectIKTargetWeight > 0f && _objectIKAnchor != null
            ? _objectIKAnchor.name : "";

    public Transform CurrentObjectInteractionAnchorTransform =>
        _objectIKTargetWeight > 0f ? _objectIKAnchor : null;

    public Transform GetObjectInteractionHandTransform()
    {
        if (anim == null || !anim.isHuman) return transform;
        HumanBodyBones bone = _objectIKGoal == AvatarIKGoal.LeftHand
            ? HumanBodyBones.LeftHand : HumanBodyBones.RightHand;
        Transform hand = anim.GetBoneTransform(bone);
        return hand != null ? hand : transform;
    }

    public void EndHandoverReach()
    {
        _handoverIKTargetWeight = 0f;
        CurrentHandoverContactPoint = Vector3.zero;
    }

    public void BeginTwoHandCarry(Vector3 objectCenter, float halfWidth = 0.11f)
    {
        _twoHandCarryCenterLocal = transform.InverseTransformPoint(objectCenter);
        _twoHandCarryHalfWidth = Mathf.Clamp(halfWidth, 0.07f, 0.18f);
        _twoHandCarryIKTargetWeight = 0.92f;
        _twoHandCarryIKActive = true;
    }

    public void EndTwoHandCarry()
    {
        _twoHandCarryIKTargetWeight = 0f;
    }

    public void SetPreserveHeldItems(bool preserve)
    {
        _preserveHeldItems = preserve;
    }

    void OnAnimatorIK(int layerIndex)
    {
        if (anim != null && anim.isHuman &&
            (_twoHandCarryIKActive || _twoHandCarryIKCurrentWeight > 0f))
        {
            _twoHandCarryIKCurrentWeight = Mathf.MoveTowards(
                _twoHandCarryIKCurrentWeight,
                _twoHandCarryIKTargetWeight,
                Time.deltaTime * 4.5f);

            Vector3 center = transform.TransformPoint(_twoHandCarryCenterLocal);
            // Humanoid IK targets the wrist rather than the centre of the palm.
            // Raising the wrists slightly places the palms against the bowl rim
            // instead of leaving both hands visibly hanging below the object.
            const float wristToPalmHeight = 0.045f;
            Vector3 leftTarget = center - transform.right * _twoHandCarryHalfWidth
                + Vector3.up * wristToPalmHeight;
            Vector3 rightTarget = center + transform.right * _twoHandCarryHalfWidth
                + Vector3.up * wristToPalmHeight;
            Vector3 leftElbow = transform.position + Vector3.up * 1.10f
                - transform.right * 0.38f + transform.forward * 0.16f;
            Vector3 rightElbow = transform.position + Vector3.up * 1.10f
                + transform.right * 0.38f + transform.forward * 0.16f;

            anim.SetIKPositionWeight(AvatarIKGoal.LeftHand,
                _twoHandCarryIKCurrentWeight);
            anim.SetIKPositionWeight(AvatarIKGoal.RightHand,
                _twoHandCarryIKCurrentWeight);
            anim.SetIKRotationWeight(AvatarIKGoal.LeftHand, 0f);
            anim.SetIKRotationWeight(AvatarIKGoal.RightHand, 0f);
            anim.SetIKPosition(AvatarIKGoal.LeftHand, leftTarget);
            anim.SetIKPosition(AvatarIKGoal.RightHand, rightTarget);
            anim.SetIKHintPositionWeight(AvatarIKHint.LeftElbow,
                _twoHandCarryIKCurrentWeight * 0.85f);
            anim.SetIKHintPositionWeight(AvatarIKHint.RightElbow,
                _twoHandCarryIKCurrentWeight * 0.85f);
            anim.SetIKHintPosition(AvatarIKHint.LeftElbow, leftElbow);
            anim.SetIKHintPosition(AvatarIKHint.RightElbow, rightElbow);
            anim.SetLookAtWeight(_twoHandCarryIKCurrentWeight * 0.25f);
            anim.SetLookAtPosition(center);

            if (_twoHandCarryIKTargetWeight <= 0f &&
                _twoHandCarryIKCurrentWeight <= 0.001f)
            {
                _twoHandCarryIKCurrentWeight = 0f;
                _twoHandCarryIKActive = false;
            }
            return;
        }

        if (anim != null && anim.isHuman &&
            (_objectIKActive || _objectIKCurrentWeight > 0f))
        {
            _objectIKCurrentWeight = Mathf.MoveTowards(
                _objectIKCurrentWeight,
                _objectIKTargetWeight,
                Time.deltaTime * objectInteractionIKBlendSpeed);

            Vector3 target = CurrentObjectInteractionTarget();
            Transform shoulder = GetObjectInteractionShoulderTransform();
            float side = _objectIKGoal == AvatarIKGoal.LeftHand ? -1f : 1f;
            Vector3 shoulderPosition = shoulder != null
                ? shoulder.position : transform.position + Vector3.up * 1.35f;
            Vector3 elbow = shoulderPosition + transform.right * (0.30f * side)
                + transform.forward * 0.16f - Vector3.up * 0.10f;

            anim.SetIKPositionWeight(_objectIKGoal, _objectIKCurrentWeight);
            float rotationWeight = _objectIKUseRotation
                ? _objectIKCurrentWeight * _objectIKRotationWeight : 0f;
            anim.SetIKRotationWeight(_objectIKGoal, rotationWeight);
            anim.SetIKPosition(_objectIKGoal, target);
            if (_objectIKUseRotation)
                anim.SetIKRotation(_objectIKGoal, _objectIKRotation);
            anim.SetIKHintPositionWeight(
                _objectIKHint, _objectIKCurrentWeight * 0.85f);
            anim.SetIKHintPosition(_objectIKHint, elbow);
            anim.SetLookAtWeight(_objectIKCurrentWeight * 0.35f);
            anim.SetLookAtPosition(target);

            if (_objectIKTargetWeight <= 0f &&
                _objectIKCurrentWeight <= 0.001f)
            {
                _objectIKCurrentWeight = 0f;
                _objectIKActive = false;
                _objectIKAnchor = null;
            }
            return;
        }

        if (anim == null || !anim.isHuman ||
            (!_handoverIKActive && _handoverIKCurrentWeight <= 0f))
            return;

        _handoverIKCurrentWeight = Mathf.MoveTowards(
            _handoverIKCurrentWeight,
            _handoverIKTargetWeight,
            Time.deltaTime * 3.5f);

        anim.SetIKPositionWeight(_handoverIKGoal, _handoverIKCurrentWeight);
        anim.SetIKRotationWeight(_handoverIKGoal, 0f);
        anim.SetIKPosition(_handoverIKGoal, _handoverIKTarget);
        anim.SetIKHintPositionWeight(_handoverIKHint, _handoverIKCurrentWeight * 0.85f);
        anim.SetIKHintPosition(_handoverIKHint, _handoverElbowTarget);
        anim.SetLookAtWeight(_handoverIKCurrentWeight * 0.35f);
        anim.SetLookAtPosition(_handoverIKTarget);

        if (_handoverIKTargetWeight <= 0f &&
            _handoverIKCurrentWeight <= 0.001f)
        {
            _handoverIKCurrentWeight = 0f;
            _handoverIKActive = false;
        }
    }

    Vector3 CurrentObjectInteractionTarget()
    {
        if (_objectIKAnchor != null)
            _objectIKTargetWorld =
                _objectIKAnchor.TransformPoint(_objectIKTargetLocal);
        return _objectIKTargetWorld;
    }

    Transform GetObjectInteractionShoulderTransform()
    {
        if (anim == null || !anim.isHuman) return null;
        HumanBodyBones bone = _objectIKGoal == AvatarIKGoal.LeftHand
            ? HumanBodyBones.LeftUpperArm : HumanBodyBones.RightUpperArm;
        return anim.GetBoneTransform(bone);
    }

    Transform GetHandoverShoulderTransform()
    {
        if (anim == null || !anim.isHuman) return null;
        HumanBodyBones bone = _handoverIKGoal == AvatarIKGoal.LeftHand
            ? HumanBodyBones.LeftUpperArm : HumanBodyBones.RightUpperArm;
        return anim.GetBoneTransform(bone);
    }

    float GetAuthoredArmLength()
    {
        if (anim == null || !anim.isHuman) return 0f;
        bool left = _handoverIKGoal == AvatarIKGoal.LeftHand;
        Transform upper = anim.GetBoneTransform(left
            ? HumanBodyBones.LeftUpperArm : HumanBodyBones.RightUpperArm);
        Transform lower = anim.GetBoneTransform(left
            ? HumanBodyBones.LeftLowerArm : HumanBodyBones.RightLowerArm);
        Transform hand = anim.GetBoneTransform(left
            ? HumanBodyBones.LeftHand : HumanBodyBones.RightHand);
        if (upper == null || lower == null || hand == null) return 0f;
        return Vector3.Distance(upper.position, lower.position)
             + Vector3.Distance(lower.position, hand.position);
    }

    public bool EvaluateHandoverQuality(UserEntity partner, bool obstructionFree,
        out string reason)
    {
        handoverObstructionFree = obstructionFree;
        float handsDistance = partner != null ? Vector3.Distance(
            GetHandoverHandPosition(), partner.GetHandoverHandPosition()) : -1f;
        bool handsClose = handsDistance >= 0f &&
            handsDistance <= Mathf.Min(handoverHandsCloseThreshold, 0.22f);

        handoverObjectSupported = _handoverObjectState != null &&
            _handoverObjectState.item != null &&
            IsUnder(_handoverObjectState.item.transform, GetHandoverHandTransform());

        Transform shoulder = GetHandoverShoulderTransform();
        float armLength = GetAuthoredArmLength();
        float reach = shoulder != null
            ? Vector3.Distance(shoulder.position, GetHandoverHandPosition()) : 999f;
        handoverArmReachValid = armLength > 0.1f && reach <= armLength * 1.15f;

        bool partnerDistanceValid = partner != null &&
            InteractionPartnerDistance() >= 0.68f &&
            InteractionPartnerDistance() <= 1.20f;
        handoverQualityPassed = obstructionFree && handsClose &&
            handoverObjectSupported && handoverArmReachValid && partnerDistanceValid;

        if (!obstructionFree) reason = "obstructed_handover_space";
        else if (!partnerDistanceValid) reason = "invalid_partner_distance";
        else if (!handsClose) reason = $"hands_too_far_{handsDistance:F3}m";
        else if (!handoverObjectSupported) reason = "object_not_supported_by_giver_hand";
        else if (!handoverArmReachValid) reason = "arm_reach_exceeds_authored_length";
        else reason = "passed";
        handoverQualityReason = reason;

        if (partner != null)
        {
            partner.handoverQualityPassed = handoverQualityPassed;
            partner.handoverObjectSupported = handoverObjectSupported;
            partner.handoverArmReachValid = partner.EvaluateOwnArmReach();
            partner.handoverObstructionFree = obstructionFree;
            partner.handoverQualityReason = reason;
            handoverArmReachValid = handoverArmReachValid && partner.handoverArmReachValid;
            handoverQualityPassed = handoverQualityPassed && partner.handoverArmReachValid;
            partner.handoverQualityPassed = handoverQualityPassed;
            if (!partner.handoverArmReachValid)
            {
                reason = "receiver_arm_reach_exceeds_authored_length";
                handoverQualityReason = reason;
                partner.handoverQualityReason = reason;
            }
        }
        return handoverQualityPassed;
    }

    bool EvaluateOwnArmReach()
    {
        Transform shoulder = GetHandoverShoulderTransform();
        float armLength = GetAuthoredArmLength();
        return shoulder != null && armLength > 0.1f &&
            Vector3.Distance(shoulder.position, GetHandoverHandPosition()) <= armLength * 1.15f;
    }

    public bool FacesInteractionPartner(float cosineThreshold = 0.55f)
    {
        if (interactionPartner == null) return false;
        Vector3 toPartner = interactionPartner.transform.position - transform.position;
        toPartner.y = 0f;
        Vector3 forward = transform.forward;
        forward.y = 0f;
        if (toPartner.sqrMagnitude < 0.0001f || forward.sqrMagnitude < 0.0001f)
            return false;
        return Vector3.Dot(forward.normalized, toPartner.normalized) >= cosineThreshold;
    }

    public bool FacesEachOther(float cosineThreshold = 0.55f)
    {
        return FacesInteractionPartner(cosineThreshold) &&
               interactionPartner != null &&
               interactionPartner.FacesInteractionPartner(cosineThreshold);
    }

    public IEnumerator MoveToInteractionSpot(Transform spot, bool facePartner = true)
    {
        if (IsBusy) yield break;
        IsBusy = true;
        if (spot != null)
        {
            SetActivity("Walking");
            yield return StartCoroutine(NavWalkTo(
                spot.position, false, INTERACTION_NAV_SAMPLE_RADIUS));
            Vector3 actual = transform.position;
            Vector3 authored = spot.position;
            actual.y = 0f;
            authored.y = 0f;
            float placementError = Vector3.Distance(actual, authored);
            LastInteractionPlacementError = placementError;
            Debug.Log($"[InteractionDistance] {userID} spot={spot.name} "
                    + $"placementError={placementError:F3}m");
            if (placementError > 0.20f)
                Debug.LogWarning(
                    $"[InteractionDistance] {userID} could not reach the authored "
                    + $"interaction position closely enough: {placementError:F3}m");
        }
        if (facePartner) FaceInteractionPartner();
        SetActivity("Standing");
        PlayAnim(STATE_STANDING);
        IsBusy = false;
    }

    public void AlignToInteractionPosition(Vector3 worldPosition)
    {
        worldPosition.y = 0f;
        if (agent != null && agent.enabled)
        {
            NavMeshHit hit;
            if (NavMesh.SamplePosition(
                    worldPosition, out hit, INTERACTION_NAV_SAMPLE_RADIUS,
                    NavMesh.AllAreas))
                agent.Warp(hit.position);
        }
        // Warp keeps the path origin on NavMesh but may also move the visible
        // transform back to the sampled boundary.  Apply the already-validated
        // collision-free interaction position last.
        transform.position = worldPosition;
        StartCoroutine(PostShadowPoint());
    }

    public IEnumerator MoveToInteractionSeat(Transform spot)
    {
        if (IsBusy || spot == null) yield break;
        IsBusy = true;
        SetActivity("Walking");
        PlayAnim(STATE_WALK);
        yield return StartCoroutine(NavWalkTo(spot.position, true));
        yield return StartCoroutine(SmoothRotateTo(spot.forward));
        TeleportToSeat(spot);
        SetActivity("Standing");
        PlayAnim(STATE_STANDING);
        IsBusy = false;
    }

    public void ExitInteractionSeat()
    {
        isSitting = false;
        Vector3 position = transform.position;
        position.y = 0f;
        transform.position = position;
        if (agent != null) agent.Warp(position);
        StartCoroutine(PostShadowPoint());
    }

    public IEnumerator MoveToInteractionPoint(Vector3 worldPosition, Vector3 faceDirection)
    {
        if (IsBusy) yield break;
        IsBusy = true;
        SetActivity("Walking");
        PlayAnim(STATE_WALK);
        yield return StartCoroutine(NavWalkTo(worldPosition, false));
        faceDirection.y = 0f;
        if (faceDirection.sqrMagnitude > 0.0001f)
            yield return StartCoroutine(SmoothRotateTo(faceDirection.normalized));
        SetActivity("Standing");
        PlayAnim(STATE_STANDING);
        IsBusy = false;
    }

    public void FaceInteractionPartner()
    {
        if (interactionPartner == null) return;
        Vector3 direction = interactionPartner.transform.position - transform.position;
        direction.y = 0f;
        if (direction.sqrMagnitude < 0.0001f) return;
        transform.rotation = Quaternion.LookRotation(direction.normalized);
        StartCoroutine(PostShadowPoint());
    }

    public void BeginInteractionPose(string activity, string animatorState)
    {
        IsBusy = true;
        lastAssignedActivity = activity;
        SetActivity(activity);
        PlayAnim(animatorState);
    }

    public void EndInteractionPose()
    {
        lastAssignedActivity = "";
        SetActivity("Standing");
        PlayAnim(STATE_STANDING);
        IsBusy = false;
    }

    /// <summary>
    /// Ends the current capture label without changing the visible animation.
    /// This prevents the automatic camera from recording transition work
    /// (such as picking up a bowl) under the preceding action label.
    /// </summary>
    public void SuspendInteractionCapture()
    {
        lastAssignedActivity = "";
        SetActivity("Standing");
        IsBusy = false;
    }

    public IEnumerator MoveToSpotAndHold(string action, Transform spot)
    {
        if (IsBusy) yield break;
        IsBusy = true;

        bool useSeat = SeatActions.Contains(action);
        if (spot != null)
        {
            SetActivity("Walking");
            PlayAnim(STATE_WALK);
            yield return StartCoroutine(NavWalkTo(spot.position, useSeat));
            yield return StartCoroutine(SmoothRotateTo(spot.forward));
            if (useSeat) TeleportToSeat(spot);
        }

        if (HeldActions.Contains(action))
        {
            PreActivateHeldObject(action);
            yield return new WaitForSeconds(0.5f);
        }

        if (action == "Watching")
        {
            SetTVActive(true);
            StartCoroutine(PostDeviceState("tv", "on"));
        }

        PlayAnim(ActionToAnimState(action));
        SetActivity(action);
        lastAssignedActivity = action;
        IsBusy = false;
    }

    public void SetAnim(string s) => PlayAnim(s);

    IEnumerator DoDrink()
    {
        if (drinkingPickupSpot != null)
        {
            SetActivity("Walking");
            yield return StartCoroutine(NavWalkTo(drinkingPickupSpot.position, false));
            yield return new WaitForSeconds(0.3f);
            PreActivateHeldObject("Drinking");
            yield return new WaitForSeconds(0.5f);
        }
        Transform spot = ConsumeOverride();
        if (spot != null)
        {
            yield return StartCoroutine(NavWalkTo(spot.position, false));
            yield return StartCoroutine(SmoothRotateTo(spot.forward));
        }
        SetActivity("Drinking");
        PlayAnim(STATE_DRINK);
        yield return new WaitForSeconds(drinkDuration);
        if (drinkingPutdownSpot != null)
        {
            SetActivity("Walking");
            yield return StartCoroutine(NavWalkTo(drinkingPutdownSpot.position, false));
            yield return new WaitForSeconds(0.3f);
            yield return ClearHeldObject();
            yield return new WaitForSeconds(0.5f);
        }
        if (!skipReturnToStanding && standingSpot != null)
            yield return StartCoroutine(NavWalkTo(standingSpot.position, false));
        SetActivity("Standing");
        PlayAnim(STATE_STANDING);
    }

    IEnumerator DoSittingDrink()
    {
        if (drinkingPickupSpot != null)
        {
            SetActivity("Walking");
            yield return StartCoroutine(NavWalkTo(drinkingPickupSpot.position, false));
            yield return new WaitForSeconds(0.3f);
            PreActivateHeldObject("SeatedDrinking");
            yield return new WaitForSeconds(0.5f);
        }
        Transform spot = ConsumeOverride();
        if (spot != null)
        {
            yield return StartCoroutine(NavWalkTo(spot.position, true));
            yield return StartCoroutine(SmoothRotateTo(spot.forward));
            TeleportToSeat(spot);
        }
        SetActivity("SeatedDrinking");
        PlayAnim(STATE_DRINKING_SEATED);
        yield return new WaitForSeconds(drinkDuration);
        if (drinkingPutdownSpot != null)
        {
            yield return StartCoroutine(DoStandUp());
            SetActivity("Walking");
            yield return StartCoroutine(NavWalkTo(drinkingPutdownSpot.position, false));
            yield return new WaitForSeconds(0.3f);
            yield return ClearHeldObject();
            yield return new WaitForSeconds(0.5f);
        }
        if (!skipReturnToStanding && standingSpot != null)
            yield return StartCoroutine(NavWalkTo(standingSpot.position, false));
        SetActivity("Standing");
        PlayAnim(STATE_STANDING);
    }

    IEnumerator DoSitting()
    {
        Transform spot = ConsumeOverride();
        if (spot == null) { Warn("sittingSpot"); yield break; }
        SetActivity("Walking");
        yield return StartCoroutine(NavWalkTo(spot.position, true));
        yield return StartCoroutine(SmoothRotateTo(spot.forward));
        TeleportToSeat(spot);
        SetActivity("Sitting");
        PlayAnim(STATE_SITTING);
        yield return new WaitForSeconds(activityHoldDuration);
        yield return StartCoroutine(DoStandUp());
        if (!skipReturnToStanding && standingSpot != null)
            yield return StartCoroutine(NavWalkTo(standingSpot.position, false));
        SetActivity("Standing");
        PlayAnim(STATE_STANDING);
    }

    IEnumerator DoStandUp()
    {
        SetActivity("StandUp");
        PlayAnim(STATE_STAND_UP);
        yield return new WaitForSeconds(standUpDuration);
        isSitting          = false;
        Vector3 p          = transform.position;
        p.y                = 0f;
        transform.position = p;
        agent.Warp(transform.position);
        SetActivity("Standing");
        PlayAnim(STATE_STANDING);
    }

    IEnumerator DoEat()
    {
        if (eatingPickupSpot != null)
        {
            SetActivity("Walking");
            yield return StartCoroutine(NavWalkTo(eatingPickupSpot.position, false));
            yield return new WaitForSeconds(0.3f);
            PreActivateHeldObject("Eating");
            yield return new WaitForSeconds(0.5f);
        }
        Transform spot = ConsumeOverride();
        if (spot != null)
        {
            yield return StartCoroutine(NavWalkTo(spot.position, true));
            yield return StartCoroutine(SmoothRotateTo(spot.forward));
            TeleportToSeat(spot);
        }
        SetActivity("Eating");
        PlayAnim(STATE_EATING);
        yield return new WaitForSeconds(eatDuration);
        if (eatingPutdownSpot != null)
        {
            yield return StartCoroutine(DoStandUp());
            SetActivity("Walking");
            yield return StartCoroutine(NavWalkTo(eatingPutdownSpot.position, false));
            yield return new WaitForSeconds(0.3f);
            yield return ClearHeldObject();
            yield return new WaitForSeconds(0.5f);
        }
        if (!skipReturnToStanding && standingSpot != null)
            yield return StartCoroutine(NavWalkTo(standingSpot.position, false));
        SetActivity("Standing");
        PlayAnim(STATE_STANDING);
    }

    IEnumerator DoCook()
    {
        if (cookingPickupSpot != null)
        {
            SetActivity("Walking");
            yield return StartCoroutine(NavWalkTo(cookingPickupSpot.position, false));
            yield return new WaitForSeconds(0.3f);
            PreActivateHeldObject("Cooking");
            yield return new WaitForSeconds(0.5f);
        }
        Transform spot = ConsumeOverride();
        if (spot != null)
        {
            yield return StartCoroutine(NavWalkTo(spot.position, false));
            yield return StartCoroutine(SmoothRotateTo(spot.forward));
        }
        SetActivity("Cooking");
        PlayAnim(STATE_COOKING);
        yield return new WaitForSeconds(cookDuration);
        if (cookingPutdownSpot != null)
        {
            SetActivity("Walking");
            yield return StartCoroutine(NavWalkTo(cookingPutdownSpot.position, false));
            yield return new WaitForSeconds(0.3f);
            yield return ClearHeldObject();
            yield return new WaitForSeconds(0.5f);
        }
        if (!skipReturnToStanding && standingSpot != null)
            yield return StartCoroutine(NavWalkTo(standingSpot.position, false));
        SetActivity("Standing");
        PlayAnim(STATE_STANDING);
    }

    IEnumerator DoOpen()
    {
        Transform spot = ConsumeOverride();
        if (spot == null) { Warn("openSpot"); yield break; }
        SetActivity("Walking");
        yield return StartCoroutine(NavWalkTo(spot.position, false));
        yield return StartCoroutine(SmoothRotateTo(spot.forward));
        PlayAnim(STATE_OPENING);
        yield return null;
        SetActivity("Opening");
        if (fridgeDoor != null) yield return StartCoroutine(RotateFridgeDoor(true));
        yield return new WaitForSeconds(openDuration);
        if (fridgeDoor != null) yield return StartCoroutine(RotateFridgeDoor(false));
        if (!skipReturnToStanding && standingSpot != null)
            yield return StartCoroutine(NavWalkTo(standingSpot.position, false));
        SetActivity("Standing");
        PlayAnim(STATE_STANDING);
    }

    /// <summary>
    /// Opens or closes the authored refrigerator door without changing the
    /// current action label. Functional-home sequences use this so the visual
    /// door state and the dataset label remain synchronized.
    /// </summary>
    public IEnumerator SetFridgeDoorOpen(bool opening)
    {
        if (fridgeDoor == null) yield break;
        yield return StartCoroutine(RotateFridgeDoor(opening));
    }

    IEnumerator RotateFridgeDoor(bool opening)
    {
        float targetAngle = opening ? fridgeOpenAngle : 0f;
        LastFridgeDoorTargetAngle = targetAngle;
        LastFridgeDoorMinimumClearance = float.PositiveInfinity;
        LastFridgeDoorBlocked = false;
        float totalAngle = targetAngle - _fridgeDoorCurrentAngle;
        if (fridgeOpenSpeed <= 0.01f ||
            Mathf.Abs(totalAngle) / fridgeOpenSpeed < 0.01f)
            yield break;

        Collider doorCollider = fridgeDoor.GetComponent<Collider>();
        float rotated = 0f;
        while (Mathf.Abs(rotated) < Mathf.Abs(totalAngle))
        {
            float step = Mathf.Sign(totalAngle) * fridgeOpenSpeed * Time.deltaTime;
            if (Mathf.Abs(rotated + step) > Mathf.Abs(totalAngle))
                step = totalAngle - rotated;
            Transform pivot = fridgeHingePoint != null ? fridgeHingePoint : fridgeDoor;
            fridgeDoor.RotateAround(pivot.position, Vector3.up, step);

            Physics.SyncTransforms();
            float clearance = FridgeDoorBodyClearance(doorCollider);
            LastFridgeDoorMinimumClearance = Mathf.Min(
                LastFridgeDoorMinimumClearance, clearance);
            if (stopFridgeDoorOnCharacterCollision &&
                doorCollider != null &&
                FridgeDoorIntersectsCharacter(doorCollider))
            {
                fridgeDoor.RotateAround(pivot.position, Vector3.up, -step);
                Physics.SyncTransforms();
                LastFridgeDoorBlocked = true;
                Debug.LogWarning(
                    $"[{userID}] Refrigerator door stopped before intersecting "
                    + $"the character at angle={_fridgeDoorCurrentAngle:F1} "
                    + $"clearance={LastFridgeDoorMinimumClearance:F3}m. "
                    + "Move the interaction spot farther from the door swing area.");
                yield break;
            }

            rotated += step;
            _fridgeDoorCurrentAngle += step;
            yield return null;
        }

        _fridgeDoorCurrentAngle = targetAngle;
        if (float.IsPositiveInfinity(LastFridgeDoorMinimumClearance))
            LastFridgeDoorMinimumClearance = FridgeDoorBodyClearance(doorCollider);
        Debug.Log($"[FridgeDoor] {userID} "
                + $"state={(opening ? "open" : "closed")} "
                + $"angle={_fridgeDoorCurrentAngle:F1} "
                + $"target={LastFridgeDoorTargetAngle:F1} "
                + $"minimumClearance={LastFridgeDoorMinimumClearance:F3}m "
                + $"blocked={LastFridgeDoorBlocked}");
    }

    bool FridgeDoorIntersectsCharacter(Collider doorCollider)
    {
        foreach (Collider bodyCollider in GetComponentsInChildren<Collider>(true))
        {
            if (bodyCollider == null || bodyCollider == doorCollider ||
                !bodyCollider.enabled || bodyCollider.isTrigger)
                continue;

            Vector3 direction;
            float distance;
            if (Physics.ComputePenetration(
                doorCollider, doorCollider.transform.position,
                doorCollider.transform.rotation,
                bodyCollider, bodyCollider.transform.position,
                bodyCollider.transform.rotation,
                out direction, out distance) && distance > 0.001f)
                return true;
        }

        Vector3 bottom = transform.position + Vector3.up * 0.30f;
        Vector3 top = transform.position + Vector3.up * 1.55f;
        Collider[] overlaps = Physics.OverlapCapsule(
            bottom, top, 0.23f, ~0, QueryTriggerInteraction.Ignore);
        foreach (Collider overlap in overlaps)
        {
            if (overlap == doorCollider ||
                overlap.transform.IsChildOf(doorCollider.transform))
                return true;
        }
        return false;
    }

    float FridgeDoorBodyClearance(Collider doorCollider)
    {
        if (doorCollider == null) return -1f;
        float minimum = float.PositiveInfinity;
        for (int i = 0; i <= 8; i++)
        {
            Vector3 axisPoint = transform.position + Vector3.up *
                Mathf.Lerp(0.30f, 1.55f, i / 8f);
            Vector3 closest = doorCollider.ClosestPoint(axisPoint);
            minimum = Mathf.Min(
                minimum, Vector3.Distance(axisPoint, closest) - 0.23f);
        }
        return float.IsPositiveInfinity(minimum) ? -1f : minimum;
    }

    IEnumerator DoLaying()
    {
        Transform spot = ConsumeOverride();
        if (spot == null) { Warn("layingSpot"); yield break; }
        SetActivity("Walking");
        yield return StartCoroutine(NavWalkTo(spot.position, true));
        yield return StartCoroutine(SmoothRotateTo(spot.forward));
        TeleportToSeat(spot);
        SetActivity("Laying");
        PlayAnim(STATE_LAYING);
        yield return new WaitForSeconds(activityHoldDuration);
        yield return StartCoroutine(DoStandUp());
        if (!skipReturnToStanding && standingSpot != null)
            yield return StartCoroutine(NavWalkTo(standingSpot.position, false));
        SetActivity("Standing");
        PlayAnim(STATE_STANDING);
    }

    IEnumerator DoWatching()
    {
        Transform spot = ConsumeOverride();
        if (spot == null) { Warn("watchingSpot"); yield break; }
        SetActivity("Walking");
        yield return StartCoroutine(NavWalkTo(spot.position, true));
        yield return StartCoroutine(SmoothRotateTo(spot.forward));
        TeleportToSeat(spot);
        SetActivity("Watching");
        PlayAnim(STATE_WATCHING);
        SetTVActive(true);
        StartCoroutine(PostDeviceState("tv", "on"));
        yield return new WaitForSeconds(activityHoldDuration);
        SetTVActive(false);
        StartCoroutine(PostDeviceState("tv", "off"));
        yield return StartCoroutine(DoStandUp());
        if (!skipReturnToStanding && standingSpot != null)
            yield return StartCoroutine(NavWalkTo(standingSpot.position, false));
        SetActivity("Standing");
        PlayAnim(STATE_STANDING);
    }

    IEnumerator DoReading()
    {
        if (readingPickupSpot != null)
        {
            SetActivity("Walking");
            yield return StartCoroutine(NavWalkTo(readingPickupSpot.position, false));
            yield return new WaitForSeconds(0.3f);
            PreActivateHeldObject("Reading");
            yield return new WaitForSeconds(0.5f);
        }
        Transform spot = ConsumeOverride();
        if (spot != null)
        {
            yield return StartCoroutine(NavWalkTo(spot.position, true));
            yield return StartCoroutine(SmoothRotateTo(spot.forward));
            TeleportToSeat(spot);
        }
        SetActivity("Reading");
        PlayAnim(STATE_READING);
        yield return new WaitForSeconds(activityHoldDuration);
        if (readingPutdownSpot != null)
        {
            yield return StartCoroutine(DoStandUp());
            SetActivity("Walking");
            yield return StartCoroutine(NavWalkTo(readingPutdownSpot.position, false));
            yield return new WaitForSeconds(0.3f);
            yield return ClearHeldObject();
            yield return new WaitForSeconds(0.5f);
        }
        if (!skipReturnToStanding && standingSpot != null)
            yield return StartCoroutine(NavWalkTo(standingSpot.position, false));
        SetActivity("Standing");
        PlayAnim(STATE_STANDING);
    }

    IEnumerator DoCleaning()
    {
        if (cleaningPickupSpot != null)
        {
            SetActivity("Walking");
            yield return StartCoroutine(NavWalkTo(cleaningPickupSpot.position, false));
            yield return new WaitForSeconds(0.3f);
            PreActivateHeldObject("Cleaning");
            yield return new WaitForSeconds(0.5f);
        }
        Transform spot = ConsumeOverride();
        if (spot != null)
        {
            yield return StartCoroutine(NavWalkTo(spot.position, false));
            yield return StartCoroutine(SmoothRotateTo(spot.forward));
        }
        SetActivity("Cleaning");
        PlayAnim(STATE_CLEANING);
        yield return new WaitForSeconds(cleanDuration);
        if (cleaningPutdownSpot != null)
        {
            SetActivity("Walking");
            yield return StartCoroutine(NavWalkTo(cleaningPutdownSpot.position, false));
            yield return new WaitForSeconds(0.3f);
            yield return ClearHeldObject();
            yield return new WaitForSeconds(0.5f);
        }
        if (!skipReturnToStanding && standingSpot != null)
            yield return StartCoroutine(NavWalkTo(standingSpot.position, false));
        SetActivity("Standing");
        PlayAnim(STATE_STANDING);
    }

    IEnumerator DoPhoneUse()
    {
        if (phonePickupSpot != null)
        {
            SetActivity("Walking");
            yield return StartCoroutine(NavWalkTo(phonePickupSpot.position, false));
            yield return new WaitForSeconds(0.3f);
            PreActivateHeldObject("UsingPhone");
            yield return new WaitForSeconds(0.5f);
        }
        Transform spot = ConsumeOverride();
        if (spot != null)
        {
            yield return StartCoroutine(NavWalkTo(spot.position, false));
            yield return StartCoroutine(SmoothRotateTo(spot.forward));
        }
        SetActivity("UsingPhone");
        PlayAnim(STATE_USING_PHONE);
        yield return new WaitForSeconds(activityHoldDuration);
        if (phonePutdownSpot != null)
        {
            SetActivity("Walking");
            yield return StartCoroutine(NavWalkTo(phonePutdownSpot.position, false));
            yield return new WaitForSeconds(0.3f);
            yield return ClearHeldObject();
            yield return new WaitForSeconds(0.5f);
        }
        if (!skipReturnToStanding && standingSpot != null)
            yield return StartCoroutine(NavWalkTo(standingSpot.position, false));
        SetActivity("Standing");
        PlayAnim(STATE_STANDING);
    }

    IEnumerator DoTyping()
    {
        Transform spot = ConsumeOverride();
        if (spot == null) { Warn("typingSpot"); yield break; }
        SetActivity("Walking");
        yield return StartCoroutine(NavWalkTo(spot.position, true));
        yield return StartCoroutine(SmoothRotateTo(spot.forward));
        TeleportToSeat(spot);
        SetActivity("Typing");
        PlayAnim(STATE_TYPING);
        yield return new WaitForSeconds(activityHoldDuration);
        yield return StartCoroutine(DoStandUp());
        if (!skipReturnToStanding && standingSpot != null)
            yield return StartCoroutine(NavWalkTo(standingSpot.position, false));
        SetActivity("Standing");
        PlayAnim(STATE_STANDING);
    }

    IEnumerator DoPickUp()
    {
        SetActivity("PickingUp");
        PlayAnim(STATE_PICKING_UP);
        yield return new WaitForSeconds(0.8f);
        SetActivity("Standing");
        PlayAnim(STATE_STANDING);
    }

    IEnumerator DoPutDown()
    {
        SetActivity("PuttingDown");
        PlayAnim(STATE_PUTTING_DOWN);
        yield return new WaitForSeconds(0.8f);
        SetActivity("Standing");
        PlayAnim(STATE_STANDING);
    }

    IEnumerator DoReturnToStanding()
    {
        if (isSitting)
        {
            isSitting          = false;
            PlayAnim(STATE_STANDING);
            Vector3 p          = transform.position;
            p.y                = 0f;
            transform.position = p;
            agent.Warp(transform.position);
            yield return null;
        }
        SetTVActive(false);
        StartCoroutine(PostDeviceState("tv", "off"));
        if (standingSpot != null)
        {
            SetActivity("Walking");
            yield return StartCoroutine(NavWalkTo(standingSpot.position, false));
        }
        SetActivity("Standing");
        PlayAnim(STATE_STANDING);
        yield return ClearHeldObject();
    }

    IEnumerator NavWalkTo(
        Vector3 spotPos, bool useSeatTarget, float sampleRadiusOverride = -1f)
    {
        string savedActivity = lastAssignedActivity;
        lastAssignedActivity = "";
        agent.Warp(transform.position);

        float radius = useSeatTarget
            ? NAV_SAMPLE_RADIUS
            : (sampleRadiusOverride > 0f ? sampleRadiusOverride : 1.5f);
        NavMeshHit nmHit;
        if (!NavMesh.SamplePosition(spotPos, out nmHit, radius, NavMesh.AllAreas))
        {
            Debug.LogWarning($"[{userID}] No NavMesh within {radius}m of {spotPos}.");
            PlayAnim(STATE_STANDING);
            lastAssignedActivity = savedActivity;
            yield break;
        }

        Vector3 walkTarget = new Vector3(nmHit.position.x, 0f, nmHit.position.z);
        NavMeshPath path   = new NavMeshPath();
        if (!agent.CalculatePath(walkTarget, path) ||
            path.status == NavMeshPathStatus.PathInvalid)
        {
            Debug.LogWarning($"[{userID}] Path invalid to {walkTarget}.");
            PlayAnim(STATE_STANDING);
            lastAssignedActivity = savedActivity;
            yield break;
        }

        PlayAnim(STATE_WALK);
        _shadowTimer = 0f;

        Vector3[] corners = path.corners;
        for (int ci = 0; ci < corners.Length; ci++)
        {
            Vector3 corner = new Vector3(corners[ci].x, 0f, corners[ci].z);
            bool    isLast = ci == corners.Length - 1;
            float   stop   = isLast ? ARRIVAL_THRESHOLD : 0.08f;

            while (true)
            {
                Vector3 cur  = new Vector3(transform.position.x, 0f, transform.position.z);
                float   dist = Vector3.Distance(cur, corner);
                if (dist <= stop) break;

                Vector3 dir    = (corner - cur).normalized;
                Vector3 side   = Vector3.Cross(dir, Vector3.up);
                float   jitter = UnityEngine.Random.Range(-JITTER_RADIUS, JITTER_RADIUS);
                transform.position = Vector3.MoveTowards(
                    cur,
                    corner + side * jitter * Mathf.Min(dist, 0.5f),
                    WALK_SPEED * Time.deltaTime);
                transform.rotation = Quaternion.Slerp(
                    transform.rotation,
                    Quaternion.LookRotation(dir),
                    Time.deltaTime * ROTATION_SPEED);

                _shadowTimer += Time.deltaTime;
                if (_shadowTimer >= SHADOW_INTERVAL)
                {
                    _shadowTimer = 0f;
                    StartCoroutine(PostShadowPoint());
                }
                yield return null;
            }
        }

        transform.position   = new Vector3(walkTarget.x, 0f, walkTarget.z);
        PlayAnim(STATE_STANDING);
        lastAssignedActivity = savedActivity;
    }

    IEnumerator SmoothRotateTo(Vector3 fwd)
    {
        fwd.y = 0f;
        if (fwd.sqrMagnitude < 0.001f) yield break;
        Quaternion tgt = Quaternion.LookRotation(fwd.normalized);
        while (Quaternion.Angle(transform.rotation, tgt) > 0.5f)
        {
            transform.rotation = Quaternion.Slerp(
                transform.rotation, tgt, Time.deltaTime * ROTATION_SPEED);
            yield return null;
        }
        transform.rotation = tgt;
    }

    public void PreActivateHeldObject(string activityName)
    {
        if (_allItems == null) return;
        foreach (var bi in _allItems)
        {
            if (bi == null) continue;
            if (!string.Equals(bi.activity, activityName,
                StringComparison.OrdinalIgnoreCase)) continue;
            if (bi.item == null)
            {
                Debug.LogError($"[ERROR] bi.item is NULL for {activityName}");
                return;
            }
            if (bi.item              != null) bi.item.SetActive(true);
            if (bi.item2             != null) bi.item2.SetActive(true);
            if (bi.sceneCounterpart  != null) bi.sceneCounterpart.SetActive(false);
            if (bi.sceneCounterpart2 != null) bi.sceneCounterpart2.SetActive(false);
            StartCoroutine(PostPickupEvent(bi.item.name));
            if (_dsm != null) _dsm.ForceObjectSync();
            return;
        }
    }

    public IEnumerator ClearHeldObject() => PostPutdownEvent();

    string _pendingObjectEventKind = "";
    string _pendingObjectEventName = "";
    string _lastRecordedHeldObjectName = "";

    public string PendingObjectEventKind => _pendingObjectEventKind;
    public string PendingObjectEventName => _pendingObjectEventName;

    public void ConsumePendingObjectEvent()
    {
        _pendingObjectEventKind = "";
        _pendingObjectEventName = "";
    }

    public IEnumerator RecordHeldObjectPickup(string objectName) =>
        PostPickupEvent(objectName);

    public IEnumerator RecordHeldObjectPutdown(string objectName = "") =>
        PostPutdownEvent("", false, objectName);

    IEnumerator PostPickupEvent(
        string objectName, string objectId = "", string eventInteractionId = "")
    {
        if (pickupMissRate > 0f && UnityEngine.Random.value < pickupMissRate)
        {
            Debug.Log($"[PickupEvent] MISS ({pickupMissRate:P0}): {objectName}");
            yield break;
        }
        _pendingObjectEventKind = "pickup";
        _pendingObjectEventName = objectName ?? "";
        _lastRecordedHeldObjectName = objectName ?? "";
        string json = $"{{\"user_id\":\"{JsonUtil.Esc(userID)}\","
                    + $"\"object\":\"{JsonUtil.Esc(objectName)}\","
                    + $"\"object_id\":\"{JsonUtil.Esc(objectId)}\","
                    + $"\"interaction_id\":\"{JsonUtil.Esc(eventInteractionId)}\","
                    + $"\"pickup_time\":\"{DateTime.UtcNow:yyyy-MM-ddTHH:mm:ss.fff}\"}}";
        using var req = new UnityWebRequest($"{backendUrl}/object_event", "POST");
        req.uploadHandler   = new UploadHandlerRaw(System.Text.Encoding.UTF8.GetBytes(json));
        req.downloadHandler = new DownloadHandlerBuffer();
        req.SetRequestHeader("Content-Type", "application/json");
        req.timeout = 2;
        yield return req.SendWebRequest();
    }

    IEnumerator PostPutdownEvent(
        string objectId = "", bool updateVisuals = true, string objectName = "")
    {
        if (updateVisuals && _allItems != null)
        {
            foreach (var bi in _allItems)
            {
                if (bi == null) continue;
                if (bi.item              != null) bi.item.SetActive(false);
                if (bi.item2             != null) bi.item2.SetActive(false);
                if (bi.sceneCounterpart  != null) bi.sceneCounterpart.SetActive(true);
                if (bi.sceneCounterpart2 != null) bi.sceneCounterpart2.SetActive(true);
            }
        }
        if (putdownMissRate > 0f && UnityEngine.Random.value < putdownMissRate)
        {
            Debug.Log($"[PutdownEvent] MISS ({putdownMissRate:P0})");
            if (_dsm != null) _dsm.ForceObjectSync();
            yield break;
        }
        string resolvedObjectName = !string.IsNullOrEmpty(objectName)
            ? objectName : _lastRecordedHeldObjectName;
        _pendingObjectEventKind = "putdown";
        _pendingObjectEventName = resolvedObjectName ?? "";
        if (string.Equals(
            _lastRecordedHeldObjectName, resolvedObjectName,
            StringComparison.OrdinalIgnoreCase))
            _lastRecordedHeldObjectName = "";
        string json = $"{{\"user_id\":\"{JsonUtil.Esc(userID)}\","
                    + $"\"object_id\":\"{JsonUtil.Esc(objectId)}\","
                    + $"\"putdown_time\":\"{DateTime.UtcNow:yyyy-MM-ddTHH:mm:ss.fff}\"}}";
        using var req = new UnityWebRequest($"{backendUrl}/object_event", "POST");
        req.uploadHandler   = new UploadHandlerRaw(System.Text.Encoding.UTF8.GetBytes(json));
        req.downloadHandler = new DownloadHandlerBuffer();
        req.SetRequestHeader("Content-Type", "application/json");
        req.timeout = 2;
        yield return req.SendWebRequest();
        if (_dsm != null) _dsm.ForceObjectSync();
    }

    IEnumerator PostHandoverTransferEvent(HandoverObjectState state, UserEntity receiver)
    {
        state.transferSucceeded = false;
        float handsDistance = receiver != null
            ? Vector3.Distance(GetHandoverHandPosition(), receiver.GetHandoverHandPosition())
            : -1f;
        string json = "{"
            + $"\"interaction_id\":\"{JsonUtil.Esc(interactionId)}\","
            + $"\"object_id\":\"{JsonUtil.Esc(state.objectId)}\","
            + $"\"object\":\"{JsonUtil.Esc(state.objectName)}\","
            + $"\"owner_before\":\"{JsonUtil.Esc(state.ownerBefore)}\","
            + $"\"owner_after\":\"{JsonUtil.Esc(state.ownerAfter)}\","
            + $"\"quality_passed\":{handoverQualityPassed.ToString().ToLowerInvariant()},"
            + $"\"hands_distance\":{handsDistance.ToString("F4", JsonUtil.Inv)},"
            + $"\"object_supported\":{handoverObjectSupported.ToString().ToLowerInvariant()},"
            + $"\"obstruction_free\":{handoverObstructionFree.ToString().ToLowerInvariant()},"
            + $"\"arm_reach_valid\":{handoverArmReachValid.ToString().ToLowerInvariant()},"
            + $"\"quality_reason\":\"{JsonUtil.Esc(handoverQualityReason)}\","
            + $"\"transfer_time\":\"{DateTime.UtcNow:yyyy-MM-ddTHH:mm:ss.fff}\""
            + "}";
        using var req = new UnityWebRequest($"{backendUrl}/handover_event", "POST");
        req.uploadHandler   = new UploadHandlerRaw(System.Text.Encoding.UTF8.GetBytes(json));
        req.downloadHandler = new DownloadHandlerBuffer();
        req.SetRequestHeader("Content-Type", "application/json");
        req.timeout = 5;
        yield return req.SendWebRequest();
        state.transferSucceeded = req.result == UnityWebRequest.Result.Success;
        if (!state.transferSucceeded)
            Debug.LogWarning($"[Handover] backend verification failed: {req.error}");
    }

    IEnumerator PostDeviceState(string label, string state)
    {
        string json = "{"
            + $"\"label\":\"{JsonUtil.Esc(label)}\","
            + $"\"state\":\"{JsonUtil.Esc(state)}\","
            + $"\"timestamp\":\"{DateTime.UtcNow:yyyy-MM-ddTHH:mm:ss.fff}\","
            + "\"source\":\"unity\""
            + "}";
        using var req = new UnityWebRequest($"{backendUrl}/set_device_state", "POST");
        req.uploadHandler   = new UploadHandlerRaw(System.Text.Encoding.UTF8.GetBytes(json));
        req.downloadHandler = new DownloadHandlerBuffer();
        req.SetRequestHeader("Content-Type", "application/json");
        req.timeout = 2;
        yield return req.SendWebRequest();
    }

    IEnumerator PostShadowPoint()
    {
        string intent  = !string.IsNullOrEmpty(lastAssignedActivity)
            ? lastAssignedActivity : "Walking";
        string hourStr = currentVirtualHour >= 0f
            ? currentVirtualHour.ToString("F1", JsonUtil.Inv)
            : ((float)DateTime.Now.Hour).ToString("F1", JsonUtil.Inv);
        Vector3 fwd = transform.forward;
        string json = "{"
            + $"\"userID\":\"{JsonUtil.Esc(userID)}\","
            + $"\"x\":{transform.position.x.ToString("F3", JsonUtil.Inv)},"
            + $"\"z\":{transform.position.z.ToString("F3", JsonUtil.Inv)},"
            + $"\"forward_x\":{fwd.x.ToString("F3", JsonUtil.Inv)},"
            + $"\"forward_z\":{fwd.z.ToString("F3", JsonUtil.Inv)},"
            + "\"room_name\":\"\","
            + $"\"intent_action\":\"{JsonUtil.Esc(intent)}\","
            + $"\"virtual_hour\":{hourStr},"
            + $"\"timestamp\":\"{DateTime.UtcNow:yyyy-MM-ddTHH:mm:ss.fff}\""
            + "}";
        using var req = new UnityWebRequest($"{backendUrl}/track_position", "POST");
        req.uploadHandler   = new UploadHandlerRaw(System.Text.Encoding.UTF8.GetBytes(json));
        req.downloadHandler = new DownloadHandlerBuffer();
        req.SetRequestHeader("Content-Type", "application/json");
        req.timeout = 2;
        yield return req.SendWebRequest();
    }

    void TeleportToSeat(Transform spot)
    {
        transform.position = spot.position;
        transform.rotation = spot.rotation;
        isSitting          = true;
        StartCoroutine(PostShadowPoint());
    }

    void SetTVActive(bool isOn)
    {
        foreach (var obj in tvScreenObjects)
            if (obj != null) obj.SetActive(isOn);
    }

    public void SetTVVisualState(bool isOn)
    {
        SetTVActive(isOn);
        StartCoroutine(PostDeviceState("tv", isOn ? "on" : "off"));
    }

    void SetActivity(string a)
    {
        currentActivity = a;
        if (_allItems == null) return;

        bool isTransition = a == "Walking"   || a == "StandUp"    ||
                            a == "PickingUp" || a == "PuttingDown";
        if (isTransition) return;

        if (_skeletonHelper != null)
            _skeletonHelper.OnActivityChanged(a);

        // Interaction choreography transfers the already-active drink object
        // explicitly; do not let the ordinary per-action item toggling hide it.
        if (a == "GivingObject" || a == "ReceivingObject")
            return;

        // Multi-step routines (for example carrying a meal from the kitchen to
        // the table) retain their prop while the activity label changes.
        if (_preserveHeldItems)
            return;

        bool stateChanged = false;
        foreach (var bi in _allItems)
        {
            if (bi == null) continue;
            bool active = string.Equals(bi.activity, a, StringComparison.OrdinalIgnoreCase);
            if (bi.item != null && bi.item.activeSelf != active)
            { bi.item.SetActive(active); stateChanged = true; }
            if (bi.item2 != null && bi.item2.activeSelf != active)
            { bi.item2.SetActive(active); stateChanged = true; }
            if (bi.sceneCounterpart != null && bi.sceneCounterpart.activeSelf == active)
            { bi.sceneCounterpart.SetActive(!active); stateChanged = true; }
            if (bi.sceneCounterpart2 != null && bi.sceneCounterpart2.activeSelf == active)
            { bi.sceneCounterpart2.SetActive(!active); stateChanged = true; }
        }
        if (stateChanged && _dsm != null)
            _dsm.ForceObjectSync();
    }

    void PlayAnim(string s)
    {
        int hash = Animator.StringToHash(s);
        if (anim.HasState(0, hash))
            anim.Play(hash, 0, 0f);
        else
            Debug.LogWarning($"[{userID}] Animator state '{s}' NOT FOUND");
    }

    void Warn(string s) => Debug.LogWarning($"[{userID}] {s} not set");

    void OnDrawGizmos()
    {
        if (standingSpot != null)
        {
            Gizmos.color = Color.white;
            Gizmos.DrawWireSphere(standingSpot.position, 0.15f);
        }
        DrawSpot(cleaningPickupSpot,  Color.cyan,    "CleanPickup");
        DrawSpot(cleaningPutdownSpot, Color.magenta, "CleanPutdown");
        DrawSpot(cookingPickupSpot,   Color.cyan,    "CookPickup");
        DrawSpot(cookingPutdownSpot,  Color.magenta, "CookPutdown");
        DrawSpot(eatingPickupSpot,    Color.cyan,    "EatPickup");
        DrawSpot(eatingPutdownSpot,   Color.magenta, "EatPutdown");
        DrawSpot(drinkingPickupSpot,  Color.cyan,    "DrinkPickup");
        DrawSpot(drinkingPutdownSpot, Color.magenta, "DrinkPutdown");
        DrawSpot(readingPickupSpot,   Color.cyan,    "ReadPickup");
        DrawSpot(readingPutdownSpot,  Color.magenta, "ReadPutdown");
        DrawSpot(phonePickupSpot,     Color.cyan,    "PhonePickup");
        DrawSpot(phonePutdownSpot,    Color.magenta, "PhonePutdown");
    }

    void DrawSpot(Transform spot, Color c, string label)
    {
        if (spot == null) return;
        Gizmos.color = c;
        Gizmos.DrawWireSphere(spot.position, 0.2f);
        Gizmos.DrawRay(spot.position, spot.forward * 0.8f);
#if UNITY_EDITOR
        UnityEditor.Handles.Label(spot.position + Vector3.up * 0.35f, label);
#endif
    }
}
