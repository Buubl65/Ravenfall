using UnityEngine;

public class CutsceneTrigger : MonoBehaviour
{
    [SerializeField] private CutsceneController cutscene;
    [SerializeField] private bool playOnce = true;

    private bool played;
    internal bool Used => playOnce && played;
    internal void RestoreUsed() => played = true;

    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player") && !other.GetComponentInParent<PlayerInteractor>())
            return;

        if (playOnce && played)
            return;

        played = true;

        if (cutscene != null)
            cutscene.Play();
    }
}
