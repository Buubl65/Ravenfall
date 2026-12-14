#if UNITY_EDITOR
using System;
using UnityEngine;

[AddComponentMenu("")]
public sealed class RavenfallInventoryTestSource : MonoBehaviour, IInventoryEquipmentSource
{
    public event Action EquipmentChanged;
    public ItemData EquippedItem { get; private set; }
    public int? AvailableAmmo { get; private set; }
    public void SetEquipment(ItemData item, int? ammo) { EquippedItem = item; AvailableAmmo = ammo; EquipmentChanged?.Invoke(); }
}
#endif
