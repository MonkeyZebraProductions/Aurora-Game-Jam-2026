using UnityEngine;
using UnityEngine.UI;
using Yarn.Unity;

public class DialogueCommands : MonoBehaviour
{
    [Header("Monitor")]
    [SerializeField] private Image imageScreen;
    [SerializeField] private Sprite earthImage;
    [SerializeField] private Sprite blackImage;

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
}