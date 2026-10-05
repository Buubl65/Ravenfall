using UnityEngine;

[System.Serializable]
public class SoundCue
{
    [SerializeField] private AudioClip clip;
    [SerializeField] private float minVolume = 1f;
    [SerializeField] private float maxVolume = 1f;
    [SerializeField] private float minPitch = 1f;
    [SerializeField] private float maxPitch = 1f;

    public AudioClip GetClip(out float volume, out float pitch)
    {
        volume = Random.Range(minVolume, maxVolume);
        pitch = Random.Range(minPitch, maxPitch);
        return clip;
    }
}