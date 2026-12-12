using UnityEngine;

public enum ItemType
{
    Key,
    Item,
    Note,
    Consumable
}

[CreateAssetMenu(fileName = "Item", menuName = "Inventory/Item")]
public class ItemData : ScriptableObject
{
    [SerializeField] private string itemId;
    [SerializeField] private string itemName;
    [SerializeField] private ItemType itemType;
    [SerializeField] private Sprite icon;
    [TextArea(2, 8), SerializeField] private string description;

    public string ItemId => itemId;
    public string ItemName => itemName;
    public ItemType ItemType => itemType;
    public Sprite Icon => icon;
    public string Description => description;
    public bool IsStackable =>
        itemType == ItemType.Consumable;
}
