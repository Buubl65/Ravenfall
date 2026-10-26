/// Optional capability; interacting actors need not carry a document log.
public interface IDocumentCollector
{
    DocumentLog DocumentLog { get; }
}
