using UnityEngine;

public class DoorLock : DoorBase
{
    [SerializeField] private ItemData requiredKey;
    private readonly KeyChecker keyChecker;

    private bool opened;

    public override void Interact(IInteractor interactor)
    {
        this.interactor = interactor;

        if (opened)
        {
            TeleportInteractor(exitPoint);
            return;
        }

        if (!keyChecker.HasKey(interactor.Inventory, requiredKey))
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