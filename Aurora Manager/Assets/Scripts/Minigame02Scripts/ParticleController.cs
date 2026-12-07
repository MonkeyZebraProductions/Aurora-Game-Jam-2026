using System.Collections;
using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class ParticleController : MonoBehaviour
{
    [Header("Movement")]
    [SerializeField] private float forwardSpeed = 3f;
    [SerializeField] private float verticalSpeed = 3f;
    [SerializeField] private float minY = -4f;
    [SerializeField] private float maxY = 4f;

    [Header("Collision Penalty")]
    [SerializeField] private float hitSpeedMultiplier = 0.4f;
    [SerializeField] private float hitDuration = 1.5f;
    [SerializeField] private float blinkInterval = 0.1f;
    [SerializeField] private float recoveryDuration = 0.5f;

    [Header("Visuals")]
    [SerializeField] private Renderer particleRenderer;

    private Rigidbody rb;
    private float verticalInput;
    private float currentForwardSpeed;

    private bool isHit;
    private bool isMoving = true;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
        currentForwardSpeed = forwardSpeed;
    }

    private void Update()
    {
        if (Input.GetKey(KeyCode.UpArrow))
            verticalInput = 1f;
        else if (Input.GetKey(KeyCode.DownArrow))
            verticalInput = -1f;
        else
            verticalInput = 0f;
    }

    private void FixedUpdate()
    {
        if (!isMoving)
            return;

        Vector3 position = rb.position;

        position.x += currentForwardSpeed * Time.fixedDeltaTime;
        position.y += verticalInput * verticalSpeed
                      * Time.fixedDeltaTime;

        position.y = Mathf.Clamp(position.y, minY, maxY);

        rb.MovePosition(position);
    }

    public void MoveUp()
    {
        verticalInput = 1f;
    }

    public void MoveDown()
    {
        verticalInput = -1f;
    }

    public void StopVerticalMovement()
    {
        verticalInput = 0f;
    }

    public void StopMovement()
    {
        isMoving = false;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (isHit || !isMoving)
            return;

        if (other.GetComponentInParent<MagneticLayer>() != null)
        {
            StartCoroutine(HitRoutine());
        }
    }

    private IEnumerator HitRoutine()
    {
        isHit = true;

        // Apply movement penalty
        currentForwardSpeed = forwardSpeed * hitSpeedMultiplier;

        float elapsed = 0f;

        // Blink while the particle is slowed down
        while (elapsed < hitDuration)
        {
            elapsed += Time.deltaTime;

            if (particleRenderer != null)
            {
                particleRenderer.enabled =
                    Mathf.FloorToInt(elapsed / blinkInterval) % 2 == 0;
            }

            yield return null;
        }

        if (particleRenderer != null)
            particleRenderer.enabled = true;

        // Restore normal movement speed
        float startSpeed = currentForwardSpeed;
        elapsed = 0f;

        while (elapsed < recoveryDuration)
        {
            elapsed += Time.deltaTime;

            currentForwardSpeed = Mathf.Lerp(
                startSpeed,
                forwardSpeed,
                elapsed / recoveryDuration
            );

            yield return null;
        }

        currentForwardSpeed = forwardSpeed;
        isHit = false;
    }
}