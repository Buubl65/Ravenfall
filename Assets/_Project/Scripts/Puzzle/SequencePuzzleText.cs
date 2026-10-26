using UnityEngine;
using TMPro;

public class SequencePuzzleText : MonoBehaviour
{
    [SerializeField] private SequencePuzzle puzzle;
    [SerializeField] private TextMeshPro text;
    private void Awake() { if (text) text.text = string.Empty; }
    private void OnEnable()
    {
        if (!puzzle) return;
        puzzle.OnEntryAdded.AddListener(Append);
        puzzle.OnCleared.AddListener(Clear);
    }
    private void OnDisable()
    {
        if (!puzzle) return;
        puzzle.OnEntryAdded.RemoveListener(Append);
        puzzle.OnCleared.RemoveListener(Clear);
    }
    private void Append(string entry) { if (text) text.text += entry; }
    private void Clear() { if (text) text.text = string.Empty; }
}
