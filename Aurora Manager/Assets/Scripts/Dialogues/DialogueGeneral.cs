using UnityEngine;
using TMPro;
using Yarn.Unity;
using Yarn.Markup;
using System.Threading;
using System.Collections;
using UnityEngine.SceneManagement;

public class DialogueGeneral : ActionMarkupHandler
{
    [SerializeField] private AudioSource audioSource;

    [Header("Volume")]
    [Range(0f, 1f)]
    [SerializeField] private float normalVolume = 0.5f;

    [Range(0f, 1f)]
    [SerializeField] private float whisperVolume = 0.2f;

    [Range(0f, 1f)]
    [SerializeField] private float surpriseVolume = 0.9f;

    [Header("Fade")]
    [SerializeField] private float fadeOutDuration = 0.2f;

    private Coroutine fadeCoroutine;

    public override void OnPrepareForLine(
        MarkupParseResult line, TMP_Text text)
    {
    }

    public override void OnLineDisplayBegin(
    MarkupParseResult line, TMP_Text text)
    {
        if (fadeCoroutine != null)
        {
            StopCoroutine(fadeCoroutine);
            fadeCoroutine = null;
        }

        audioSource.Stop();

        // Default sound settings
        audioSource.volume = normalVolume;
        audioSource.pitch = Random.Range(0.98f, 1.02f);

        foreach (var attribute in line.Attributes)
        {
            Debug.Log($"Detected attribute: {attribute.Name}");

            if (attribute.Name == "quiet_audio")
            {
                audioSource.pitch = 0.9f;
                audioSource.volume = whisperVolume;
            }
            else if (attribute.Name == "loud_audio")
            {
                audioSource.pitch = 1.1f;
                audioSource.volume = surpriseVolume;
            }
        }

        Debug.Log($"Volume: {audioSource.volume}, Pitch: {audioSource.pitch}");

        audioSource.Play();
    }

    public override void OnLineDisplayComplete()
    {
        StartFadeOut();
    }

    public override void OnLineWillDismiss()
    {
        StartFadeOut();
    }

    private void StartFadeOut()
    {
        if (fadeCoroutine != null || !audioSource.isPlaying)
            return;

        if (fadeOutDuration <= 0f)
        {
            audioSource.Stop();
            return;
        }

        fadeCoroutine = StartCoroutine(FadeOut());
    }

    private IEnumerator FadeOut()
    {
        float startVolume = audioSource.volume;
        float elapsed = 0f;

        while (elapsed < fadeOutDuration)
        {
            elapsed += Time.unscaledDeltaTime;

            audioSource.volume = Mathf.Lerp(
                startVolume,
                0f,
                elapsed / fadeOutDuration
            );

            yield return null;
        }

        audioSource.volume = 0f;
        audioSource.Stop();

        fadeCoroutine = null;
    }

    public override YarnTask OnCharacterWillAppear(
        int currentCharacterIndex,
        MarkupParseResult line,
        CancellationToken cancellationToken)
    {
        return YarnTask.CompletedTask;
    }

    private void OnDisable()
    {
        if (fadeCoroutine != null)
        {
            StopCoroutine(fadeCoroutine);
            fadeCoroutine = null;
        }

        if (audioSource != null)
            audioSource.Stop();
    }

    [YarnCommand("load_scene")]
    public void LoadScene(string sceneName)
    {
        SceneManager.LoadScene(sceneName);
    }

    [YarnCommand("safe_wait")]
    public async YarnTask SafeWait(
        float seconds,
        CancellationToken cancellationToken)
    {
        float elapsed = 0f;

        while (elapsed < seconds &&
            !cancellationToken.IsCancellationRequested)
        {
            elapsed += Time.unscaledDeltaTime;

            await YarnTask.Yield();
        }
    }
}