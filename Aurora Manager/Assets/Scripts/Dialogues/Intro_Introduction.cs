using UnityEngine;
using UnityEngine.UI;
using Yarn.Unity;
using System.Collections;
using UnityEngine.SceneManagement;

public class Intro_Introduction : MonoBehaviour
{
    [Header("Monitor")]
    [SerializeField] private Image imageScreen;
    [SerializeField] private Sprite earthImage;
    [SerializeField] private Sprite blackImage;

    [Header("Lighting")]
    [SerializeField] private GameObject controlDesk;
    [SerializeField] private GameObject controlDeskLightsOff;
    [SerializeField] private GameObject lighting;
    [SerializeField] private GameObject lightingOff;
    [SerializeField] private GameObject consoleSpotlight;

    [Header("Sound Effects")]
    [SerializeField] private AudioSource sfxSource;
    [SerializeField] private AudioClip lightsOnSFX;
    [SerializeField] private AudioClip spotLightOnSFX;

    [Header("Minigames")]
    [SerializeField] private SunController sunController;

    [YarnCommand("show_earth")]
    public void ShowEarth()
    {
        imageScreen.sprite = earthImage;
    }

    [YarnCommand("hide_earth")]
    public void HideEarth()
    {
        imageScreen.sprite = blackImage;
    }

    [YarnCommand("lights_on")]
    public IEnumerator LightsOn()
    {
        controlDeskLightsOff.SetActive(false);
        lightingOff.SetActive(false);
    
        sfxSource.PlayOneShot(lightsOnSFX);
        controlDesk.SetActive(true);
        lighting.SetActive(true);

        yield return new WaitForSeconds(0.5f);
        lightingOff.SetActive(true);
        lighting.SetActive(false);

        yield return new WaitForSeconds(0.2f);
        lighting.SetActive(true);
        lightingOff.SetActive(false);
    }

    [YarnCommand("console_spotlight_on")]
    public void ConsoleSpotlightOn()
    {
        consoleSpotlight.SetActive(true);
        sfxSource.PlayOneShot(spotLightOnSFX);
    }

    [YarnCommand("console_spotlight_off")]
    public void ConsoleSpotlightOff()
    {
        consoleSpotlight.SetActive(false);
        sfxSource.PlayOneShot(spotLightOnSFX);
    }
}