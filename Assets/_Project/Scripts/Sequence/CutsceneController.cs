using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Events;

public class CutsceneController : MonoBehaviour
{
    [SerializeField] private PlayableDirector timeline;

    [Header("Events")]
    [SerializeField] private UnityEvent onCutsceneFinished;

    private bool isPlaying;

    public void Play()
    {
        if (timeline == null)
        {
            Debug.LogWarning("Timeline не призначений.");
            return;
        }

        if (isPlaying)
            return;

        isPlaying = true;

        timeline.Play();
    }

    public void FinishCutscene()
    {
        if (!isPlaying)
            return;

        isPlaying = false;

        onCutsceneFinished?.Invoke();
    }
}