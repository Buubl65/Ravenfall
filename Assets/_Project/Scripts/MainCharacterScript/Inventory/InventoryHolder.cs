using UnityEngine;

public class InventoryHolder : MonoBehaviour
{
    private Inventory _inventory;
    private DocumentLog _documentLog;

    // Access is safe regardless of Awake ordering between components.
    public Inventory Inventory => _inventory ??= new Inventory();
    public DocumentLog DocumentLog => _documentLog ??= new DocumentLog();

    private void Awake()
    {
        Initialize();
    }

    public void Initialize()
    {
        if (_inventory == null)
            _inventory = new Inventory();

        if (_documentLog == null)
            _documentLog = new DocumentLog();
    }
}
