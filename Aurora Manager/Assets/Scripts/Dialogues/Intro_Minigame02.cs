using UnityEngine;
using Yarn.Unity;
using System.Collections;

public class Intro_Minigame02 : MonoBehaviour
{
    [Header("Minigame")]
    [SerializeField] private MagneticLayerLooper magneticLayerLooper;

    [YarnCommand("wait_for_minigame02")]
    public IEnumerator WaitForMinigame02()
    {
        yield return new WaitUntil(
            () => magneticLayerLooper.IsGameFinished
        );
    }

    [YarnCommand("start_particle")]
    public void StartParticle()
    {
        magneticLayerLooper.StartGame();
    }

}