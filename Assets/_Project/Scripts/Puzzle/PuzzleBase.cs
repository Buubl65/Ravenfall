using UnityEngine;
using UnityEngine.Events;

public abstract class PuzzleBase : MonoBehaviour
{
    public UnityEvent OnSolved;
    public UnityEvent OnLoadedSolved;

    protected bool solved;
    public bool IsSolved => solved;

    public void Solve()
    {
        if (solved)
            return;

        solved = true;
        OnSolved?.Invoke();
    }

    //public void MarkSolvedFromSave()
    //{
    //    solved = true;
    //    OnLoadedSolved?.Invoke();
    //}
}