using UnityEngine;
using UnityEngine.Events;

/// Міст між UIInput та CombinationLockPuzzle.
/// Open() вмикає UI-мапу і починає передавати натискання в головоломку, Close() повертає гру.
public class CombinationLockController : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private UIInput uiInput;
    [SerializeField] private CombinationLockPuzzle puzzle;

    [Header("Dial")]
    [SerializeField] private float axisThreshold = 0.5f;
    [SerializeField] private float repeatDelay = 0.4f;   // пауза перед автоповтором при утриманні
    [SerializeField] private float repeatRate = 0.08f;   // інтервал між кроками при утриманні
    [SerializeField] private bool invertDirection;

    [Header("Events")]
    public UnityEvent<int> OnNumberChanged;  // для візуалу диска
    public UnityEvent OnOpened;
    public UnityEvent OnClosed;

    private bool isActive;
    private int heldDirection;
    private float nextStepTime;

    public bool IsActive => isActive;

    public void Open()
    {
        if (isActive || puzzle.IsSolved)
            return;

        isActive = true;
        heldDirection = 0;

        uiInput.EnableUI();
        OnNumberChanged?.Invoke(puzzle.CurrentNumber);
        OnOpened?.Invoke();
    }

    public void Close()
    {
        if (!isActive)
            return;

        isActive = false;
        uiInput.EnableGameplay();
        OnClosed?.Invoke();
    }

    private void Update()
    {
        if (!isActive)
            return;

        HandleDial();

        if (uiInput.IsConfirmDown())
        {
            puzzle.ConfirmNumber();

            if (puzzle.IsSolved)
            {
                Close();
                return;
            }
        }

        if (uiInput.IsCancelDown())
            Close();
    }

    private void HandleDial()
    {
        float x = uiInput.GetPrimaryAxis().x;
        int direction = x > axisThreshold ? 1 : x < -axisThreshold ? -1 : 0;

        if (direction == 0)
        {
            heldDirection = 0;
            return;
        }

        if (direction != heldDirection)
        {
            heldDirection = direction;
            nextStepTime = Time.unscaledTime + repeatDelay;
            Step(direction);
        }
        else if (Time.unscaledTime >= nextStepTime)
        {
            nextStepTime += repeatRate;
            Step(direction);
        }
    }

    private void Step(int direction)
    {
        if (invertDirection)
            direction = -direction;

        puzzle.SetNumber(puzzle.CurrentNumber + direction);
        OnNumberChanged?.Invoke(puzzle.CurrentNumber);
    }
}