using UnityEngine;
using UnityEngine.UIElements;

internal sealed class InventoryStatusView
{
    private readonly VisualElement root;
    private readonly VisualElement indicator;
    private readonly IInventoryHealthSource health;
    private readonly IInventoryEquipmentSource equipment;
    private readonly IVisualElementScheduledItem pulse;

    public InventoryStatusView(VisualElement root, InventoryHolder player)
    {
        this.root = root;
        indicator = root.Q("vitals");
        health = player.GetComponent<IInventoryHealthSource>();
        equipment = player.GetComponent<IInventoryEquipmentSource>();
        pulse = indicator.schedule.Execute(() =>
            indicator.style.opacity = 0.62f + 0.38f * Mathf.Cos(Time.unscaledTime * 5f)).Every(40);
        pulse.Pause();
    }

    public void Show()
    {
        if (health != null) health.HealthChanged += RefreshHealth;
        if (equipment != null) equipment.EquipmentChanged += RefreshEquipment;
        RefreshHealth();
        RefreshEquipment();
    }

    public void Hide()
    {
        if (health != null) health.HealthChanged -= RefreshHealth;
        if (equipment != null) equipment.EquipmentChanged -= RefreshEquipment;
        pulse.Pause();
    }

    private void RefreshHealth()
    {
        float hp = Mathf.Clamp01(health?.HealthFraction ?? 0);
        string label;
        Color32 tint;
        if (health == null) { label = "—"; tint = new Color32(57, 56, 54, 255); }
        else if (hp > 0.75f) { label = "Fine"; tint = new Color32(58, 152, 76, 255); }
        else if (hp > 0.5f) { label = "Caution"; tint = new Color32(188, 163, 67, 255); }
        else if (hp > 0.25f) { label = "Wounded"; tint = new Color32(206, 113, 48, 255); }
        else { label = "Critical"; tint = new Color32(198, 48, 45, 255); }
        indicator.style.backgroundColor = (Color)tint;
        root.Q<Label>("condition").text = label;
        if (health != null && hp <= 0.25f) pulse.Resume();
        else { pulse.Pause(); indicator.style.opacity = 1; }
    }

    private void RefreshEquipment()
    {
        ItemData item = equipment?.EquippedItem;
        root.Q<Image>("weapon").sprite = item ? item.Icon : null;
        root.Q<Label>("stock").text = equipment == null ? "—" : !item ? "Unarmed" : equipment.AvailableAmmo.HasValue
            ? $"Stock: {equipment.AvailableAmmo.Value}" : InventoryItemsView.DisplayName(item);
    }
}
