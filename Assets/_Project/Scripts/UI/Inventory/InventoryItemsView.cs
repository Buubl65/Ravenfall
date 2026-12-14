using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

internal sealed class InventoryItemsView
{
    private const int TileWidth = 152;
    private readonly VisualElement root;
    private readonly VisualElement track;
    private readonly List<ItemData> items = new();
    private readonly Action<int> clicked;
    private int index;
    private bool focused;

    public ItemData Selected => items.Count == 0 ? null : items[index];
    public bool CanExamine => Selected && (Selected.Icon || !string.IsNullOrWhiteSpace(Selected.Description));

    public InventoryItemsView(VisualElement root, Action<int> clicked)
    {
        this.root = root;
        this.clicked = clicked;
        track = root.Q("track");
    }

    public void Refresh(Inventory inventory)
    {
        ItemData previous = Selected;
        items.Clear();
        track.Clear();
        foreach (var entry in inventory.Items)
        {
            int slot = items.Count;
            items.Add(entry.Key);
            var tile = new VisualElement();
            tile.AddToClassList("tile");
            if (entry.Key.Icon)
            {
                var image = new Image { sprite = entry.Key.Icon, scaleMode = ScaleMode.ScaleToFit };
                image.AddToClassList("icon");
                tile.Add(image);
            }
            else
            {
                var placeholder = new VisualElement();
                placeholder.AddToClassList("icon");
                placeholder.AddToClassList("placeholder");
                tile.Add(placeholder);
            }
            var quantity = new Label(entry.Value.ToString());
            quantity.AddToClassList("number");
            tile.Add(quantity);
            tile.RegisterCallback<ClickEvent>(_ => clicked(slot));
            track.Add(tile);
        }
        int retained = items.IndexOf(previous);
        Select(retained >= 0 ? retained : index, inventory);
    }

    public void Move(int step, Inventory inventory) => Select(index + step, inventory);

    public void Select(int slot, Inventory inventory)
    {
        if (index < track.childCount)
        {
            track[index].RemoveFromClassList("selected");
            track[index].RemoveFromClassList("active");
        }
        index = Mathf.Clamp(slot, 0, Mathf.Max(0, items.Count - 1));
        track.style.translate = new Translate(-(index + 0.5f) * TileWidth, 0);
        root.Q("empty").EnableInClassList("hidden", Selected);
        root.Q<Label>("quantity").text = Selected ? inventory.Items[Selected].ToString() : "—";
        root.Q<Label>("item-name").text = Selected ? DisplayName(Selected) : "—";
        root.Q<Label>("description").text = Selected && !string.IsNullOrWhiteSpace(Selected.Description)
            ? Selected.Description : "—";
        var command = root.Q<Button>("command");
        command.text = CanExamine ? "Examine" : "—";
        command.SetEnabled(CanExamine);
        SetFocus(focused);
    }

    public void SetFocus(bool active)
    {
        focused = active;
        if (track.childCount == 0) return;
        track[index].AddToClassList("selected");
        track[index].EnableInClassList("active", focused);
    }

    public static string DisplayName(ItemData item) =>
        string.IsNullOrWhiteSpace(item.ItemName) ? item.name : item.ItemName;
}
