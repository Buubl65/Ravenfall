using UnityEngine;

public interface IInteractable
{
    void Interact(IInteractor interactor);
    string GetInteractionText();
}
