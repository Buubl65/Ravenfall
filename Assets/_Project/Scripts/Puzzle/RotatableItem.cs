using UnityEngine;

public class RotatableItem : MonoBehaviour
{
    [SerializeField] private ItemData itemData;

    [Header("Rotation")]
    [SerializeField] private Vector3 rotationAxis = Vector3.forward;
    [SerializeField] private float rotationSpeed = 90f;

    private ItemSocket socket;
    private RotatableItemPuzzle puzzle;

    private bool inserted;

    public ItemData ItemData => itemData;
    public bool IsInserted => inserted;

    public void Inserted(
        ItemSocket socket,
        RotatableItemPuzzle puzzle)
    {
        this.socket = socket;
        this.puzzle = puzzle;

        inserted = true;
    }

    public void Rotate(float direction)
    {
        Debug.Log(
            $"Rotate called | inserted={inserted} | puzzle={puzzle} | solved={(puzzle != null && puzzle.IsSolved)}"
        );

        if (!inserted || puzzle == null || puzzle.IsSolved)
            return;

        float angle = direction * rotationSpeed * Time.deltaTime;

        Debug.Log("ROTATE: " + angle);

        transform.Rotate(
            rotationAxis,
            angle,
            Space.Self
        );

        puzzle.CheckRotation(this);
    }
}