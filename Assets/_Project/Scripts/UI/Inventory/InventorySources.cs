using System;
using UnityEngine;

public interface IMenuInputReceiver
{
    void Navigate(Vector2 direction);
    void Confirm();
    void Cancel();
}

// Implement on a player component when a gameplay system exposes these values.
public interface IInventoryHealthSource
{
    float HealthFraction { get; }
    event Action HealthChanged;
}

public interface IInventoryEquipmentSource
{
    ItemData EquippedItem { get; }
    // Melee weapons have no ammunition count.
    int? AvailableAmmo { get; }
    event Action EquipmentChanged;
}
