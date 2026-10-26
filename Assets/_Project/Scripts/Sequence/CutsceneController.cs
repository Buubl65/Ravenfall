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