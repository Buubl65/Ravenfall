public class KeyChecker
{
    public bool HasKey(IInventoryReader inventory, ItemData key)
    {
        if (inventory == null)
            return false;

        if (key == null)
            return false;

        return inventory.HasItem(key);
    }
}