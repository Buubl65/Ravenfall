using System.Collections;
using UnityEngine;

public class SceneDoor : DoorBase
{
    [SerializeField] private SceneDoor exit;
    public SceneDoor Exit => exit;

    private DoorLockBase doorLock;

    private void Awake()
    {
        doorLock = GetComponent<DoorLockBase>();
    }

    public override bool IsLocked()
    {
        bool ownLocked = doorLock && doorLock.IsLocked;
        bool exitLocked = exit && exit.doorLock && exit.doorLock.IsLocked;
        return ownLocked || exitLocked;
    }

    public override void Interact(IInteractor interactor)
    {
        if (interactor == null || !DoorTransitionController.Instance ||
            DoorTransitionController.Instance.IsTransitioning ||
            (CrossSceneController.Instance && CrossSceneController.Instance.IsTransitioning)) return;
        this.interactor = interactor;

        if (doorLock && doorLock.IsLocked && !doorLock.TryUnlock(interactor))
        {
            LockDoor();
            return;
        }

        if (exit && exit.doorLock && exit.doorLock.IsLocked && !exit.doorLock.TryUnlockFromExit(interactor))
        {
            LockDoor();
            return;
        }

        OpenDoor();

        if (exit != null)
            DoorTransitionController.Instance.Trigger(this, TeleportRoutine);
    }

    private IEnumerator TeleportRoutine()
    {
        TeleportInteractor(exit.ExitPoint);
        yield return null;
    }
}
