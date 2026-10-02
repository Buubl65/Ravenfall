using UnityEngine;

public class InventoryHolder : MonoBehaviour
{
    private Inventory _inventory;

    public Inventory Inventory => _inventory;

    private void Awake()
    {
        Initialize();
    }

    public void Initialize()
    {
        if (_inventory == null)
            _inventory = new Inventory();
    }
}
