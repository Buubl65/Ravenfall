using UnityEngine;

public class ItemSocket : MonoBehaviour
{
    [SerializeField] private Transform insertPoint;

    private RotatableItemPuzzle puzzle;
    private RotatableItem insertedItem;

    public bool HasItem => insertedItem != null;

    public void Initialize(RotatableItemPuzzle puzzle)
    {
        this.puzzle = puzzle;
    }

    public bool Insert(RotatableItem item)
    {
        if (item == null)
            return false;

        if (HasItem)
            return false;

        if (puzzle == null)
            return false;

        if (item.ItemData != puzzle.RequiredItem)
            return false;

        insertedItem = item;

        Transform target = insertPoint != null
            ? insertPoint
            : transform;

        item.transform.SetParent(target);

        item.transform.localPosition = Vector3.zero;
        item.transform.localRotation = Quaternion.identity;

        item.Inserted(this, puzzle);

        puzzle.OnItemInserted(item);

        return true;
    }

    public RotatableItem GetInsertedItem()
    {
        return insertedItem;
    }
}