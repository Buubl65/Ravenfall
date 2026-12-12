using System;
using System.Text;
using UnityEngine;
using UnityEngine.UIElements;

internal sealed class DocumentsView
{
    private enum Focus { List, Reader, Mark, Back }
    private readonly VisualElement root;
    private readonly ScrollView list;
    private readonly ScrollView pages;
    private readonly DocumentLog log;
    private readonly Action back;
    private readonly Func<bool> ownsInput;
    private int index;
    private Focus focus;
    private DocumentData Selected => log.Documents.Count > 0 ? log.Documents[index] : null;

    public DocumentsView(VisualElement root, DocumentLog log, Action back, Func<bool> ownsInput)
    {
        this.root = root;
        this.log = log;
        this.back = back;
        this.ownsInput = ownsInput;
        list = root.Q<ScrollView>("document-list");
        pages = root.Q<ScrollView>("pages");
        root.Q<Button>("mark").clicked += () => { if (ownsInput() && Selected) ToggleRead(); };
        root.Q<Button>("archive-back").clicked += () => { if (ownsInput()) back(); };
        pages.RegisterCallback<ClickEvent>(_ => { if (ownsInput() && Selected) Read(); });
    }

    public void Open()
    {
        focus = log.Documents.Count == 0 ? Focus.Back : Focus.List;
        log.OnDocumentAdded += Rebuild;
        log.ReadStateChanged += OnReadChanged;
        Rebuild();
    }

    public void Close()
    {
        log.OnDocumentAdded -= Rebuild;
        log.ReadStateChanged -= OnReadChanged;
    }

    private void Rebuild()
    {
        list.Clear();
        for (int i = 0; i < log.Documents.Count; i++)
        {
            int slot = i;
            var row = new Label();
            row.AddToClassList("document");
            row.RegisterCallback<ClickEvent>(_ =>
            {
                if (!ownsInput()) return;
                index = slot;
                Display();
                Read();
            });
            list.Add(row);
        }
        Display();
    }

    private void Display()
    {
        root.Q<Label>("document-title").text = Selected ? Selected.Title : "No documents found";
        var body = new StringBuilder();
        if (Selected && Selected.Pages != null)
        {
            foreach (var page in Selected.Pages)
            {
                if (page == null) continue;
                Append(body, page.Text);
                Append(body, page.ImageCaption);
            }
        }
        root.Q<Label>("body").text = body.ToString();
        pages.scrollOffset = Vector2.zero;
        Paint();
        if (Selected)
            list.schedule.Execute(() => { if (index < list.contentContainer.childCount) list.ScrollTo(list[index]); });
    }

    private static void Append(StringBuilder text, string paragraph)
    {
        if (string.IsNullOrWhiteSpace(paragraph)) return;
        if (text.Length > 0) text.Append("\n\n");
        text.Append(paragraph);
    }

    private void OnReadChanged(DocumentData document) => Paint();

    private void Paint()
    {
        for (int i = 0; i < list.contentContainer.childCount; i++)
        {
            var document = log.Documents[i];
            var row = (Label)list[i];
            row.text = (log.IsUnread(document) ? "•  " : "") + document.Title;
            row.EnableInClassList("selected", i == index);
            row.EnableInClassList("active", focus == Focus.List && i == index);
        }
        var mark = root.Q<Button>("mark");
        mark.EnableInClassList("hidden", !Selected);
        mark.text = log.IsUnread(Selected) ? "Mark read" : "Mark unread";
        mark.EnableInClassList("active", focus == Focus.Mark);
        pages.EnableInClassList("active", focus == Focus.Reader);
        root.Q("archive-back").EnableInClassList("active", focus == Focus.Back);
    }

    private void ToggleRead() => log.SetRead(Selected, log.IsUnread(Selected));

    private void Read()
    {
        focus = Focus.Reader;
        log.SetRead(Selected, true);
        Paint();
    }

    public void Move(Vector2Int d)
    {
        if (!Selected) return;
        if (focus == Focus.Reader)
        {
            if (d.x < 0) focus = Focus.List;
            else if (d.y < 0 && pages.scrollOffset.y >= pages.verticalScroller.highValue - 1) focus = Focus.Mark;
            else pages.scrollOffset -= new Vector2(0, d.y * 54);
        }
        else if (focus == Focus.List)
        {
            if (d.x > 0) { Read(); return; }
            if (d.y < 0 && index == log.Documents.Count - 1) focus = Focus.Mark;
            else if (d.y != 0)
            {
                index = Mathf.Clamp(index - d.y, 0, log.Documents.Count - 1);
                Display();
            }
        }
        else if (d.y > 0) focus = Focus.List;
        else if (d.x > 0) focus = Focus.Back;
        else if (d.x < 0) focus = Focus.Mark;
        Paint();
    }

    public void Confirm()
    {
        if (focus == Focus.Back) back();
        else if (focus == Focus.Mark) ToggleRead();
        else if (focus == Focus.List && Selected) Read();
        else if (focus == Focus.Reader) { focus = Focus.List; Paint(); }
    }

    public void Cancel()
    {
        if (focus == Focus.Reader) { focus = Focus.List; Paint(); }
        else back();
    }
}
