using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Playables;
using UnityEngine.Events;

public class CutsceneController : MonoBehaviour
{
    [SerializeField] private PlayableDirector timeline;
    [SerializeField] private Key skipKey = Key.Space;

    [Header("Events")]
    [SerializeField] private UnityEvent onCutsceneFinished;

    private bool isPlaying;
    private static int playingCount;
    public static bool BlocksPlayerControl => playingCount > 0;

    private void OnEnable() { if (timeline) timeline.stopped += OnTimelineStopped; }
    private void OnDisable()
    {
        if (timeline) timeline.stopped -= OnTimelineStopped;
        ReleasePlayerControl();
    }
    private void OnTimelineStopped(PlayableDirector director) => FinishCutscene();

    private void LateUpdate()
    {
        if (isPlaying && skipKey != Key.None && Keyboard.current?[skipKey].wasPressedThisFrame == true)
            timeline.Stop();
    }

    public void Play()
    {
        if (timeline == null)
        {
            Debug.LogWarning("Timeline не призначений.");
            return;
        }

        if (isPlaying || !isActiveAndEnabled || !timeline.isActiveAndEnabled || !timeline.playableAsset)
            return;

        isPlaying = true;
        playingCount++;

        timeline.Play();
    }

    public void FinishCutscene()
    {
        if (!isPlaying)
            return;

        ReleasePlayerControl();
        onCutsceneFinished?.Invoke();
    }

    private void ReleasePlayerControl()
    {
        if (!isPlaying) return;
        isPlaying = false;
        playingCount--;
    }

    private void OnDrawGizmos()
    {
        if (TryGetComponent<BoxCollider>(out BoxCollider box))
        {
            Gizmos.color = new Color(1f, 0f, 1f, 0.35f);
            Gizmos.matrix = transform.localToWorldMatrix;
            Gizmos.DrawCube(box.center, box.size);
            Gizmos.matrix = Matrix4x4.identity;
        }
    }
}
