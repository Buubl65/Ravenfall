using UnityEngine;

public class Door : MonoBehaviour, IInteractable
{
    public void Interact()
    {
        Debug.Log("Двері відкриті");
    }

    public string GetInteractionText()
    {
        return "Відкрити";
    }
}