using System;
using UnityEngine;
using UnityEngine.Events;

[Serializable]
public class InteractorUnityEvent : UnityEvent<IInteractor> { }

/// Універсальний компонент для простих об'єктів взаємодії (важіль, кнопка, записка тощо),
/// які не потребують окремого скрипта - вся логіка налаштовується подіями в інспекторі.
public class InteractableObject : MonoBehaviour, IInteractable
{
    [SerializeField] private string interactionText = "Взаємодіяти";
    [SerializeField] private bool interactableOnce = false;

    public InteractorUnityEvent OnInteract;

    private bool used;

    public string GetInteractionText()
    {
        return interactionText;
    }

    public void Interact(IInteractor interactor)
    {
        if (interactableOnce && used)
            return;

        used = true;
        OnInteract?.Invoke(interactor);
    }

    public void SetInteractable(bool active)
    {
        gameObject.SetActive(active);
    }

    private void OnDrawGizmosSelected()
    {
        if (TryGetComponent<BoxCollider>(out BoxCollider collider))
        {
            Gizmos.color = new Color(0f, 1f, 0f, 0.5f);
            Gizmos.matrix = transform.localToWorldMatrix;
            Gizmos.DrawCube(collider.center, collider.size);
            Gizmos.matrix = Matrix4x4.identity;
        }
    }
}