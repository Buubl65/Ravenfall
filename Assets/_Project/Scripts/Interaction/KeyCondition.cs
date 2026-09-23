using UnityEngine;

public class KeyCondition : IDoorCondition
{
    private readonly ItemData requiredKey;

    public KeyCondition(ItemData requiredKey)
    {   
        this.requiredKey = requiredKey;
    }

    public bool CanOpen(PlayerInteractor interactor)
    {
        return interactor != null &&
               requiredKey != null &&
               interactor.Inventory != null &&
               interactor.Inventory.HasItem(requiredKey);
    }

    public string GetFailMessage()
    {
        return $"Потрібен: {requiredKey.ItemName}";
    }
}
