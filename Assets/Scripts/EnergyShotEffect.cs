using UnityEngine;

public class EnergyShotEffect : MonoBehaviour
{
    [Header("Rotation")]
    public float rotationSpeed = 100f;
    public Vector3 rotationAxis = Vector3.up;

    [Header("Bobbing")]
    public bool enableBobbing = true;
    public float bobbingSpeed = 2f;
    public float bobbingAmount = 0.2f;

    [Header("Pulsing")]
    public bool enablePulsing = true;
    public float pulseSpeed = 2f;
    public float pulseMin = 0.8f;
    public float pulseMax = 1.2f;

    private Vector3 startPosition;
    private Vector3 startScale;

    private void Start()
    {
        startPosition = transform.position;
        startScale = transform.localScale;
    }

    private void Update()
    {
        transform.Rotate(rotationAxis, rotationSpeed * Time.deltaTime);

        if (enableBobbing)
        {
            float newY = startPosition.y + Mathf.Sin(Time.time * bobbingSpeed) * bobbingAmount;
            transform.position = new Vector3(startPosition.x, newY, startPosition.z);
        }

        if (enablePulsing)
        {
            float scale = Mathf.Lerp(pulseMin, pulseMax, (Mathf.Sin(Time.time * pulseSpeed) + 1f) / 2f);
            transform.localScale = startScale * scale;
        }
    }
}
