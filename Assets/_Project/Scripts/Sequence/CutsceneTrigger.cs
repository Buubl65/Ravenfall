using UnityEngine;

public class CutsceneTrigger : MonoBehaviour
{
    [SerializeField] private CutsceneController cutscene;
    [SerializeField] private bool playOnce = true;

    private bool played;

    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player"))
            return;

        if (playOnce && played)
            return;

        played = true;

        if (cutscene != null)
            cutscene.Play();
    }
}