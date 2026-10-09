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
    public static event Action<ItemData> ItemPickedUp;

    private bool taken = false;

    private void Awake()
    {
        Debug.Assert(itemData, $"PickupItem {name} потребує призначеного ItemData", gameObject);
    }

    public string GetInteractionText()
    {
        return itemData ? $"Взяти: {itemData.name}" : "Взяти";
    }

    public void Interact(IInteractor interactor)
    {
        if (taken || itemData == null || interactor?.Inventory == null)
            return;

        taken = true;

        interactor.Inventory.AddItem(itemData, amount);
        Debug.Log($"Підібрано: {itemData.name} x{amount}");

        if (pickupSound)
            AudioSource.PlayClipAtPoint(pickupSound, transform.position);

        OnItemPickedUp?.Invoke(itemData);
        ItemPickedUp?.Invoke(itemData);
        gameObject.SetActive(false);
    }
}
