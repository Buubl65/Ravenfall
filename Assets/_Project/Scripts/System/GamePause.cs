using System.Collections.Generic;
using UnityEngine;

/// Owns nested pause requests and restores the game speed after the last release.
public static class GamePause
{
    private static readonly HashSet<object> Owners = new();
    private static float previousTimeScale = 1f;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void Reset() { Owners.Clear(); previousTimeScale = 1f; }

    public static void Acquire(object owner)
    {
        if (owner == null || !Owners.Add(owner)) return;
        if (Owners.Count == 1) previousTimeScale = Time.timeScale;
        Time.timeScale = 0f;
    }
    public static void Release(object owner)
    {
        if (owner != null && Owners.Remove(owner) && Owners.Count == 0)
            Time.timeScale = previousTimeScale;
    }
}
