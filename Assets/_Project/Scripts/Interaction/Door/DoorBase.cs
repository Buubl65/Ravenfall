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
        return "Відкрити двері";
    }

    protected void TeleportInteractor(Transform target) => TeleportInteractor(interactor, target);

    protected static void TeleportInteractor(IInteractor interactor, Transform target)
    {
        if (interactor == null || target == null || (interactor is UnityEngine.Object unityActor && !unityActor)) return;
        Transform actor = interactor.transform;
        if (!actor) return;
        // CharacterController must be disabled while changing the transform.
        CharacterController controller = actor.GetComponent<CharacterController>();
        bool wasEnabled = controller && controller.enabled;
        if (wasEnabled) controller.enabled = false;
        actor.SetPositionAndRotation(target.position, target.rotation);
        if (wasEnabled) controller.enabled = true;
    }
}
