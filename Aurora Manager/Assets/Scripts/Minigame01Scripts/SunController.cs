using UnityEngine;
using UnityEngine.UI;

public class SunController : MonoBehaviour
{
    [Header("Game Settings")]
   // [SerializeField] private float gameDuration = 5f;
    [SerializeField] private float KPICap = 4f;

    [Header("Gauge")]
    [SerializeField] private Image gaugeFillImage;
    [SerializeField] private float maxEnergy = 100f;

    [Header("Energy Decay")]
    [SerializeField] private float decayRate = 0.5f;
    [SerializeField] private float decayDelay = 0.5f;

    [Header("Particles")]
    [SerializeField] private ParticleSystem solarParticles;
    [SerializeField] private float maxEmissionRate = 80f;

    private float currentEnergy;
    private float lastClickTime;
    private float elapsedTime;

    private bool isGameFinished;
    public bool IsGameFinished => isGameFinished;

    private void Start()
    {
        GameData.KPI = 0;
        UpdateVisuals();
    }

    private void Update()
    {
        if (isGameFinished)
            return;

        elapsedTime += Time.deltaTime;

        float normalized = Mathf.Clamp01(currentEnergy / maxEnergy);

        float currentKPI = Mathf.RoundToInt(normalized * 9f);

        if (currentKPI >= KPICap)
        {
            FinishGame();
            return;
        }

        // Finish the minigame when time runs out
        // if (elapsedTime >= gameDuration)
        // {
        //     FinishGame();
        //     return;
        // }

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
        if (isGameFinished)
            return;

        lastClickTime = Time.time;

        currentEnergy = Mathf.Clamp(
            currentEnergy + amount, 0f, maxEnergy
        );

        UpdateVisuals();
    }

    private void FinishGame()
    {
        isGameFinished = true;

        // Convert energy to KPI
        float normalized = Mathf.Clamp01(currentEnergy / maxEnergy);

        GameData.KPI = Mathf.RoundToInt(normalized * 9f);

        Debug.Log($"Minigame finished! KPI: {GameData.KPI}");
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