/// Minimal read capability used by locks and item requirements.
public interface IInventoryReader
{
    bool HasItem(ItemData item, int quantity = 1);
}

public interface IItemInventory : IInventoryReader
{
    bool TryAddItem(ItemData item, int quantity = 1);
    void AddItem(ItemData item, int quantity = 1);
    bool RemoveItem(ItemData item, int quantity = 1);
}
