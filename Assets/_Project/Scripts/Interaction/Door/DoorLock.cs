using UnityEngine;

public class DoorLock : DoorBase
{
    [SerializeField] private ItemData requiredKey;
    private KeyChecker keyChecker;

    private bool opened;

    public override void Interact(IInteractor interactor)
    {
        this.interactor = interactor;

        if (opened)
        {
            TeleportInteractor(exitPoint);
            return;
        }

        if (!keyChecker.HasKey(interactor, requiredKey))
        {
            LockDoor();
            return;
        }

        OpenDoor();

        opened = true;

        interactor.Inventory.RemoveItem(requiredKey);
    }

    public override bool IsLocked()
    {
        return !opened;
    }
}