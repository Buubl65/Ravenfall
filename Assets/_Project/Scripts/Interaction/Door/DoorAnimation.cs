using System.Collections;
using UnityEngine;

public class DoorAnimation : MonoBehaviour
{
    public AudioClip Sound;

    [SerializeField, Min(0.1f)] private float timeout = 15f;
    private bool finished;

    public IEnumerator Play()
    {
        finished = false;
        Animator animator = GetComponentInChildren<Animator>(true);
        AnimatorUpdateMode previousMode = animator ? animator.updateMode : default;
        if (animator) animator.updateMode = AnimatorUpdateMode.UnscaledTime;
        try
        {
            float elapsed = 0f;
            while (!finished && elapsed < timeout)
            {
                elapsed += Time.unscaledDeltaTime;
                yield return null;
            }
            if (!finished) Debug.LogWarning("Door animation timed out: check finish event.", this);
        }
        finally
        {
            if (animator) animator.updateMode = previousMode;
        }
    }

    public void AnimEvent_Finish()
    {
        finished = true;
    }
}