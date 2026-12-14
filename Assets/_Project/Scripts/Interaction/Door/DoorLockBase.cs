using System;
using UnityEngine;

public abstract class DoorLockBase : MonoBehaviour
{
    [SerializeField] private bool locked = true;
    [SerializeField] protected AudioClip lockedSound;
    [SerializeField] protected AudioClip unlockedSound;

    private AudioSource audioSource;

    public bool IsLocked
    {
        get => locked;
        protected set => locked = value;
    }

    public event Action OnUnlock;

    protected virtual void Awake()
    {
        audioSource = GetComponent<AudioSource>();
    }

    public void SetLocked(bool value) => IsLocked = value;

    public virtual bool TryUnlock(IInteractor interactor)
    {
        PlayLockedSound();
        return !IsLocked;
    }

    public virtual bool TryUnlockFromExit(IInteractor interactor)
    {
        return !IsLocked;
    }

    protected void Unlock()
    {
        IsLocked = false;

        if (unlockedSound && audioSource)
            audioSource.PlayOneShot(unlockedSound);

        OnUnlock?.Invoke();
    }

    protected void PlayLockedSound()
    {
        if (lockedSound && audioSource)
            audioSource.PlayOneShot(lockedSound);
    }
}