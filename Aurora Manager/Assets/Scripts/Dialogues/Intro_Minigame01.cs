using UnityEngine;
using Yarn.Unity;
using System.Collections;

public class Intro_Minigame01 : MonoBehaviour
{
    [Header("Minigame")]
    [SerializeField] private SunController sunController;

    [YarnCommand("wait_for_minigame01")]
    public IEnumerator WaitForSun()
    {
        yield return new WaitUntil(
            () => sunController.IsGameFinished
        );
    }
}