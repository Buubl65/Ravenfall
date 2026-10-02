using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DoorTransitionController : MonoBehaviour
{
    public static DoorTransitionController Instance { get; private set; }

    [SerializeField] private bool pauseGame = true;

    private AudioSource audioSource;
    private readonly Dictionary<DoorAnimation, DoorAnimation> animationInstances = new();

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        audioSource = GetComponent<AudioSource>();
    }

    public void Trigger(DoorBase door, Func<IEnumerator> transitionRoutine)
    {
        StartCoroutine(TransitionCoroutine(door, transitionRoutine));
    }

    private IEnumerator TransitionCoroutine(DoorBase door, Func<IEnumerator> transitionRoutine)
    {
        if (pauseGame)
            Time.timeScale = 0f;

        if (door.Animation)
        {
            DoorAnimation animInstance = GetAnimationInstance(door.Animation);
            animInstance.gameObject.SetActive(true);
            Coroutine animRoutine = StartCoroutine(animInstance.Play());

            if (animInstance.Sound && audioSource)
                audioSource.PlayOneShot(animInstance.Sound);

            yield return animRoutine;

            if (transitionRoutine != null)
                yield return StartCoroutine(transitionRoutine());

            animInstance.gameObject.SetActive(false);
        }
        else if (transitionRoutine != null)
        {
            yield return StartCoroutine(transitionRoutine());
        }

        if (pauseGame)
            Time.timeScale = 1f;
    }

    private DoorAnimation GetAnimationInstance(DoorAnimation prefabOrInstance)
    {
        if (prefabOrInstance.gameObject.scene.IsValid())
            return prefabOrInstance; 

        if (!animationInstances.TryGetValue(prefabOrInstance, out DoorAnimation instance))
        {
            GameObject go = Instantiate(prefabOrInstance.gameObject);
            instance = go.GetComponentInChildren<DoorAnimation>();
            animationInstances.Add(prefabOrInstance, instance);
        }

        return instance;
    }
}