using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

[System.Serializable]
public class StringUnityEvent : UnityEvent<string> { }

/// Пазл, що розв'язується послідовністю текстових записів (символи, цифри, коди тощо).
public class SequencePuzzle : PuzzleBase
{
    [SerializeField] private string[] solution;

    [Tooltip("Якщо true - записи мають бути введені саме в цьому порядку")]
    [SerializeField] private bool respectOrder = true;

    public StringUnityEvent OnEntryAdded;
    public UnityEvent OnIncorrectSolution;
    public UnityEvent OnCleared;

    private readonly SequenceMatcher<string> matcher = new();
    private int entriesCount;
    public void Clear()
    {
        entriesCount = 0;
        matcher.Clear();
        OnCleared?.Invoke();
    }
    public void Add(string entry)
    {
        if (IsSolved || solution == null || solution.Length == 0) return;
        bool correct = matcher.Add(entry, solution, respectOrder);
        entriesCount = (entriesCount + 1) % solution.Length;
        OnEntryAdded?.Invoke(entry);
        if (correct) Solve();
        else if (entriesCount == 0) OnIncorrectSolution?.Invoke();
    }
}
