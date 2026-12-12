using UnityEngine;

[RequireComponent(typeof(InventoryHolder))]
public sealed class PlayerInteractor : MonoBehaviour, IInteractor, IDocumentCollector
{
    private InventoryHolder _inventoryHolder;

    public Inventory Inventory => _inventoryHolder.Inventory;
    IItemInventory IInteractor.Inventory => Inventory;
    public DocumentLog DocumentLog => _inventoryHolder.DocumentLog;

    private void Awake()
    {
        _inventoryHolder = GetComponent<InventoryHolder>();
    }
}