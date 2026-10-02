using System.Collections.Generic;
using UnityEngine;

/// Пазл, що розв'язується використанням предметів у певному наборі/порядку.
public class ItemSequencePuzzle : PuzzleBase
{
    [SerializeField] private List<ItemData> solution = new();

    [Tooltip("Якщо true - предмети мають бути використані саме в цьому порядку (враховується лише останній набір використань)")]
    [SerializeField] private bool respectOrder = true;

    private readonly List<ItemData> usedItems = new();

    public void AddItem(ItemData item)
    {
        if (IsSolved || item == null)
            return;

        usedItems.Add(item);

        if (CheckSolution())
            Solve();
    }

    private bool CheckSolution()
    {
        if (usedItems.Count < solution.Count)
            return false;

        if (respectOrder)
        {
            int start = usedItems.Count - solution.Count;
            for (int i = 0; i < solution.Count; ++i)
            {
                if (usedItems[start + i] != solution[i])
                    return false;
            }

            return true;
        }

        List<ItemData> remaining = new List<ItemData>(solution);
        foreach (var item in usedItems)
        {
            if (!remaining.Remove(item))
                return false; 
        }

        return remaining.Count == 0;
    }
}