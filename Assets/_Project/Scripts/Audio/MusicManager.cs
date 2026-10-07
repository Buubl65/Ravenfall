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
    }

    public void Push(AudioClip clip, float volume, float duration)
    {
        musicStack.Add(new MusicEntry { Clip = clip, Volume = volume });

        if (isActiveAndEnabled && (mainChannel.clip != clip || volume != mainChannel.volume))
            fadeRoutine = StartCoroutine(MusicTransition(clip, volume, duration));
    }

    public void Pop(AudioClip clip, float duration)
    {
        if (musicStack.Count == 0 || musicStack[musicStack.Count - 1].Clip != clip)
        {
            Debug.LogWarning("MusicManager: клас не співпадає з останнім записом, Pop скасовано.");
            return;
        }

        musicStack.RemoveAt(musicStack.Count - 1);

        MusicEntry next = musicStack.Count > 0 ? musicStack[musicStack.Count - 1] : default;

        if (isActiveAndEnabled && (mainChannel.clip != clip || mainChannel.volume > 0))
            fadeRoutine = StartCoroutine(MusicTransition(next.Clip, next.Volume, duration));
    }

    private IEnumerator MusicTransition(AudioClip toClip, float volume, float duration)
    {
        if (mainChannel.isPlaying)
            yield return Fade(mainChannel.volume, 0f, duration * 0.5f);

        if (toClip)
        {
            mainChannel.clip = toClip;
            mainChannel.Play();

            yield return Fade(mainChannel.volume, volume, duration * 0.5f);
        }
    }

    public void Play(AudioClip clip, float volume)
    {
        if (fadeRoutine != null)
            StopCoroutine(fadeRoutine);

        musicStack.Clear();

        if (!mainChannel.isPlaying)
            mainChannel.volume = 0;

        Push(clip, volume, 0f);
    }

    public void Stop()
    {
        mainChannel.Stop();
        mainChannel.clip = null;
        mainChannel.volume = 0;
        musicStack.Clear();
    }

    public void FadeOut(float duration = 1f)
    {
        FadeOutTo(0f, duration);
    }

    public void FadeOutTo(float to, float duration = 1f)
    {
        fadeRoutine = StartCoroutine(Fade(mainChannel.volume, to, duration));
    }

    public void FadeIn(float toVolume, float duration = 1f)
    {
        FadeInFrom(mainChannel.volume, toVolume, duration);
    }

    public void FadeInFrom(float from, float volume, float duration = 1f)
    {
        fadeRoutine = StartCoroutine(Fade(from, volume, duration));
    }

    public IEnumerator Fade(float from, float to, float duration)
    {
        float t = 0f;
        while (t < duration)
        {
            t += Time.deltaTime;
            yield return null;

            mainChannel.volume = t > 0 ? Mathf.Lerp(from, to, t / duration) : from;
        }

        mainChannel.volume = to;
    }
}