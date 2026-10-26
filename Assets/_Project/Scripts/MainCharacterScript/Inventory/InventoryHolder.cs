using UnityEngine;

public class InventoryHolder : MonoBehaviour
{
    private Inventory _inventory;
    private DocumentLog _documentLog;

    public Inventory Inventory => _inventory;
    public DocumentLog DocumentLog => _documentLog;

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