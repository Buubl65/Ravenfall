using System.Collections.Generic;
using UnityEngine;

/// Пазл, що розв'язується використанням предметів у певному наборі/порядку.
public class ItemSequencePuzzle : PuzzleBase
{
    [SerializeField] private List<ItemData> solution = new();

    [Tooltip("Якщо true - предмети мають бути використані саме в цьому порядку (враховується лише останній набір використань)")]
    [SerializeField] private bool respectOrder = true;

    private readonly SequenceMatcher<ItemData> matcher = new();
    public void AddItem(ItemData item)
    {
        if (IsSolved || item == null) return;
        if (matcher.Add(item, solution, respectOrder)) Solve();
    }
    public void Clear() => matcher.Clear();
}
