using UnityEngine;
using UnityEngine.UI;
using Yarn.Unity;

public class Chapter1Images : MonoBehaviour
{
    [SerializeField]
    private Image imageScreen;
    [SerializeField]
    private Sprite[] screenImages;

    [YarnCommand("set_image")]
    private void ShowImage(int index)
    {
        imageScreen.sprite = screenImages[index];
    }
}
