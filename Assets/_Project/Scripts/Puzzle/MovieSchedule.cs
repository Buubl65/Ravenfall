using System;
using System.Text;
using TMPro;
using UnityEngine;

public sealed class MovieSchedule : MonoBehaviour
{
    [Serializable]
    private struct Showing
    {
        public string title;
        public int number;
    }

    [SerializeField] private Showing[] showings;
    [SerializeField] private TMP_Text lettering;

    private void Awake()
    {
        if (!lettering) lettering = GetComponentInChildren<TMP_Text>();
        if (!lettering || showings == null) return;
        var text = new StringBuilder();
        foreach (var showing in showings)
            text.Append(showing.title).Append("   ·   ").Append(showing.number).AppendLine();
        lettering.text = text.ToString().TrimEnd();
    }
}
