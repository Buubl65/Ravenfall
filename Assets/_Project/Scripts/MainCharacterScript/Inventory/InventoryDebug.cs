using UnityEngine;

public class InventoryDebug : MonoBehaviour
{
    [SerializeField] private ItemData testItem;

    private InventoryHolder inventoryHolder;

    private void Awake()
    {
        inventoryHolder = GetComponent<InventoryHolder>();
        inventoryHolder.Initialize();
    }

    private void Start()
    {
        TestInventory();
    }

    private void TestInventory()
    {
        Inventory inventory = inventoryHolder.Inventory;

        Debug.Log("=== INVENTORY TEST ===");

        inventory.AddItem(testItem);

        bool hasItem = inventory.HasItem(testItem);

        Debug.Log($"Є предмет в інвентарі: {hasItem}");

        //bool removed = inventory.RemoveItem(testItem);

        //Debug.Log($"Предмет видалено: {removed}");

        //hasItem = inventory.HasItem(testItem);

        //Debug.Log($"Є предмет після видалення: {hasItem}");
    }
}