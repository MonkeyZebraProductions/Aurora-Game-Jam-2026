using UnityEngine;

public class MagneticLayer : MonoBehaviour
{
    [Header("Geometry")]
    [SerializeField] private float radius = 12f;
    [SerializeField] private float layerHeight = 10f;
    [SerializeField] private float thickness = 0.08f;
    [SerializeField] private float depth = 0.5f;
    [SerializeField] private int segmentsPerSide = 12;

    [Header("Gap")]
    [SerializeField] private float gapHeight = 2f;
    [SerializeField] private float amplitude = 2.5f;

    [Header("Rotation")]
    [SerializeField] private float rotationSpeed = 20f;

    [Header("Visuals")]
    [SerializeField] private Material layerMaterial;

    private Transform[] upperSegments;
    private Transform[] lowerSegments;

    private float angle;

    public float XPosition => transform.position.x;

    private void Awake()
    {
        upperSegments = CreateSegments("Upper");
        lowerSegments = CreateSegments("Lower");
    }

    private void FixedUpdate()
    {
        angle += rotationSpeed * Time.fixedDeltaTime;
        angle = Mathf.Repeat(angle, 360f);

        UpdateLayer();
    }

    public void Initialize(Vector3 position)
    {
        transform.position = position;
        angle = Random.Range(0f, 360f);

        UpdateLayer();
    }

    private Transform[] CreateSegments(string prefix)
    {
        Transform[] segments = new Transform[segmentsPerSide];

        for (int i = 0; i < segmentsPerSide; i++)
        {
            GameObject segment = GameObject.CreatePrimitive(
                PrimitiveType.Cube
            );

            segment.name = $"{prefix}_{i:00}";
            segment.layer = gameObject.layer;
            segment.transform.SetParent(transform, false);

            segment.GetComponent<BoxCollider>().isTrigger = true;

            if (layerMaterial != null)
            {
                segment.GetComponent<Renderer>().sharedMaterial =
                    layerMaterial;
            }

            segments[i] = segment.transform;
        }

        return segments;
    }

    private void UpdateLayer()
    {
        float gapY = Mathf.Sin(angle * Mathf.Deg2Rad) * amplitude;

        float gapTop = gapY + gapHeight * 0.5f;
        float gapBottom = gapY - gapHeight * 0.5f;

        UpdateArc(
            upperSegments,
            gapTop,
            layerHeight * 0.5f
        );

        UpdateArc(
            lowerSegments,
            -layerHeight * 0.5f,
            gapBottom
        );
    }

    private void UpdateArc(
        Transform[] segments,
        float startY,
        float endY)
    {
        for (int i = 0; i < segments.Length; i++)
        {
            float t0 = (float)i / segments.Length;
            float t1 = (float)(i + 1) / segments.Length;

            Vector3 p0 = GetArcPoint(
                Mathf.Lerp(startY, endY, t0)
            );

            Vector3 p1 = GetArcPoint(
                Mathf.Lerp(startY, endY, t1)
            );

            Vector3 direction = p1 - p0;

            Transform segment = segments[i];

            segment.localPosition = (p0 + p1) * 0.5f;

            segment.localRotation = Quaternion.Euler(
                0f,
                0f,
                Mathf.Atan2(direction.y, direction.x)
                    * Mathf.Rad2Deg
            );

            segment.localScale = new Vector3(
                direction.magnitude + 0.02f,
                thickness,
                depth
            );
        }
    }

    private Vector3 GetArcPoint(float y)
    {
        float x = radius - Mathf.Sqrt(
            Mathf.Max(0f, radius * radius - y * y)
        );

        return new Vector3(x, y, 0f);
    }
}