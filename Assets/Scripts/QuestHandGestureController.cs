using UnityEngine;
using UnityEngine.Events;

public class QuestHandGestureController : MonoBehaviour
{
    public static QuestHandGestureController Instance { get; private set; }

    [Header("Hand Tracking Settings")]
    [Tooltip("Distance threshold for pinch detection (meters)")]
    public float pinchThreshold = 0.03f;

    [Tooltip("Which hand to track (Left, Right, or Both)")]
    public HandSelection handSelection = HandSelection.Both;

    [Header("Events")]
    public UnityEvent OnPinchDetected;
    public UnityEvent OnPinchReleased;
    public UnityEvent OnHandLost;

    [Header("Debug")]
    public bool showDebugLogs = false;

    private bool wasLeftPinching = false;
    private bool wasRightPinching = false;
    private bool handTrackingAvailable = false;

#if OCULUS_SDK
    private OVRHand leftHand;
    private OVRHand rightHand;
#endif

    public enum HandSelection
    {
        Left,
        Right,
        Both
    }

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
#if OCULUS_SDK
        OVRHand[] hands = FindObjectsOfType<OVRHand>();
        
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

        if (leftHand != null || rightHand != null)
        {
            handTrackingAvailable = true;
            if (showDebugLogs) Debug.Log("[QuestHands] Hand tracking initialized successfully!");
        }
        else
        {
            Debug.LogWarning("[QuestHands] No OVRHand components found! Add OVR Camera Rig to scene.");
        }
#else
        Debug.LogWarning("[QuestHands] Oculus SDK not detected. Install Meta XR All-in-One SDK!");
        handTrackingAvailable = false;
#endif
    }

    private void Update()
    {
        if (!handTrackingAvailable)
        {
            CheckKeyboardFallback();
            return;
        }

#if OCULUS_SDK
        bool isLeftPinching = false;
        bool isRightPinching = false;

        if (handSelection == HandSelection.Left || handSelection == HandSelection.Both)
        {
            isLeftPinching = CheckHandPinch(leftHand);
        }

        if (handSelection == HandSelection.Right || handSelection == HandSelection.Both)
        {
            isRightPinching = CheckHandPinch(rightHand);
        }

        bool isPinching = isLeftPinching || isRightPinching;
        bool wasPinching = wasLeftPinching || wasRightPinching;

        if (isPinching && !wasPinching)
        {
            if (showDebugLogs) Debug.Log("[QuestHands] Pinch detected!");
            OnPinchDetected?.Invoke();
        }
        else if (!isPinching && wasPinching)
        {
            if (showDebugLogs) Debug.Log("[QuestHands] Pinch released!");
            OnPinchReleased?.Invoke();
        }

        wasLeftPinching = isLeftPinching;
        wasRightPinching = isRightPinching;
#endif
    }

#if OCULUS_SDK
    private bool CheckHandPinch(OVRHand hand)
    {
        if (hand == null || !hand.IsTracked)
        {
            return false;
        }

        float pinchStrength = hand.GetFingerPinchStrength(OVRHand.HandFinger.Index);
        
        return pinchStrength > 0.7f;
    }
#endif

    private void CheckKeyboardFallback()
    {
        if (Input.GetKeyDown(KeyCode.P) || Input.GetKeyDown(KeyCode.Space))
        {
            if (showDebugLogs) Debug.Log("[QuestHands] Keyboard pinch detected (fallback)");
            OnPinchDetected?.Invoke();
        }
    }

    public bool IsPinching()
    {
#if OCULUS_SDK
        if (!handTrackingAvailable) return false;

        if (handSelection == HandSelection.Left || handSelection == HandSelection.Both)
        {
            if (CheckHandPinch(leftHand)) return true;
        }

        if (handSelection == HandSelection.Right || handSelection == HandSelection.Both)
        {
            if (CheckHandPinch(rightHand)) return true;
        }
#endif
        return false;
    }

    public bool IsHandTracked()
    {
#if OCULUS_SDK
        if (!handTrackingAvailable) return false;

        if (handSelection == HandSelection.Left || handSelection == HandSelection.Both)
        {
            if (leftHand != null && leftHand.IsTracked) return true;
        }

        if (handSelection == HandSelection.Right || handSelection == HandSelection.Both)
        {
            if (rightHand != null && rightHand.IsTracked) return true;
        }
#endif
        return false;
    }
}
