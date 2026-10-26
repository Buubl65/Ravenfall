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

    private void OnEnable()
    {
        inventoryHolder.Inventory.OnChanged += ShowInventory;
    }

    private void OnDisable()
    {
        inventoryHolder.Inventory.OnChanged -= ShowInventory;
    }

    private void TestInventory()
    {
        Inventory inventory = inventoryHolder.Inventory;

        inventory.AddItem(testItem, 2);
    }

    private void ShowInventory()
    {
        Inventory inventory = inventoryHolder.Inventory;

        Debug.Log("=== INVENTORY ===");

        if (inventory.Items.Count == 0)
        {
            Debug.Log("Инвентарь пуст.");
            return;
        }

        foreach (var item in inventory.Items)
        {
            Debug.Log($"Предмет: {item.Key.ItemName} | Количество: {item.Value}");
        }
    }
}
