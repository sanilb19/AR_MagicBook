using UnityEngine;
using UnityEngine.Events;

public class SimpleHandGestureController : MonoBehaviour
{
    public static SimpleHandGestureController Instance { get; private set; }

    [Header("Gesture Settings")]
    [Tooltip("Simplest gesture: Palm visible and facing camera")]
    public GestureType gestureType = GestureType.PalmUp;

    [Tooltip("Duration to hold palm up before triggering (seconds)")]
    public float palmHoldDuration = 0.5f;

    [Tooltip("Which hand to track")]
    public HandSelection handSelection = HandSelection.Both;

    [Header("Events")]
    public UnityEvent OnGestureDetected;

    [Header("Debug")]
    public bool showDebugLogs = false;

    public enum GestureType
    {
        PalmUp,
        PalmToCamera,
        ThumbsUp
    }

    public enum HandSelection
    {
        Left,
        Right,
        Both
    }

    private float leftPalmTimer = 0f;
    private float rightPalmTimer = 0f;
    private bool leftGestureTriggered = false;
    private bool rightGestureTriggered = false;

    private OVRHand leftHand;
    private OVRHand rightHand;
    private OVRSkeleton leftSkeleton;
    private OVRSkeleton rightSkeleton;

    private bool handTrackingAvailable = false;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
    }

    private void Start()
    {
        InitializeHandTracking();
    }

    private void InitializeHandTracking()
    {
        OVRHand[] hands = FindObjectsOfType<OVRHand>();
        OVRSkeleton[] skeletons = FindObjectsOfType<OVRSkeleton>();

        foreach (OVRHand hand in hands)
        {
            string handName = hand.gameObject.name.ToLower();
            if (handName.Contains("left"))
            {
                leftHand = hand;
            }
            else if (handName.Contains("right"))
            {
                rightHand = hand;
            }
        }

        foreach (OVRSkeleton skeleton in skeletons)
        {
            string skelName = skeleton.gameObject.name.ToLower();
            if (skelName.Contains("left"))
            {
                leftSkeleton = skeleton;
            }
            else if (skelName.Contains("right"))
            {
                rightSkeleton = skeleton;
            }
        }

        if (leftHand != null || rightHand != null)
        {
            handTrackingAvailable = true;
            if (showDebugLogs) Debug.Log("[SimpleHandGesture] Hand tracking initialized!");
        }
        else
        {
            Debug.LogWarning("[SimpleHandGesture] No OVRHand found! Add OVR Camera Rig.");
        }
    }

    private void Update()
    {
        if (!handTrackingAvailable)
        {
            CheckKeyboardFallback();
            return;
        }

        CheckHandGestures();
    }

    private void CheckHandGestures()
    {
        if (handSelection == HandSelection.Left || handSelection == HandSelection.Both)
        {
            CheckHand(leftHand, leftSkeleton, ref leftPalmTimer, ref leftGestureTriggered, "Left");
        }

        if (handSelection == HandSelection.Right || handSelection == HandSelection.Both)
        {
            CheckHand(rightHand, rightSkeleton, ref rightPalmTimer, ref rightGestureTriggered, "Right");
        }
    }

    private void CheckHand(OVRHand hand, OVRSkeleton skeleton, ref float timer, ref bool triggered, string handName)
    {
        if (hand == null || !hand.IsTracked)
        {
            timer = 0f;
            triggered = false;
            return;
        }

        bool gestureActive = false;

        switch (gestureType)
        {
            case GestureType.PalmUp:
                gestureActive = IsPalmUp(hand, skeleton);
                break;
            case GestureType.PalmToCamera:
                gestureActive = IsPalmToCamera(hand, skeleton);
                break;
            case GestureType.ThumbsUp:
                gestureActive = IsThumbsUp(hand);
                break;
        }

        if (gestureActive)
        {
            timer += Time.deltaTime;

            if (timer >= palmHoldDuration && !triggered)
            {
                triggered = true;
                if (showDebugLogs) Debug.Log($"[SimpleHandGesture] {handName} hand gesture detected!");
                OnGestureDetected?.Invoke();
            }
        }
        else
        {
            timer = 0f;
            triggered = false;
        }
    }

    private bool IsPalmUp(OVRHand hand, OVRSkeleton skeleton)
    {
        if (skeleton == null || hand == null) return false;

        Transform palmTransform = GetPalmTransform(skeleton);
        if (palmTransform == null) return false;

        Vector3 palmNormal = palmTransform.up;
        float upDot = Vector3.Dot(palmNormal, Vector3.up);

        bool handOpen = hand.GetFingerPinchStrength(OVRHand.HandFinger.Index) < 0.3f;

        return upDot > 0.7f && handOpen;
    }

    private bool IsPalmToCamera(OVRHand hand, OVRSkeleton skeleton)
    {
        if (skeleton == null || hand == null) return false;

        Transform palmTransform = GetPalmTransform(skeleton);
        if (palmTransform == null) return false;

        Camera mainCamera = Camera.main;
        if (mainCamera == null) return false;

        Vector3 palmToCam = (mainCamera.transform.position - palmTransform.position).normalized;
        Vector3 palmNormal = palmTransform.up;

        float camDot = Vector3.Dot(palmNormal, palmToCam);

        bool handOpen = hand.GetFingerPinchStrength(OVRHand.HandFinger.Index) < 0.3f;

        return camDot > 0.7f && handOpen;
    }

    private bool IsThumbsUp(OVRHand hand)
    {
        if (hand == null) return false;

        bool thumbExtended = hand.GetFingerIsPinching(OVRHand.HandFinger.Thumb) == false;
        bool indexCurled = hand.GetFingerPinchStrength(OVRHand.HandFinger.Index) > 0.5f;
        bool middleCurled = hand.GetFingerPinchStrength(OVRHand.HandFinger.Middle) > 0.5f;

        return thumbExtended && indexCurled && middleCurled;
    }

    private Transform GetPalmTransform(OVRSkeleton skeleton)
    {
        if (skeleton == null || skeleton.Bones == null) return null;

        foreach (var bone in skeleton.Bones)
        {
            if (bone.Id == OVRSkeleton.BoneId.Hand_WristRoot)
            {
                return bone.Transform;
            }
        }

        return null;
    }

    private void CheckKeyboardFallback()
    {
        if (Input.GetKeyDown(KeyCode.H) || Input.GetKeyDown(KeyCode.Space))
        {
            if (showDebugLogs) Debug.Log("[SimpleHandGesture] Keyboard gesture (fallback)");
            OnGestureDetected?.Invoke();
        }
    }

    public float GetGestureProgress(bool leftHand = true)
    {
        if (leftHand)
        {
            return Mathf.Clamp01(leftPalmTimer / palmHoldDuration);
        }
        else
        {
            return Mathf.Clamp01(rightPalmTimer / palmHoldDuration);
        }
    }
}
