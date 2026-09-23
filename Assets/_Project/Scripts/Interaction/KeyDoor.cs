using UnityEngine;

public class KeyDoor : Door
{
    [SerializeField] private ItemData requiredKey;

    private void Awake()
    {
        if (requiredKey == null)
        {
            Debug.LogError($"Для {name} не призначено ключ", this);
        }

        SetCondition(new KeyCondition(requiredKey));
    }
}