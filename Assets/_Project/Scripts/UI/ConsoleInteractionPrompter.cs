using UnityEngine;

public class ConsoleInteractionPrompter : MonoBehaviour, IInteractionPrompter
{
    public void Show(string text)
    {
        Debug.Log($"Можна взаємодіяти: {text}");
    }

    public void Hide()
    {
        Debug.Log("Об'єкт для взаємодії відсутній.");
    }
}