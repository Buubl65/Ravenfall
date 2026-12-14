using System.Collections.Generic;
using UnityEngine;

/// Базовий клас для кастомного вибору SoundCue (наприклад залежно від поверхні під ногами).
public abstract class SFXSelector : ScriptableObject
{
    [SerializeField] private SFXSelector prototype;

    public virtual SoundCue Select(SoundEffectPlayer player)
    {
        return prototype ? prototype.Select(player) : null;
    }
}

[System.Serializable]
public class SFXEntry
{
    public string Identifier;
    public SFXSelector Selector;
    public SoundCue[] Cues;
}

/// Програє звукові ефекти по Animation Event (наприклад подія "Footstep" на кадрі анімації).
public class SoundEffectPlayer : MonoBehaviour
{
    [SerializeField] private AudioSource source;
    [SerializeField] private List<SFXEntry> soundEffects;

    private void Awake()
    {
        Debug.Assert(source, "AudioSource на SoundEffectPlayer не призначено", gameObject);
    }

    // Викликається з Animation Event: Function = PlaySFX, String = ідентифікатор (наприклад "Footstep")
    public void PlaySFX(AnimationEvent evt)
    {
        if (evt == null || !source || soundEffects == null || evt.animatorClipInfo.weight <= 0.5f)
            return;

        PlayById(evt.stringParameter);
    }

    public void PlayById(string identifier)
    {
        if (!source || soundEffects == null) return;
        foreach (var sfx in soundEffects)
        {
            if (sfx == null || sfx.Identifier != identifier)
                continue;

            if (!sfx.Selector && (sfx.Cues == null || sfx.Cues.Length == 0)) continue;
            SoundCue cue = sfx.Selector
                ? sfx.Selector.Select(this)
                : sfx.Cues[Random.Range(0, sfx.Cues.Length)];

            if (cue == null)
                continue;

            AudioClip clip = cue.GetClip(out float volume, out float pitch);
            if (!clip) continue;
            source.pitch = pitch;
            source.PlayOneShot(clip, volume);
        }
    }
}
