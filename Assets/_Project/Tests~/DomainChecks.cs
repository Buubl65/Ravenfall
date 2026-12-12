using System;
using UnityEngine;

internal static class DomainChecks
{
    private static int checks;
    private static void Check(bool condition, string description)
    {
        if (!condition) throw new Exception(description);
        ++checks;
    }
    private static void Main()
    {
        var item = new ItemData();
        var inventory = new Inventory();
        int changed = 0, added = 0;
        inventory.OnChanged += () => ++changed;
        inventory.OnItemAdded += () => ++added;
        inventory.AddItem(null);
        inventory.AddItem(item, -1);
        Check(changed == 0, "Invalid additions are ignored");
        inventory.AddItem(item, 3);
        Check(added == 1 && changed == 1 && inventory.HasItem(item, 3), "Addition notifies once");
        Check(!inventory.RemoveItem(null), "Null removal");
        Check(!inventory.RemoveItem(item, 0), "Zero removal");
        Check(!inventory.RemoveItem(item, -1), "Negative removal");
        Check(!inventory.RemoveItem(item, 4), "Insufficient quantity removal");
        Check(changed == 1 && inventory.HasItem(item, 3), "Failed removal has no side effects");
        Check(inventory.RemoveItem(item, 2) && inventory.HasItem(item), "Partial removal");
        Check(inventory.RemoveItem(item) && inventory.Items.Count == 0, "Remove empty stack");
        Check(changed == 3 && added == 1, "Removal notifies generic observers only");
        inventory.AddItem(item, int.MaxValue);
        bool overflow = false;
        try { inventory.AddItem(item); } catch (OverflowException) { overflow = true; }
        Check(overflow && inventory.HasItem(item, int.MaxValue), "Overflow is atomic");

        var log = new DocumentLog();
        var note = new DocumentData();
        int readChanges = 0;
        log.ReadStateChanged += _ => readChanges++;
        log.SetRead(note, true);
        Check(!log.IsUnread(note) && readChanges == 0, "Undiscovered document cannot be marked");
        Check(log.AddDocument(note) && log.IsUnread(note), "Found document starts unread");
        log.SetRead(note, true);
        log.SetRead(note, true);
        Check(!log.IsUnread(note) && readChanges == 1, "Reading changes the state once");
        Check(!log.AddDocument(note) && !log.IsUnread(note), "Duplicate pickup preserves read status");
        log.SetRead(note, false);
        Check(log.IsUnread(note) && readChanges == 2, "Reader can mark a document unread");

        var matcher = new SequenceMatcher<string>();
        var solution = new[] { "A", "B", "A" };
        Check(!matcher.Add("X", solution, true), "Partial sequence");
        matcher.Add("A", solution, true);
        Check(!matcher.Add("B", solution, true), "Wrong ordered window");
        Check(matcher.Add("A", solution, true), "Sliding ordered recovery");
        matcher.Clear();
        matcher.Add("A", solution, false);
        matcher.Add("A", solution, false);
        Check(matcher.Add("B", solution, false), "Unordered duplicates");
        matcher.Clear();
        matcher.Add("A", solution, false);
        matcher.Add("B", solution, false);
        Check(!matcher.Add("B", solution, false), "Wrong duplicate multiplicity");
        Check(matcher.Add("A", solution, false) == false, "Wrong rolling multiset");
        Check(matcher.Add("A", solution, false), "Unordered recovery after wrong input");
        Check(!matcher.Add("A", Array.Empty<string>(), false), "Empty solution cannot solve");
        Check(!matcher.Add("A", null, false), "Missing solution cannot solve");
        for (int i = 0; i < 1000; ++i) matcher.Add("A", solution, false);
        long before = GC.GetAllocatedBytesForCurrentThread();
        for (int i = 0; i < 10000; ++i) matcher.Add("A", solution, false);
        Check(GC.GetAllocatedBytesForCurrentThread() == before, "No allocations in warmed matcher");

        var first = new object(); var second = new object();
        Time.timeScale = 0.5f;
        GamePause.Acquire(first); GamePause.Acquire(first); GamePause.Acquire(second);
        Check(Time.timeScale == 0f, "Nested pause");
        GamePause.Release(first);
        Check(Time.timeScale == 0f, "Other owner keeps pause");
        GamePause.Release(first); GamePause.Release(null);
        Check(Time.timeScale == 0f, "Release is idempotent");
        GamePause.Release(second);
        Check(Time.timeScale == 0.5f, "Restore original slow-motion speed");
        Time.timeScale = 0f;
        GamePause.Acquire(first); GamePause.Release(first);
        Check(Time.timeScale == 0f, "Preserve pre-existing external pause");
        Console.WriteLine($"PASS: {checks} domain checks.");
    }
}
