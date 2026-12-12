using System;
using System.Collections.Generic;

public class DocumentLog
{
    private readonly List<DocumentData> _documents = new();
    private readonly HashSet<DocumentData> _read = new();

    public IReadOnlyList<DocumentData> Documents => _documents;

    public event Action OnDocumentAdded;
    public event Action<DocumentData> ReadStateChanged;

    public bool IsUnread(DocumentData document) => HasDocument(document) && !_read.Contains(document);

    public void SetRead(DocumentData document, bool read)
    {
        if (!HasDocument(document)) return;
        bool changed = read ? _read.Add(document) : _read.Remove(document);
        if (changed) ReadStateChanged?.Invoke(document);
    }

    public bool AddDocument(DocumentData document)
    {
        if (document == null || _documents.Contains(document))
            return false;

        _documents.Add(document);
        OnDocumentAdded?.Invoke();
        return true;
    }

    public bool HasDocument(DocumentData document)
    {
        return document != null && _documents.Contains(document);
    }
}
