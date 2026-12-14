using System.Collections.Generic;

/// Bounded sliding window; scratch storage is reused and duplicates are counted.
public sealed class SequenceMatcher<T>
{
    private readonly List<T> entries = new();
    private bool[] matched = System.Array.Empty<bool>();
    private readonly EqualityComparer<T> comparer = EqualityComparer<T>.Default;
    public void Clear() => entries.Clear();

    public bool Add(T entry, IReadOnlyList<T> solution, bool respectOrder)
    {
        int count = solution == null ? 0 : solution.Count;
        if (count == 0) return false;
        if (entries.Count >= count)
            entries.RemoveRange(0, entries.Count - count + 1);
        entries.Add(entry);
        if (entries.Count != count) return false;
        if (!respectOrder)
        {
            if (matched.Length != count) matched = new bool[count];
            System.Array.Clear(matched, 0, count);
        }
        for (int i = 0; i < count; ++i)
        {
            if (respectOrder)
            {
                if (!comparer.Equals(entries[i], solution[i])) return false;
                continue;
            }
            bool found = false;
            for (int j = 0; j < count; ++j)
            {
                if (matched[j] || !comparer.Equals(entries[i], solution[j])) continue;
                matched[j] = true;
                found = true;
                break;
            }
            if (!found) return false;
        }
        return true;
    }
}
