public class KeyChecker
{
    public bool HasKey(Inventory inventory, ItemData key)
    {
        if (inventory == null)
            return false;

        if (key == null)
            return false;

        return inventory.HasItem(key);
    }
}