using UnityEngine;
using System;

public class PickupItem : MonoBehaviour, IInteractable
{
    [SerializeField] private ItemData itemData;
    [SerializeField, Min(1)] private int amount = 1;
    [SerializeField] private AudioClip pickupSound;

    public ItemData ItemData => itemData;
    public int Amount => amount;

    public event Action<ItemData> OnItemPickedUp;
    [SerializeField] private UnityEngine.Events.UnityEvent onPickedUp = new();
    public static event Action<ItemData> ItemPickedUp;

    private bool taken = false;
    public bool IsTaken => taken;

    internal void RestoreTaken()
    {
        taken = true;
        gameObject.SetActive(false);
    }

    private void Awake()
    {
        Debug.Assert(itemData, $"PickupItem {name} потребує призначеного ItemData", gameObject);
    }

    public string GetInteractionText()
    {
        return "Взяти";
    }

    public void Interact(IInteractor interactor)
    {
        TryCollect(interactor);
    }

    public bool TryCollect(IInteractor interactor)
    {
        if (taken || itemData == null || interactor?.Inventory == null)
            return false;

        // Inventory observers can trigger another interaction synchronously.
        taken = true;
        if (!interactor.Inventory.TryAddItem(itemData, amount))
        {
            taken = false;
            return false;
        }
        gameObject.SetActive(false);
        Debug.Log($"Підібрано: {itemData.name} x{amount}");

        if (pickupSound)
            AudioSource.PlayClipAtPoint(pickupSound, transform.position);

        OnItemPickedUp?.Invoke(itemData);
        ItemPickedUp?.Invoke(itemData);
        onPickedUp?.Invoke();
        return true;
    }
}
