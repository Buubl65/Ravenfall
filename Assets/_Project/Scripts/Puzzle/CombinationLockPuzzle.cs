using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class CombinationLockPuzzle : PuzzleBase
{
    [Header("Combination")]
    [SerializeField] private List<int> combination = new();

    [Header("Settings")]
    [SerializeField] private int maxValue = 99;
    [SerializeField] private int tolerance = 0;

    [Header("Events")]
    public UnityEvent OnCorrectNumber;
    public UnityEvent OnWrongCombination;
    public UnityEvent OnReset;

    private readonly List<int> enteredNumbers = new();

    public int CurrentNumber { get; private set; }

    public IReadOnlyList<int> EnteredNumbers => enteredNumbers;

    /// Встановити поточне число диска.
    public void SetNumber(int number)
    {
        if (IsSolved)
            return;

        CurrentNumber = NormalizeNumber(number);
    }

    /// Підтвердити поточне число.
    public void ConfirmNumber()
    {
        if (IsSolved || combination.Count == 0)
            return;

        int requiredNumber = combination[enteredNumbers.Count];

        if (Mathf.Abs(
                Mathf.DeltaAngle(
                    CurrentNumber * 360f / (maxValue + 1),
                    requiredNumber * 360f / (maxValue + 1)
                )
            ) <= tolerance)
        {
            enteredNumbers.Add(CurrentNumber);
            OnCorrectNumber?.Invoke();

            if (enteredNumbers.Count >= combination.Count)
            {
                Solve();
            }
        }
        else
        {
            enteredNumbers.Clear();
            OnWrongCombination?.Invoke();
        }
    }

    /// Скинути введену комбінацію.
    public void ResetCombination()
    {
        enteredNumbers.Clear();
        OnReset?.Invoke();
    }

    private int NormalizeNumber(int number)
    {
        int range = maxValue + 1;

        number %= range;

        if (number < 0)
            number += range;

        return number;
    }
}