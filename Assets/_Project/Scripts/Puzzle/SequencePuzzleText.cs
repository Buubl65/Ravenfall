using UnityEngine;
using TMPro;

/// Відображає введені записи SequencePuzzle як текст на сцені.
public class SequencePuzzleText : MonoBehaviour
{
    [SerializeField] private SequencePuzzle puzzle;
    [SerializeField] private TextMeshPro text;

    private void Start()
    {
        text.text = "";

        puzzle.OnEntryAdded.AddListener(entry =>
        {
            text.text += entry;
        });

        puzzle.OnCleared.AddListener(() =>
        {
            text.text = "";
        });
    }
}