using System;
using System.Collections.Generic;
using Ravenfall.Enemies;
using UnityEngine;
using UnityEngine.SceneManagement;

// A play session owns the player's items and the last departure state of each level.
// Only the live bindings below may reference scene components.
internal static class GameSession
{
    internal static Inventory Items { get; private set; } = new();
    internal static DocumentLog Documents { get; private set; } = new();
    internal static int PlayerDamage { get; set; }

    private static readonly Dictionary<string, object> saved = new();
    private static readonly Dictionary<Scene, List<Action>> bindings = new();

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void Reset()
    {
        BeginNewGame();
        bindings.Clear();
        SceneManager.sceneLoaded -= Bind;
        SceneManager.sceneLoaded += Bind;
        SceneManager.sceneUnloaded -= Unbind;
        SceneManager.sceneUnloaded += Unbind;
    }

    internal static void BeginNewGame()
    {
        Items = new Inventory();
        Documents = new DocumentLog();
        PlayerDamage = 0;
        saved.Clear();
    }

    private static void Unbind(Scene scene) => bindings.Remove(scene);

    internal static void Capture(Scene scene)
    {
        if (!bindings.TryGetValue(scene, out var writers)) return;
        foreach (var write in writers) write();
    }

    // Bind before Start, while the original hierarchy is intact. Index only matching
    // components, so adding a temporary camera or removing a pickup cannot shift IDs.
    private static void Bind(Scene scene, LoadSceneMode mode)
    {
        if (string.IsNullOrEmpty(scene.path)) return;
        var writers = new List<Action>();
        bindings[scene] = writers;
        var occurrences = new Dictionary<string, int>();
        var components = new List<MonoBehaviour>();
        foreach (var root in scene.GetRootGameObjects())
        {
            root.GetComponentsInChildren(true, components);
            foreach (var component in components)
            {
                switch (component)
                {
                    case PickupItem pickup:
                        Track(pickup, x => x.IsTaken, (x, taken) => { if (taken) x.RestoreTaken(); });
                        break;
                    case DoorLockBase door:
                        Track(door, x => x.IsLocked, (x, locked) => x.SetLocked(locked));
                        break;
                    case PuzzleBase puzzle:
                        Track(puzzle, x => x.IsSolved, (x, solved) => { if (solved) x.RestoreSolved(); });
                        break;
                    case EnemyController enemy:
                        Track(enemy, x => x.Capture(), (x, state) => { if (state.HasValue) x.Restore(state.Value); });
                        break;
                    case EnemyActivationGroup group:
                        Track(group, x => x.Capture(), (x, state) => x.Restore(state));
                        break;
                    case TriggerZone zone:
                        Track(zone, x => x.Used, (x, used) => { if (used) x.RestoreUsed(); });
                        break;
                    case CutsceneTrigger trigger:
                        Track(trigger, x => x.Used, (x, used) => { if (used) x.RestoreUsed(); });
                        break;
                }
            }
        }

        void Track<T, TValue>(T component, Func<T, TValue> read, Action<T, TValue> restore)
            where T : MonoBehaviour
        {
            string path = component.GetType().FullName;
            for (var t = component.transform; t; t = t.parent)
                path = "/" + t.name.Length + ":" + t.name + path;
            occurrences.TryGetValue(path, out int index);
            occurrences[path] = index + 1;
            string key = scene.path + path + "#" + index;
            if (saved.TryGetValue(key, out object value) && value is TValue snapshot)
                restore(component, snapshot);
            writers.Add(() =>
            {
                if (component) saved[key] = read(component);
            });
        }
    }
}
