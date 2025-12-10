using UnityEngine;

public class HandGlowController : MonoBehaviour
{
    [Header("Glow Settings")]
    [Tooltip("Color of the hand glow")]
    public Color glowColor = new Color(0.3f, 0.7f, 1f, 0.8f);

    [Tooltip("Size of the glow effect")]
    [Range(0.05f, 0.3f)]
    public float glowSize = 0.1f;

    [Tooltip("Glow intensity")]
    [Range(0f, 2f)]
    public float glowIntensity = 1f;

    [Tooltip("Pulse effect speed")]
    public float pulseSpeed = 2f;

    [Tooltip("Enable pulsing glow")]
    public bool enablePulse = true;

    [Header("Hand References")]
    public Transform leftHandRoot;
    public Transform rightHandRoot;

    [Header("Advanced")]
    [Tooltip("Number of glow spheres per hand")]
    public int glowSphereCount = 3;

    [Tooltip("Use simple sphere glow (fallback if materials not working)")]
    public bool useSimpleGlow = true;

    private GameObject leftGlow;
    private GameObject rightGlow;
    private Material glowMaterial;
    private Renderer leftRenderer;
    private Renderer rightRenderer;

    private OVRHand leftOVRHand;
    private OVRHand rightOVRHand;

    private void Start()
    {
        InitializeGlowMaterial();
        FindHands();
        CreateHandGlows();
    }

    private void InitializeGlowMaterial()
    {
        glowMaterial = new Material(Shader.Find("Sprites/Default"));
        glowMaterial.color = glowColor;
        glowMaterial.SetInt("_SrcBlend", (int)UnityEngine.Rendering.BlendMode.SrcAlpha);
        glowMaterial.SetInt("_DstBlend", (int)UnityEngine.Rendering.BlendMode.One);
        glowMaterial.SetInt("_ZWrite", 0);
        glowMaterial.EnableKeyword("_ALPHABLEND_ON");
        glowMaterial.renderQueue = 3000;
    }

    private void FindHands()
    {
        OVRHand[] hands = FindObjectsOfType<OVRHand>();
        foreach (OVRHand hand in hands)
        {
            string handName = hand.gameObject.name.ToLower();
            if (handName.Contains("left"))
            {
                leftOVRHand = hand;
                leftHandRoot = hand.transform;
            }
            else if (handName.Contains("right"))
            {
                rightOVRHand = hand;
                rightHandRoot = hand.transform;
            }
        }

        if (leftHandRoot == null)
        {
            leftHandRoot = GameObject.Find("LeftHandAnchor")?.transform;
        }
        if (rightHandRoot == null)
        {
            rightHandRoot = GameObject.Find("RightHandAnchor")?.transform;
        }
    }

    private void CreateHandGlows()
    {
        if (leftHandRoot != null)
        {
            leftGlow = CreateGlowForHand(leftHandRoot, "LeftHandGlow");
            leftRenderer = leftGlow.GetComponentInChildren<Renderer>();
            Debug.Log("[HandGlow] Created left hand glow");
        }
        else
        {
            Debug.LogWarning("[HandGlow] No left hand found! Add OVRCameraRig or OVRHandPrefab to scene for VR hand tracking.");
        }

        if (rightHandRoot != null)
        {
            rightGlow = CreateGlowForHand(rightHandRoot, "RightHandGlow");
            rightRenderer = rightGlow.GetComponentInChildren<Renderer>();
            Debug.Log("[HandGlow] Created right hand glow");
        }
        else
        {
            Debug.LogWarning("[HandGlow] No right hand found! Add OVRCameraRig or OVRHandPrefab to scene for VR hand tracking.");
        }

        if (leftHandRoot == null && rightHandRoot == null)
        {
            Debug.LogWarning("[HandGlow] ⚠️ NO HANDS FOUND! To enable hand glow:\n" +
                "1. Add OVRCameraRig prefab to scene (from Meta XR SDK)\n" +
                "2. Or add OVRHandPrefab for hand tracking\n" +
                "3. Hand glow will work automatically when hands are tracked in VR");
        }
    }

    private GameObject CreateGlowForHand(Transform handRoot, string name)
    {
        GameObject glowParent = new GameObject(name);
        glowParent.transform.SetParent(handRoot, false);
        glowParent.transform.localPosition = Vector3.zero;

        GameObject glowSphere = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        glowSphere.name = "GlowSphere";
        glowSphere.transform.SetParent(glowParent.transform, false);
        glowSphere.transform.localPosition = Vector3.zero;
        glowSphere.transform.localScale = Vector3.one * glowSize;

        Destroy(glowSphere.GetComponent<Collider>());

        Renderer renderer = glowSphere.GetComponent<Renderer>();
        renderer.material = glowMaterial;
        renderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        renderer.receiveShadows = false;

        return glowParent;
    }

    private void Update()
    {
        UpdateGlowVisibility();
        UpdateGlowEffect();
    }

    private void UpdateGlowVisibility()
    {
        if (leftGlow != null && leftOVRHand != null)
        {
            leftGlow.SetActive(leftOVRHand.IsTracked);
        }
        else if (leftGlow != null)
        {
            leftGlow.SetActive(true);
        }

        if (rightGlow != null && rightOVRHand != null)
        {
            rightGlow.SetActive(rightOVRHand.IsTracked);
        }
        else if (rightGlow != null)
        {
            rightGlow.SetActive(true);
        }
    }

    private void UpdateGlowEffect()
    {
        if (!enablePulse) return;

        float pulse = (Mathf.Sin(Time.time * pulseSpeed) + 1f) * 0.5f;
        float alpha = Mathf.Lerp(0.4f, 1f, pulse) * glowColor.a;

        Color currentColor = new Color(glowColor.r, glowColor.g, glowColor.b, alpha);

        if (leftRenderer != null)
        {
            leftRenderer.material.color = currentColor;
        }

        if (rightRenderer != null)
        {
            rightRenderer.material.color = currentColor;
        }
    }

    public void SetGlowColor(Color color)
    {
        glowColor = color;
        if (glowMaterial != null)
        {
            glowMaterial.color = color;
        }
    }

    public void SetGlowSize(float size)
    {
        glowSize = size;
        if (leftGlow != null)
        {
            leftGlow.transform.GetChild(0).localScale = Vector3.one * size;
        }
        if (rightGlow != null)
        {
            rightGlow.transform.GetChild(0).localScale = Vector3.one * size;
        }
    }

    public void SetGlowEnabled(bool enabled)
    {
        if (leftGlow != null) leftGlow.SetActive(enabled);
        if (rightGlow != null) rightGlow.SetActive(enabled);
    }
}
