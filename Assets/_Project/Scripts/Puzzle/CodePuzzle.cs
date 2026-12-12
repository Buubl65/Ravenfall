using UnityEngine;
using UnityEngine.Events;

public sealed class CodePuzzle : PuzzleBase
{
    [SerializeField, Min(1)] private int codeLength = 4;
    [SerializeField] private string correctCode;
    [SerializeField] private UnityEvent<string> inputChanged = new();
    [SerializeField] private UnityEvent correct = new();
    [SerializeField] private UnityEvent incorrect = new();

    public string Entered { get; private set; } = string.Empty;

    public void EnterDigit(int digit)
    {
        if (IsSolved || digit < 0 || digit > 9 || Entered.Length >= codeLength) return;
        Entered += (char)('0' + digit);
        inputChanged.Invoke(Entered);
    }

    public void Clear()
    {
        if (IsSolved) return;
        Entered = string.Empty;
        inputChanged.Invoke(Entered);
    }

    public void Confirm()
    {
        if (IsSolved) return;
        if (codeLength > 0 && Entered.Length == codeLength && Entered == correctCode)
        {
            Solve();
            return;
        }
        Clear();
        incorrect.Invoke();
    }

    protected override void OnSolutionAccepted() => correct.Invoke();

    private void OnValidate()
    {
        if (!string.IsNullOrEmpty(correctCode) &&
            (correctCode.Length != codeLength || System.Array.Exists(correctCode.ToCharArray(), c => c < '0' || c > '9')))
            Debug.LogWarning("Correct Code must contain exactly Code Length decimal digits.", this);
    }
}
