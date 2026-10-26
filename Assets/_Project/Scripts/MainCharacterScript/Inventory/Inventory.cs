using System.Collections.Generic;
using System;

public class Inventory : IItemInventory
{
    private readonly Dictionary<ItemData, int> _items = new();

    public IReadOnlyDictionary<ItemData, int> Items => _items;

    public event Action OnItemAdded;
    public event Action OnChanged;

    public void AddItem(ItemData item, int quantity = 1)
    {
        if (item == null || quantity <= 0)
            return;

        _items.TryGetValue(item, out int current);
        // Reject overflow before mutating the inventory.
        if (current > int.MaxValue - quantity)
            throw new OverflowException("Inventory quantity exceeds Int32.MaxValue.");
        _items[item] = current + quantity;

        OnItemAdded?.Invoke();
        OnChanged?.Invoke();
    }

    public bool HasItem(ItemData item, int quantity = 1)
    {
        return item != null &&
               quantity > 0 &&
               _items.TryGetValue(item, out int currentQuantity) &&
               currentQuantity >= quantity;
    }

    public bool RemoveItem(ItemData item, int quantity = 1)
    {
        if (!HasItem(item, quantity))
            return false;

        int remaining = _items[item] - quantity;

        if (remaining == 0)
            _items.Remove(item);
        else
            _items[item] = remaining;

        OnChanged?.Invoke();
        return true;
    }
}
