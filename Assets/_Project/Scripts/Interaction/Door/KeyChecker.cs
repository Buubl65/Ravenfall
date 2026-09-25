public class KeyChecker
{
    public bool HasKey(IInteractor interactor, ItemData key)
    {
        if (interactor == null)
            return false;

        if (key == null)
            return false;

        if (interactor.Inventory == null)
            return false;

        return interactor.Inventory.HasItem(key);
    }
}