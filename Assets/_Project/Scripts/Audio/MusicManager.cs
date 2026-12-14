using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// Керує фоновою музикою через один AudioSource. Push/Pop працюють як стек -
/// зайшов у зону з іншою музикою (Push), вийшов (Pop) - і грає попередній шар.
public class MusicManager : MonoBehaviour
{
    public static MusicManager Instance { get; private set; }
    public static bool Exists => Instance != null;

    private struct MusicEntry
    {
        public AudioClip Clip;
        public float Volume;
    }

    [SerializeField] private AudioSource mainChannel;

    private Coroutine fadeRoutine;
    private readonly List<MusicEntry> musicStack = new();

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        if (!mainChannel) mainChannel = GetComponent<AudioSource>();
        if (!mainChannel) { Debug.LogError("MusicManager requires AudioSource.", this); enabled = false; }
    }

    private void OnDisable() => CancelFade();
    private void OnDestroy() { if (Instance == this) Instance = null; }
    private void CancelFade()
    {
        if (fadeRoutine != null) StopCoroutine(fadeRoutine);
        fadeRoutine = null;
    }
    private void TransitionTo(AudioClip clip, float volume, float duration)
    {
        CancelFade();
        if (!mainChannel || !isActiveAndEnabled) return;
        fadeRoutine = StartCoroutine(MusicTransition(clip, Mathf.Clamp01(volume), duration));
    }

    public void Push(AudioClip clip, float volume, float duration)
    {
        musicStack.Add(new MusicEntry { Clip = clip, Volume = volume });

        TransitionTo(clip, volume, duration);
    }

    public void Pop(AudioClip clip, float duration)
    {
        // Zones can exit out of order. Only changing the top changes playback.
        for (int i = musicStack.Count - 1; i >= 0; --i)
        {
            if (musicStack[i].Clip != clip) continue;
            bool wasTop = i == musicStack.Count - 1;
            musicStack.RemoveAt(i);
            if (wasTop)
            {
                MusicEntry next = musicStack.Count > 0 ? musicStack[musicStack.Count - 1] : default;
                TransitionTo(next.Clip, next.Volume, duration);
            }
            return;
        }
    }

    private IEnumerator MusicTransition(AudioClip toClip, float volume, float duration)
    {
        if (mainChannel.clip == toClip && mainChannel.isPlaying)
        {
            yield return Fade(mainChannel.volume, volume, duration);
            yield break;
        }
        if (mainChannel.isPlaying)
            yield return Fade(mainChannel.volume, 0f, duration * 0.5f);
        mainChannel.Stop();
        mainChannel.clip = toClip;
        mainChannel.volume = 0f;
        if (toClip)
        {
            mainChannel.Play();
            yield return Fade(0f, volume, duration * 0.5f);
        }
        fadeRoutine = null;
    }

    public void Play(AudioClip clip, float volume)
    {
        CancelFade();

        musicStack.Clear();
        Push(clip, volume, 0f);
    }

    public void Stop()
    {
        CancelFade();
        musicStack.Clear();
        if (!mainChannel) return;
        mainChannel.Stop();
        mainChannel.clip = null;
        mainChannel.volume = 0;
    }

    public void FadeOut(float duration = 1f)
    {
        FadeOutTo(0f, duration);
    }

    public void FadeOutTo(float to, float duration = 1f)
    {
        if (mainChannel) FadeInFrom(mainChannel.volume, to, duration);
    }

    public void FadeIn(float toVolume, float duration = 1f)
    {
        if (mainChannel) FadeInFrom(mainChannel.volume, toVolume, duration);
    }

    public void FadeInFrom(float from, float volume, float duration = 1f)
    {
        CancelFade();
        if (mainChannel && isActiveAndEnabled)
            fadeRoutine = StartCoroutine(Fade(from, volume, duration));
    }

    public IEnumerator Fade(float from, float to, float duration)
    {
        if (!mainChannel) yield break;
        from = Mathf.Clamp01(from);
        to = Mathf.Clamp01(to);
        mainChannel.volume = from;
        float t = 0f;
        while (t < duration)
        {
            t += Time.unscaledDeltaTime;
            yield return null;

            mainChannel.volume = t > 0 ? Mathf.Lerp(from, to, t / duration) : from;
        }

        mainChannel.volume = to;
    }
}