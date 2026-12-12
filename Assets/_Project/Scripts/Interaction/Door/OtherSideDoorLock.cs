
public class OtherSideDoorLock : DoorLockBase
{
    public override bool TryUnlock(IInteractor interactor)
    {
        if (IsLocked)
            PlayLockedSound();
        return !IsLocked;
    }

    public override bool TryUnlockFromExit(IInteractor interactor)
    {
        if (IsLocked)
            Unlock();
        return true;
    }
}
