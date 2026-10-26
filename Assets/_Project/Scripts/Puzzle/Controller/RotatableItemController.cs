using UnityEngine;
using UnityEngine.Events;

/// Міст між UIInput та RotatableItemPuzzle.
/// Open(item) вмикає UI-мапу і дозволяє крутити вставлений предмет.
public class RotatableItemController : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private UIInput uiInput;
    [SerializeField] private RotatableItemPuzzle puzzle;

    [Header("Rotation")]
    [SerializeField] private Vector3 rotationAxis = Vector3.forward; // має збігатися з пазлом
    [SerializeField] private float rotationSpeed = 90f;              // градусів за секунду
    [SerializeField] private float axisDeadzone = 0.1f;
    [SerializeField] private bool invertDirection;

    [Header("Behaviour")]
    [SerializeField] private bool checkOnConfirm = true;
    [SerializeField] private bool closeWhenSolved = true;

    [Header("Events")]
    public UnityEvent OnOpened;
    public UnityEvent OnClosed;

    private RotatableItem currentItem;
    private bool isActive;

    public bool IsActive => isActive;

    /// Викликати, коли предмет вставлено і гравець починає з ним взаємодіяти.
    public void Open(RotatableItem item)
    {
        if (isActive || item == null || puzzle.IsSolved)
            return;

        currentItem = item;
        isActive = true;

        uiInput.EnableUI();
        OnOpened?.Invoke();
    }

    public void Close()
    {
        if (!isActive)
            return;

        isActive = false;
        currentItem = null;

        uiInput.EnableGameplay();
        OnClosed?.Invoke();
    }

    private void Update()
    {
        if (!isActive)
            return;

        HandleRotation();

        if (uiInput.IsConfirmDown() && checkOnConfirm)
        {
            puzzle.CheckRotation(currentItem);

            if (puzzle.IsSolved && closeWhenSolved)
            {
                Close();
                return;
            }
        }

        if (uiInput.IsCancelDown())
            Close();
    }

    private void HandleRotation()
    {
        float x = uiInput.GetPrimaryAxis().x;

        if (Mathf.Abs(x) < axisDeadzone)
            return;

        if (invertDirection)
            x = -x;

        // unscaledDeltaTime, щоб працювало і при Time.timeScale = 0 (пауза/меню)
        float angle = x * rotationSpeed * Time.unscaledDeltaTime;
        currentItem.transform.Rotate(rotationAxis, angle, Space.Self);
    }
}