using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DoorTransitionController : MonoBehaviour
{
    public static DoorTransitionController Instance { get; private set; }

    [SerializeField] private bool pauseGame = true;

    public bool IsTransitioning { get; private set; }
    private DoorAnimation activeAnimation;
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
        if (IsTransitioning || !door || !isActiveAndEnabled) return;
        IsTransitioning = true;
        StartCoroutine(TransitionCoroutine(door, transitionRoutine));
    }

    private IEnumerator TransitionCoroutine(DoorBase door, Func<IEnumerator> transitionRoutine)
    {
        if (pauseGame)
            GamePause.Acquire(this);

        try
        {
            if (door.Animation)
            {
                DoorAnimation animInstance = GetAnimationInstance(door.Animation);
                activeAnimation = animInstance;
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

        }
        finally
        {
            Cleanup();
        }
    }

    private void Cleanup()
    {
        if (activeAnimation) activeAnimation.gameObject.SetActive(false);
        activeAnimation = null;
        GamePause.Release(this);
        IsTransitioning = false;
    }
    private void OnDisable() { StopAllCoroutines(); Cleanup(); }
    private void OnDestroy()
    {
        if (Instance == this) Instance = null;
        foreach (var entry in animationInstances)
            if (entry.Value) Destroy(entry.Value.gameObject);
        animationInstances.Clear();
    }

    private DoorAnimation GetAnimationInstance(DoorAnimation prefabOrInstance)
    {
        if (prefabOrInstance.gameObject.scene.IsValid())
            return prefabOrInstance; 

        if (!animationInstances.TryGetValue(prefabOrInstance, out DoorAnimation instance) || !instance)
        {
            GameObject go = Instantiate(prefabOrInstance.gameObject);
            instance = go.GetComponentInChildren<DoorAnimation>();
            animationInstances[prefabOrInstance] = instance;
        }

        return instance;
    }
}