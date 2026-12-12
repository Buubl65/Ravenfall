using UnityEngine;

public class InventoryHolder : MonoBehaviour
{
    [SerializeField] private bool keepPlayerDocumentsBetweenScenes;
    private static DocumentLog playerSessionDocuments;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void StartSession() => playerSessionDocuments = new DocumentLog();

    private Inventory _inventory;
    private DocumentLog _documentLog;

    // Access is safe regardless of Awake ordering between components.
    public Inventory Inventory => _inventory ??= new Inventory();
    public DocumentLog DocumentLog => keepPlayerDocumentsBetweenScenes
        ? playerSessionDocuments ??= new DocumentLog()
        : _documentLog ??= new DocumentLog();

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
