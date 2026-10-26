using UnityEngine;

public class DocumentPickup : MonoBehaviour, IInteractable
{
    [SerializeField] private DocumentData m_Document;
    [SerializeField] private UIDocument m_UIDocument;
    [SerializeField] private InventoryHolder m_InventoryHolder;
    [SerializeField] private bool m_DestroyOnPickup = true;

    private bool m_Taken;

    public void Interact(IInteractor interactor)
    {
        if (m_Taken || m_Document == null)
            return;

        m_Taken = true;

        m_InventoryHolder.DocumentLog.AddDocument(m_Document);
        m_UIDocument.Show(m_Document);

        if (m_DestroyOnPickup)
            Destroy(gameObject);
    }

    public string GetInteractionText()
    {
        return m_Document != null ? $"Pick up {m_Document.name}" : "Pick up document";
    }
}