using System.Collections;
using UnityEngine;

public enum KeypadKey { Zero, One, Two, Three, Four, Five, Six, Seven, Eight, Nine, Clear, Enter }

[RequireComponent(typeof(Collider))]
public sealed class KeypadButton : MonoBehaviour
{
    [SerializeField] private KeypadKey key;
    [SerializeField] private Transform cap;
    [SerializeField] private Vector3 pressOffset = new(0, 0, 0.012f);
    [SerializeField, Min(0.01f)] private float pressDuration = 0.12f;
    [SerializeField] private string soundId = "Key";
    private Vector3 rest;
    private SoundEffectPlayer sound;

    public KeypadKey Key => key;
    private void Awake()
    {
        if (!cap) cap = transform;
        rest = cap.localPosition;
        sound = GetComponentInParent<SoundEffectPlayer>();
    }

    public void Press()
    {
        StopAllCoroutines();
        StartCoroutine(MoveCap());
        if (sound) sound.PlayById(soundId);
    }

    private IEnumerator MoveCap()
    {
        cap.localPosition = rest + pressOffset;
        for (float t = 0; t < pressDuration; t += Time.unscaledDeltaTime)
        {
            cap.localPosition = Vector3.Lerp(rest + pressOffset, rest, t / pressDuration);
            yield return null;
        }
        cap.localPosition = rest;
    }

    private void OnDisable()
    {
        StopAllCoroutines();
        if (cap) cap.localPosition = rest;
    }
}
