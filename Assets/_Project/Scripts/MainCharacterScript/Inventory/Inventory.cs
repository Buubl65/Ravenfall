using System.Collections.Generic;
using System;

public class Inventory
{
    private readonly Dictionary<ItemData, int> _items = new();

    public IReadOnlyDictionary<ItemData, int> Items => _items;

    public event Action OnItemAdded;

    public void AddItem(ItemData item, int quantity = 1)
    {
        if (item == null || quantity <= 0)
            return;

        if (_items.ContainsKey(item))
            _items[item] += quantity;
        else
            _items[item] = quantity;

        OnItemAdded?.Invoke();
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
        if (!_items.ContainsKey(item))
            return false;

        _items[item] -= quantity;

        if (_items[item] <= 0)
            _items.Remove(item);

        return true;
    }
}