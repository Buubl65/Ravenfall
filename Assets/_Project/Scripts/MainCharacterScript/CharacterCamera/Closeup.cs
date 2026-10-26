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

    private enum CloseupState { Inactive, Activating, Active, Deactivating }
    private CloseupState state;
    private void OnDisable()
    {
        StopAllCoroutines();
        GamePause.Release(this);
        state = CloseupState.Inactive;
        if (fadeCanvas) { fadeCanvas.alpha = 0f; fadeCanvas.blocksRaycasts = false; }
    }
    public abstract IEnumerator ActivationRoutine();
    public abstract IEnumerator DeactivationRoutine();

    public void Activate()
    {
        if (state != CloseupState.Inactive || !isActiveAndEnabled) return;
        state = CloseupState.Activating;
        StartCoroutine(StartCloseupRoutine(ActivationRoutine));
    }

    public void Deactivate(float delay = 0f)
    {
        if (state != CloseupState.Active || !isActiveAndEnabled) return;
        state = CloseupState.Deactivating;
        StartCoroutine(EndCloseupRoutine(DeactivationRoutine, delay));
    }

    private IEnumerator StartCloseupRoutine(Func<IEnumerator> activationRoutine)
    {
        if (pauseGame)
            GamePause.Acquire(this);

        yield return Fade(0f, 1f, fadeOutDuration);

        yield return StartCoroutine(activationRoutine?.Invoke());

        yield return Fade(1f, 0f, fadeInDuration);
        state = CloseupState.Active;
    }

    private IEnumerator EndCloseupRoutine(Func<IEnumerator> deactivationRoutine, float delay)
    {
        if (delay > 0f)
            yield return new WaitForSecondsRealtime(delay);

        yield return Fade(0f, 1f, fadeOutDuration);

        yield return StartCoroutine(deactivationRoutine?.Invoke());

        yield return Fade(1f, 0f, fadeInDuration);

        if (pauseGame)
            GamePause.Release(this);
        state = CloseupState.Inactive;
    }

    private IEnumerator Fade(float from, float to, float duration)
    {
        if (!fadeCanvas) yield break;
        if (duration <= 0f) { fadeCanvas.alpha = to; yield break; }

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