using UnityEngine;

public class InventoryHolder : MonoBehaviour
{
    [SerializeField] private bool keepPlayerDocumentsBetweenScenes;

    private Inventory _inventory;
    private DocumentLog _documentLog;

    // Access is safe regardless of Awake ordering between components.
    public Inventory Inventory => _inventory ??= CompareTag("Player")
        ? GameSession.Items : new Inventory();
    public DocumentLog DocumentLog => keepPlayerDocumentsBetweenScenes
        ? GameSession.Documents
        : _documentLog ??= new DocumentLog();

    private void Awake()
    {
        Initialize();
    }

    public void Initialize()
    {
        _ = Inventory;
    }
}
