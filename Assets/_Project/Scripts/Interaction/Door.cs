using UnityEngine;

public abstract class Door : MonoBehaviour, IInteractable
{
    [SerializeField] protected string openText = "Відкрити";

    public abstract void Interact();

    public abstract string GetInteractionText();
}