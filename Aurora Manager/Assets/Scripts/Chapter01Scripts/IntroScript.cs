using UnityEngine;
using UnityEngine.UI;
using Yarn.Unity;
using System.Collections;

public class IntroSequence : MonoBehaviour
{
    [Header("Audio")]
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip musicClip;
    [SerializeField] private AudioClip staticClip;

    [Header("Timing")]
    [SerializeField] private float musicDuration = 10f;
    [SerializeField] private float staticDuration = 5f;

    [Header("Screen")]
    [SerializeField] private Image imageScreen;
    [SerializeField] private float imageChangeInterval = 0.5f;
    [SerializeField] private Sprite[] screenImages = new Sprite[4];
    [SerializeField] private Sprite blackImage;

    [Header("Dialogue")]
    [SerializeField] private DialogueRunner dialogueRunner;
    [SerializeField] private string startNode = "Chapter1";

    private IEnumerator Start()
    {
        // Play music
        audioSource.clip = musicClip;
        audioSource.loop = true;
        audioSource.Play();

        imageScreen.color = Color.white;

        float elapsed = 0f;
        int imageIndex = 0;

        // Cycle through screen images
        while (elapsed < musicDuration)
        {
            imageScreen.sprite = screenImages[imageIndex];

            float delay = Mathf.Min(
                Mathf.Max(0.01f, imageChangeInterval),
                musicDuration - elapsed
            );

            yield return new WaitForSeconds(delay);

            elapsed += delay;
            imageIndex = (imageIndex + 1) % screenImages.Length;
        }

        // Turn off the screen
        imageScreen.sprite = blackImage;

        // Play radio static
        audioSource.Stop();
        audioSource.clip = staticClip;
        audioSource.Play();

        yield return new WaitForSeconds(staticDuration);

        // Start dialogue
        audioSource.Stop();
        dialogueRunner.StartDialogue(startNode);
    }
}