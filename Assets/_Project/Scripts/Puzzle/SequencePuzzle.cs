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

    private readonly List<string> entries = new();
    private int entriesCount;

    public void Clear()
    {
        entriesCount = 0;
        entries.Clear();
        OnCleared?.Invoke();
    }

    public void Add(string entry)
    {
        if (IsSolved)
            Debug.LogWarning("Пазл уже розв'язано, але записи продовжують додаватись.", this);

        entries.Add(entry);
        ++entriesCount;

        OnEntryAdded?.Invoke(entry);

        if (entries.Count > solution.Length)
            entries.RemoveAt(0);

        if (CheckSolution())
        {
            Solve();
        }
        else if (solution.Length > 0 && entriesCount % solution.Length == 0)
        {
            OnIncorrectSolution?.Invoke();
        }
    }

    private bool CheckSolution()
    {
        if (entries.Count < solution.Length)
            return false;

        if (respectOrder)
        {
            for (int i = 0; i < solution.Length; ++i)
            {
                if (entries[i] != solution[i])
                    return false;
            }

            return true;
        }

        List<string> remaining = new List<string>(solution);
        foreach (var entry in entries)
            remaining.Remove(entry);

        return remaining.Count == 0;
    }
}