using UnityEngine;
using UnityEngine.XR;
using System.Collections.Generic;

public class HandGestureController : MonoBehaviour
{
    public static HandGestureController Instance { get; private set; }

    [Header("Gesture Settings")]
    public float pinchThreshold = 0.05f;
    public float palmUpThreshold = 0.7f;

    [Header("Events")]
    public UnityEngine.Events.UnityEvent OnPinchDetected;
    public UnityEngine.Events.UnityEvent OnPalmUpDetected;
    public UnityEngine.Events.UnityEvent OnHandLost;

    [Header("Debug")]
    public bool showDebugInfo = true;
    public bool handDetected = false;

    private InputDevice leftHandDevice;
    private InputDevice rightHandDevice;
    private bool leftPinchActive = false;
    private bool rightPinchActive = false;
    private float lastPinchTime = 0f;
    private float pinchCooldown = 0.5f;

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
        List<InputDevice> devices = new List<InputDevice>();
        InputDevices.GetDevicesWithCharacteristics(InputDeviceCharacteristics.HandTracking | InputDeviceCharacteristics.Left, devices);
        if (devices.Count > 0)
        {
            leftHandDevice = devices[0];
            Debug.Log("[HandGesture] Left hand device found");
        }

        devices.Clear();
        InputDevices.GetDevicesWithCharacteristics(InputDeviceCharacteristics.HandTracking | InputDeviceCharacteristics.Right, devices);
        if (devices.Count > 0)
        {
            rightHandDevice = devices[0];
            Debug.Log("[HandGesture] Right hand device found");
        }

        if (!leftHandDevice.isValid && !rightHandDevice.isValid)
        {
            Debug.LogWarning("[HandGesture] No hand tracking devices found. Hand gestures will not work.");
        }

        InputDevices.deviceConnected += OnDeviceConnected;
        InputDevices.deviceDisconnected += OnDeviceDisconnected;
    }

    private void OnDeviceConnected(InputDevice device)
    {
        if ((device.characteristics & InputDeviceCharacteristics.HandTracking) != 0)
        {
            if ((device.characteristics & InputDeviceCharacteristics.Left) != 0)
            {
                leftHandDevice = device;
                Debug.Log("[HandGesture] Left hand connected");
            }
            else if ((device.characteristics & InputDeviceCharacteristics.Right) != 0)
            {
                rightHandDevice = device;
                Debug.Log("[HandGesture] Right hand connected");
            }
        }
    }

    private void OnDeviceDisconnected(InputDevice device)
    {
        if (device == leftHandDevice)
        {
            leftHandDevice = default;
            Debug.Log("[HandGesture] Left hand disconnected");
        }
        else if (device == rightHandDevice)
        {
            rightHandDevice = default;
            Debug.Log("[HandGesture] Right hand disconnected");
        }

        if (!leftHandDevice.isValid && !rightHandDevice.isValid)
        {
            handDetected = false;
            OnHandLost?.Invoke();
        }
    }

    private void Update()
    {
        bool anyHandValid = false;

        if (leftHandDevice.isValid)
        {
            anyHandValid = true;
            CheckHandGestures(leftHandDevice, ref leftPinchActive);
        }

        if (rightHandDevice.isValid)
        {
            anyHandValid = true;
            CheckHandGestures(rightHandDevice, ref rightPinchActive);
        }

        if (anyHandValid && !handDetected)
        {
            handDetected = true;
            Debug.Log("[HandGesture] Hand tracking active");
        }
        else if (!anyHandValid && handDetected)
        {
            handDetected = false;
            OnHandLost?.Invoke();
        }
    }

    private void CheckHandGestures(InputDevice device, ref bool pinchActive)
    {
        if (device.TryGetFeatureValue(CommonUsages.handData, out Hand hand))
        {
            bool isPinching = DetectPinch(hand);

            if (isPinching && !pinchActive && Time.time - lastPinchTime > pinchCooldown)
            {
                pinchActive = true;
                lastPinchTime = Time.time;
                Debug.Log("[HandGesture] Pinch detected!");
                OnPinchDetected?.Invoke();
            }
            else if (!isPinching && pinchActive)
            {
                pinchActive = false;
            }

            if (DetectPalmUp(hand))
            {
                OnPalmUpDetected?.Invoke();
            }
        }
    }

    private bool DetectPinch(Hand hand)
    {
        List<Bone> thumbBones = new List<Bone>();
        List<Bone> indexBones = new List<Bone>();

        if (hand.TryGetFingerBones(HandFinger.Thumb, thumbBones) && thumbBones.Count > 0 &&
            hand.TryGetFingerBones(HandFinger.Index, indexBones) && indexBones.Count > 0)
        {
            Bone thumbTip = thumbBones[thumbBones.Count - 1];
            Bone indexTip = indexBones[indexBones.Count - 1];

            if (thumbTip.TryGetPosition(out Vector3 thumbPos) && indexTip.TryGetPosition(out Vector3 indexPos))
            {
                float distance = Vector3.Distance(thumbPos, indexPos);

                if (showDebugInfo)
                {
                    Debug.DrawLine(thumbPos, indexPos, Color.yellow);
                }

                return distance < pinchThreshold;
            }
        }

        return false;
    }

    private bool DetectPalmUp(Hand hand)
    {
        if (hand.TryGetRootBone(out Bone rootBone))
        {
            if (rootBone.TryGetRotation(out Quaternion rotation))
            {
                Vector3 palmNormal = rotation * Vector3.up;
                float dotProduct = Vector3.Dot(palmNormal, Vector3.up);

                return dotProduct > palmUpThreshold;
            }
        }

        return false;
    }

    private void OnDestroy()
    {
        InputDevices.deviceConnected -= OnDeviceConnected;
        InputDevices.deviceDisconnected -= OnDeviceDisconnected;
    }

    public bool IsPinching()
    {
        return leftPinchActive || rightPinchActive;
    }
}
