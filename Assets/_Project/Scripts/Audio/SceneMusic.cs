using UnityEngine;

/// Обгортка над MusicManager для конкретного треку - вішається на зону/тригер,
/// а методи викликаються з подій (наприклад OnInteract у InteractableObject,
/// або OnTriggerEnter/Exit у власному тригері зони).
public class SceneMusic : MonoBehaviour
{
    [SerializeField] private AudioClip music;
    [SerializeField] private float volume = 1f;
    [SerializeField] private bool playOnStart;

    private void Start()
    {
        if (!MusicManager.Exists || !playOnStart)
            return;

        if (music)
            Play();
        else
            Stop();
    }

    public void Play()
    {
        if (!MusicManager.Exists) return;
        MusicManager.Instance.Play(music, volume);
    }

    public void Stop()
    {
        if (!MusicManager.Exists) return;
        MusicManager.Instance.Stop();
    }

    public void FadeIn(float duration = 1f)
    {
        if (!MusicManager.Exists) return;
        MusicManager.Instance.Play(music, volume);
        MusicManager.Instance.FadeInFrom(0f, volume, duration);
    }

    public void FadeOut(float duration = 1f)
    {
        if (!MusicManager.Exists) return;
        MusicManager.Instance.FadeOut(duration);
    }

    public void Push(float duration = 1f)
    {
        if (!MusicManager.Exists) return;
        MusicManager.Instance.Push(music, volume, duration);
    }

    public void Pop(float duration = 1f)
    {
        if (!MusicManager.Exists) return;
        MusicManager.Instance.Pop(music, duration);
    }
}
