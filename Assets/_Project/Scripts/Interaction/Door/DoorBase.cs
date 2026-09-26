using System;
using UnityEngine;

public abstract class DoorBase : MonoBehaviour, IInteractable
{
    [SerializeField] protected Transform exitPoint;
    [SerializeField] private DoorAnimation animation;

    public Transform ExitPoint => exitPoint;
    public DoorAnimation Animation => animation;

    public event Action OnDoorOpened;
    public event Action OnDoorLocked;

    protected IInteractor interactor;

    public abstract void Interact(IInteractor interactor);

    public abstract bool IsLocked();

    protected virtual void OpenDoor()
    {
        Debug.Log("Двері відкриті.");
        OnDoorOpened?.Invoke();
    }

    protected virtual void LockDoor()
    {
        Debug.Log("Двері замкнені.");
        OnDoorLocked?.Invoke();
    }

    public string GetInteractionText()
    {
        return IsLocked() ? "Двері замкнені." : "Відкрити двері.";
    }

    protected void TeleportInteractor(Transform target)
    {
        if (interactor != null && target != null)
            interactor.transform.position = target.position;
    }
}