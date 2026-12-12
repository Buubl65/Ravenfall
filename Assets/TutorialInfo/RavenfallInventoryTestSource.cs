using System;
using UnityEngine;

public sealed class RavenfallInventoryTestSource : MonoBehaviour, IInventoryHealthSource, IInventoryEquipmentSource
{
    public event Action HealthChanged;
    public event Action EquipmentChanged;
    public float HealthFraction { get; private set; } = 1;
    public ItemData EquippedItem { get; private set; }
    public int? AvailableAmmo { get; private set; }
    public void SetHealth(float value) { HealthFraction = value; HealthChanged?.Invoke(); }
    public void SetEquipment(ItemData item, int? ammo) { EquippedItem = item; AvailableAmmo = ammo; EquipmentChanged?.Invoke(); }
}
