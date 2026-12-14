using UnityEngine;

public class DocumentPickup : MonoBehaviour, IInteractable
{
    [SerializeField] private DocumentData m_Document;
    [SerializeField] private UIDocument m_UIDocument;
    [SerializeField] private InventoryHolder m_InventoryHolder;
    [SerializeField] private bool m_DestroyOnPickup = true;

    private bool m_Taken;

    private void Start()
    {
        if (!GameSession.Documents.HasDocument(m_Document)) return;
        m_Taken = true;
        if (m_DestroyOnPickup) gameObject.SetActive(false);
    }

    public void Interact(IInteractor interactor)
    {
        if (m_Taken || m_Document == null)
            return;

        // Prefer the actor's capability; retain the serialized legacy fallback.
        DocumentLog log = (interactor as IDocumentCollector)?.DocumentLog;
        if (log == null && m_InventoryHolder) log = m_InventoryHolder.DocumentLog;
        if (log == null) return;
        m_Taken = true;
        log.AddDocument(m_Document);
        if (m_UIDocument) m_UIDocument.Show(m_Document, log);

        if (m_DestroyOnPickup)
            Destroy(gameObject);
    }

    public string GetInteractionText()
    {
        return m_Document != null ? $"Pick up {m_Document.name}" : "Pick up document";
    }
}
