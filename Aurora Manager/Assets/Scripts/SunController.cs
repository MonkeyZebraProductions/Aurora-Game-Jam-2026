using UnityEngine;
using UnityEngine.UI;

public class SunController : MonoBehaviour
{
    [Header("Gauge")]
    [SerializeField] private Image gaugeFillImage;
    [SerializeField] private float maxEnergy = 100f;

    [Header("Energy Decay")]
    [SerializeField] private float decayRate = 0.5f;
    [SerializeField] private float decayDelay = 0.5f;

    [Header("Particles")]
    [SerializeField] private ParticleSystem solarParticles;
    [SerializeField] private float maxEmissionRate = 80f;

    private float currentEnergy = 0f;
    private float lastClickTime;

    private void Start()
    {
        UpdateVisuals();
    }

    private void Update()
    {
        // Decrease energy when the player stops pumping
        if (Time.time - lastClickTime >= decayDelay && currentEnergy > 0f)
        {
            currentEnergy = Mathf.Max(
                0f, currentEnergy - decayRate * Time.deltaTime
            );

            UpdateVisuals();
        }
    }

    public void AddEnergy(float amount)
    {
        lastClickTime = Time.time;

        currentEnergy = Mathf.Clamp(
            currentEnergy + amount, 0f, maxEnergy
        );

        UpdateVisuals();
    }

    private void UpdateVisuals()
    {
        float normalized = currentEnergy / maxEnergy;

        if (gaugeFillImage != null)
            gaugeFillImage.fillAmount = normalized;

        if (solarParticles != null)
        {
            var emission = solarParticles.emission;
            emission.rateOverTime = normalized * maxEmissionRate;

            if (normalized > 0f && !solarParticles.isPlaying)
                solarParticles.Play();

            if (normalized <= 0f && solarParticles.isPlaying)
                solarParticles.Stop();
        }
    }
}