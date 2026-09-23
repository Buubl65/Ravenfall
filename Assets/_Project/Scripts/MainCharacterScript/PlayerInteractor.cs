using UnityEngine;

public class PlayerInteractor : MonoBehaviour
{
    private InventoryHolder inventoryHolder;

    private void Awake()
    {
        inventoryHolder = GetComponent<InventoryHolder>();
    }

    public Inventory Inventory => inventoryHolder.Inventory;
}