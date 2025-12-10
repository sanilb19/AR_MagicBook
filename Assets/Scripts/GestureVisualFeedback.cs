using UnityEngine;
using UnityEngine.UI;

public class GestureVisualFeedback : MonoBehaviour
{
    [Header("Progress Indicator")]
    [Tooltip("Show progress ring when palm is held up")]
    public bool showProgressRing = true;

    [Tooltip("Color when detecting gesture")]
    public Color detectingColor = new Color(0.3f, 1f, 0.5f, 0.8f);

    [Tooltip("Color when gesture complete")]
    public Color completeColor = new Color(1f, 1f, 1f, 1f);

    [Header("Hand Glow Settings")]
    public HandGlowController handGlowController;

    private SimpleHandGestureController gestureController;
    private bool wasDetecting = false;

    private void Start()
    {
        gestureController = SimpleHandGestureController.Instance;

        if (handGlowController == null)
        {
            handGlowController = FindObjectOfType<HandGlowController>();
        }

        if (gestureController != null)
        {
            gestureController.OnGestureDetected.AddListener(OnGestureComplete);
        }
    }

    private void Update()
    {
        if (gestureController == null || handGlowController == null) return;

        float leftProgress = gestureController.GetGestureProgress(true);
        float rightProgress = gestureController.GetGestureProgress(false);
        float maxProgress = Mathf.Max(leftProgress, rightProgress);

        bool isDetecting = maxProgress > 0f;

        if (isDetecting)
        {
            Color glowColor = Color.Lerp(handGlowController.glowColor, detectingColor, maxProgress);
            handGlowController.SetGlowColor(glowColor);

            float size = Mathf.Lerp(0.1f, 0.15f, maxProgress);
            handGlowController.SetGlowSize(size);

            if (!wasDetecting)
            {
                Debug.Log("[GestureVisualFeedback] Gesture detection started");
            }
        }
        else if (wasDetecting)
        {
            handGlowController.SetGlowColor(handGlowController.glowColor);
            handGlowController.SetGlowSize(0.1f);
            Debug.Log("[GestureVisualFeedback] Gesture detection ended");
        }

        wasDetecting = isDetecting;
    }

    private void OnGestureComplete()
    {
        if (handGlowController != null)
        {
            StartCoroutine(FlashComplete());
        }
    }

    private System.Collections.IEnumerator FlashComplete()
    {
        Color originalColor = handGlowController.glowColor;
        
        handGlowController.SetGlowColor(completeColor);
        handGlowController.SetGlowSize(0.2f);

        yield return new WaitForSeconds(0.2f);

        handGlowController.SetGlowColor(originalColor);
        handGlowController.SetGlowSize(0.1f);
    }

    private void OnDestroy()
    {
        if (gestureController != null)
        {
            gestureController.OnGestureDetected.RemoveListener(OnGestureComplete);
        }
    }
}
