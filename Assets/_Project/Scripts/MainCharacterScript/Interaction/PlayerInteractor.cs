using UnityEngine;

[RequireComponent(typeof(InventoryHolder))]
public sealed class PlayerInteractor : MonoBehaviour, IInteractor
{
    private InventoryHolder _inventoryHolder;

    public Inventory Inventory => _inventoryHolder.Inventory;

    private void Awake()
    {
        _inventoryHolder = GetComponent<InventoryHolder>();
    }
}