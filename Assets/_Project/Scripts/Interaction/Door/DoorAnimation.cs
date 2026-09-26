using System.Collections;
using UnityEngine;

public class DoorAnimation : MonoBehaviour
{
    public AudioClip Sound;

    private bool finished;

    public IEnumerator Play()
    {
        finished = false;
        while (!finished)
            yield return null;
    }

    public void AnimEvent_Finish()
    {
        finished = true;
    }
}