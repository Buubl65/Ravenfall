
public class OtherSideDoorLock : DoorLockBase
{
    public override bool TryUnlock(IInteractor interactor)
    {
        PlayLockedSound();
        return false; 
    }

    public override bool TryUnlockFromExit(IInteractor interactor)
    {
        Unlock();
        return true;
    }
}