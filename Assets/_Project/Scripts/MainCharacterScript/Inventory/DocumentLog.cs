using System;
using System.Collections.Generic;

public class DocumentLog
{
    private readonly List<DocumentData> _documents = new();

    public IReadOnlyList<DocumentData> Documents => _documents;

    public event Action OnDocumentAdded;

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