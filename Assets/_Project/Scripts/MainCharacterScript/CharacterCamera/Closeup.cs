using System;
using System.Collections;
using UnityEngine;

/// Базовий клас для "closeup" - переходу в режим огляду (камера впритул, огляд предмета тощо).
public abstract class Closeup : MonoBehaviour
{
    [SerializeField] private bool pauseGame = true;
    [SerializeField] private CanvasGroup fadeCanvas; 
    [SerializeField] private float fadeOutDuration = 0.5f;
    [SerializeField] private float fadeInDuration = 0.5f;

    public abstract IEnumerator ActivationRoutine();
    public abstract IEnumerator DeactivationRoutine();

    public void Activate()
    {
        StartCoroutine(StartCloseupRoutine(ActivationRoutine));
    }

    public void Deactivate(float delay = 0f)
    {
        if (gameObject.activeInHierarchy)
            StartCoroutine(EndCloseupRoutine(DeactivationRoutine, delay));
    }

    private IEnumerator StartCloseupRoutine(Func<IEnumerator> activationRoutine)
    {
        if (pauseGame)
            Time.timeScale = 0f;

        yield return Fade(0f, 1f, fadeOutDuration);

        yield return StartCoroutine(activationRoutine?.Invoke());

        yield return Fade(1f, 0f, fadeInDuration);
    }

    private IEnumerator EndCloseupRoutine(Func<IEnumerator> deactivationRoutine, float delay)
    {
        if (delay > 0f)
            yield return new WaitForSecondsRealtime(delay);

        yield return Fade(0f, 1f, fadeOutDuration);

        yield return StartCoroutine(deactivationRoutine?.Invoke());

        yield return Fade(1f, 0f, fadeInDuration);

        if (pauseGame)
            Time.timeScale = 1f;
    }

    private IEnumerator Fade(float from, float to, float duration)
    {
        if (!fadeCanvas || duration <= 0f)
            yield break;

        float t = 0f;
        fadeCanvas.alpha = from;
        while (t < duration)
        {
            t += Time.unscaledDeltaTime;
            fadeCanvas.alpha = Mathf.Lerp(from, to, t / duration);
            yield return null;
        }
        fadeCanvas.alpha = to;
    }
}