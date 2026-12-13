using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

/// Універсальна зона-тригер: коли гравець заходить/виходить, спрацьовують UnityEvent-и з інспектора.
/// Наприклад: зміна треку, увімкнення об'єкта, запуск анімації.
[RequireComponent(typeof(BoxCollider))]
public class TriggerZone : MonoBehaviour
{
    public UnityEvent OnPlayerEnter;
    public UnityEvent OnPlayerExit;

    [Tooltip("Якщо true - OnPlayerEnter і OnPlayerExit спрацюють лише один раз за сесію")]
    [SerializeField] private bool m_TriggerOnce = false;

    private readonly HashSet<Collider> occupants = new();
    private bool m_Entered;
    private bool m_Exited;

    internal bool Used => m_TriggerOnce && m_Entered;
    internal void RestoreUsed() => m_Entered = m_Exited = true;

    // --------------------------------------------------------------------

    private void Reset()
    {
        GetComponent<BoxCollider>().isTrigger = true;
    }

    // --------------------------------------------------------------------

    private void OnTriggerEnter(Collider other)
    {
        if (!IsPlayer(other) || !occupants.Add(other) || occupants.Count != 1 || (m_TriggerOnce && m_Entered))
            return;

        m_Entered = true;
        OnPlayerEnter?.Invoke();
    }

    // --------------------------------------------------------------------

    private void OnTriggerExit(Collider other)
    {
        if (!occupants.Remove(other) || occupants.Count != 0 || (m_TriggerOnce && m_Exited))
            return;

        m_Exited = true;
        OnPlayerExit?.Invoke();
    }

    // --------------------------------------------------------------------

    private void OnDisable()
    {
        bool occupied = occupants.Count > 0;
        occupants.Clear();
        if (occupied && (!m_TriggerOnce || !m_Exited))
        {
            m_Exited = true;
            OnPlayerExit?.Invoke();
        }
    }

    private static bool IsPlayer(Collider other)
    {
        return other.GetComponentInParent<PlayerInteractor>() != null;
    }

    // --------------------------------------------------------------------

    private void OnDrawGizmos()
    {
        if (TryGetComponent<BoxCollider>(out BoxCollider box))
        {
            Gizmos.color = new Color(1f, 0.8f, 0f, 0.35f);
            Gizmos.matrix = transform.localToWorldMatrix;
            Gizmos.DrawCube(box.center, box.size);
            Gizmos.matrix = Matrix4x4.identity;
        }
    }
}
