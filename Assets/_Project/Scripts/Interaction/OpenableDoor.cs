using UnityEngine;

public class OpenableDoor : Door
{
    public override void Interact()
    {
        Debug.Log("Двері відкриті");

    }

    public override string GetInteractionText()
    {
        return "Відкрити";
    }
}