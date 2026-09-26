using UnityEngine;
using System;

public abstract class DoorBase : MonoBehaviour, IInteractable
{
    [SerializeField] private DoorAnimation doorAnimation;
    protected Transform exitPoint;
    public event Action OnDoorOpened;
    public event Action OnDoorLocked;

    protected IInteractor interactor;

    public abstract void Interact(IInteractor interactor);

    public abstract bool IsLocked();

    protected void OpenDoor()
    {
        doorAnimation.Open();

        OnDoorOpened?.Invoke();
    }

    protected void LockDoor()
    {
        OnDoorLocked?.Invoke();
    }

    public string GetInteractionText()
    {
        if (IsLocked())
        {
            return "Двері замкнені.";
        }
        else
        {
            return "Відкрити двері.";
        }
    }

    protected void TeleportInteractor(Transform exitPoint)
    {
        if (interactor != null && exitPoint != null)
        {
            interactor.transform.position = exitPoint.position;
        }
    }

}
