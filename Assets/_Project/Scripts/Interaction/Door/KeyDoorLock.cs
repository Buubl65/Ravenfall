using UnityEngine;

public class KeyDoorLock : DoorLockBase
{
    [SerializeField] private ItemData requiredKey;
    [SerializeField] private bool consumesItem = true;
    [SerializeField] private bool useKeyBothSides = true;

    private readonly KeyChecker keyChecker = new();
    internal ItemData SharedKey => useKeyBothSides ? requiredKey : null;

    protected override void Awake()
    {
        base.Awake();
        Debug.Assert(requiredKey, "KeyDoorLock потребує призначеного ключа", gameObject);
    }

    public override bool TryUnlock(IInteractor interactor)
    {
        if (!IsLocked)
            return true;

        if (interactor == null || !keyChecker.HasKey(interactor.Inventory, requiredKey))
        {
            PlayLockedSound();
            return false;
        }

        if (consumesItem)
            interactor.Inventory.RemoveItem(requiredKey);

        Unlock();
        TryUnlockPartner();
        return true;
    }

    public override bool TryUnlockFromExit(IInteractor interactor)
    {
        if (!useKeyBothSides)
        {
            PlayLockedSound();
            return false;
        }

        return TryUnlock(interactor);
    }

    private void TryUnlockPartner()
    {
        if (!useKeyBothSides)
            return;

        SceneDoor sceneDoor = GetComponent<SceneDoor>();
        if (sceneDoor == null || sceneDoor.Exit == null)
            return;

        KeyDoorLock partnerLock = sceneDoor.Exit.GetComponent<KeyDoorLock>();
        if (partnerLock && partnerLock.IsLocked && partnerLock.requiredKey == requiredKey)
            partnerLock.Unlock();
    }
}
