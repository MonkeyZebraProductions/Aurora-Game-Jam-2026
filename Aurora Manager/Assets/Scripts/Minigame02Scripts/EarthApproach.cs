using UnityEngine;

public class EarthApproach : MonoBehaviour
{
    [SerializeField] private MagneticLayerLooper layerLooper;

    [Header("Scale")]
    [SerializeField] private Vector3 startScale = new Vector3(1.2f, 1.2f, 1.2f);
    [SerializeField] private Vector3 endScale = new Vector3(4f, 4f, 4f);

    [Header("Position")]
    [SerializeField] private Vector3 startLocalPosition = new Vector3(9f, 2.5f, 10f);
    [SerializeField] private Vector3 endLocalPosition = new Vector3(7.5f, 1.8f, 10f);

    [Header("Animation")]
    [SerializeField] private float smoothingSpeed = 2f;
    [SerializeField] private float rotationSpeed = 10f;

    private float currentProgress;

    private void Start()
    {
        transform.localScale = startScale;
        transform.localPosition = startLocalPosition;
    }

    private void Update()
    {
        if (layerLooper == null || layerLooper.TotalLayers == 0)
            return;

        float targetProgress = Mathf.Clamp01(
            (float)layerLooper.PassedLayers / layerLooper.TotalLayers
        );

        // Smoothly approach the target progress
        currentProgress = Mathf.Lerp(
            currentProgress,
            targetProgress,
            1f - Mathf.Exp(-smoothingSpeed * Time.deltaTime)
        );

        transform.localScale = Vector3.Lerp(
            startScale, endScale, currentProgress
        );

        transform.localPosition = Vector3.Lerp(
            startLocalPosition, endLocalPosition, currentProgress
        );
    }

    private void LateUpdate()
    {
        transform.Rotate(0f, rotationSpeed * Time.deltaTime, 0f);
    }
}