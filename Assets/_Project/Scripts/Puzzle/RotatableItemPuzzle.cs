using UnityEngine;

/// Пазл, у якому предмет потрібно вставити
/// та повернути у правильну позицію.
public class RotatableItemPuzzle : PuzzleBase
{
    [Header("Required Item")]
    [SerializeField] private ItemData requiredItem;

    [Header("Socket")]
    [SerializeField] private ItemSocket socket;

    [Header("Correct Rotation")]
    [SerializeField] private Vector3 rotationAxis = Vector3.forward;
    [SerializeField] private float correctAngle = 0f;
    [SerializeField] private float angleTolerance = 5f;

    public ItemData RequiredItem => requiredItem;

    private void Awake()
    {
        if (socket != null)
            socket.Initialize(this);
    }

    /// Викликається ItemSocket, коли потрібний предмет вставлено.
    public void OnItemInserted(RotatableItem item)
    {
        if (IsSolved || item == null)
            return;

        CheckRotation(item);
    }

    /// Перевіряє поточний поворот предмета.
    public void CheckRotation(RotatableItem item)
    {
        if (IsSolved || item == null)
            return;

        float currentAngle = GetCurrentAngle(item.transform);

        float difference = Mathf.Abs(
            Mathf.DeltaAngle(currentAngle, correctAngle)
        );

        if (difference <= angleTolerance)
        {
            Solve();
        }
    }

    private float GetCurrentAngle(Transform target)
    {
        Vector3 rotation = target.localEulerAngles;

        if (rotationAxis == Vector3.right)
            return rotation.x;

        if (rotationAxis == Vector3.up)
            return rotation.y;

        return rotation.z;
    }
}