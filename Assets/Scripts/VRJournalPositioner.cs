using UnityEngine;

public class VRJournalPositioner : MonoBehaviour
{
    [Header("VR Positioning")]
    [Tooltip("Distance from camera when journal opens")]
    public float distanceFromCamera = 2f;

    [Tooltip("Height offset from camera")]
    public float heightOffset = -0.2f;

    [Tooltip("Should journal face the camera")]
    public bool faceCamera = true;

    [Tooltip("Smooth movement speed")]
    public float positionSmoothTime = 0.3f;

    [Header("References")]
    public Camera vrCamera;

    private RectTransform rectTransform;
    private Vector3 targetPosition;
    private Vector3 currentVelocity;
    private bool isPositioned = false;

    private void Awake()
    {
        rectTransform = GetComponent<RectTransform>();

        if (vrCamera == null)
        {
            vrCamera = Camera.main;
            if (vrCamera == null)
            {
                Debug.LogWarning("[VRJournalPositioner] No VR camera found! Journal may not position correctly.");
            }
        }
    }

    private void OnEnable()
    {
        if (vrCamera != null)
        {
            PositionInFrontOfCamera();
        }
    }

    private void Update()
    {
        if (vrCamera != null && faceCamera)
        {
            transform.LookAt(vrCamera.transform.position);
            transform.Rotate(0, 180f, 0);
        }
    }

    public void PositionInFrontOfCamera()
    {
        if (vrCamera == null)
        {
            Debug.LogWarning("[VRJournalPositioner] Cannot position - no camera reference!");
            return;
        }

        Vector3 cameraForward = vrCamera.transform.forward;
        cameraForward.y = 0;
        cameraForward.Normalize();

        Vector3 cameraPosition = vrCamera.transform.position;
        cameraPosition.y += heightOffset;

        targetPosition = cameraPosition + (cameraForward * distanceFromCamera);

        transform.position = targetPosition;

        if (faceCamera)
        {
            transform.LookAt(vrCamera.transform.position);
            transform.Rotate(0, 180f, 0);
        }

        isPositioned = true;
    }

    public void SetCamera(Camera camera)
    {
        vrCamera = camera;
        if (gameObject.activeInHierarchy)
        {
            PositionInFrontOfCamera();
        }
    }
}
