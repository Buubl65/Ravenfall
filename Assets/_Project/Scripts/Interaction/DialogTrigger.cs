using Unity.AppUI.UI;
using UnityEngine;

/// Зона-тригер: коли гравець заходить, відкривається діалог.
[RequireComponent(typeof(BoxCollider))]
public class DialogTrigger : MonoBehaviour
{
    [SerializeField] private DialogData m_Dialog;
    [Tooltip("Якщо true - діалог показується лише один раз за сесію")]
    [SerializeField] private bool m_TriggerOnce = true;

    private bool m_Triggered;

    // --------------------------------------------------------------------

    private void Reset()
    {
        GetComponent<BoxCollider>().isTrigger = true;
    }

    // --------------------------------------------------------------------

    private void OnTriggerEnter(Collider other)
    {
        if (m_Triggered && m_TriggerOnce)
            return;

        if (other.GetComponentInParent<PlayerInteractor>() == null)
            return;

        if (UIDialog.Instance == null)
        {
            Debug.LogError("DialogTrigger: UIDialog не знайдено (його немає на сцені)", this);
            return;
        }

        m_Triggered = true;
        UIDialog.Instance.Show(m_Dialog);
    }

    // --------------------------------------------------------------------

    private void OnDrawGizmos()
    {
        if (TryGetComponent<BoxCollider>(out BoxCollider box))
        {
            Gizmos.color = new Color(0f, 0.8f, 1f, 0.35f);
            Gizmos.matrix = transform.localToWorldMatrix;
            Gizmos.DrawCube(box.center, box.size);
            Gizmos.matrix = Matrix4x4.identity;
        }
    }
}