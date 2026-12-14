using System;
using System.Collections.Generic;
using UnityEngine;

public class UIManager : MonoBehaviour
{
    public static UIManager Instance { get; private set; }

    private readonly Dictionary<Type, Component> _cachedUI = new();

    private void Awake()
    {
        if (Instance && Instance != this) { Destroy(gameObject); return; }
        Instance = this;
    }

    private void OnDestroy() { if (Instance == this) Instance = null; }

    public static T Get<T>() where T : Component
    {
        UIManager ui = Instance;

        if (!ui) return null;
        Type type = typeof(T);

        if (!ui._cachedUI.TryGetValue(type, out Component cached) || !cached)
        {
            T component = ui.GetComponentInChildren<T>(true);

            if (component != null)
            {
                ui._cachedUI[type] = component;
            }
        }

        ui._cachedUI.TryGetValue(type, out Component value);

        Debug.Assert(
            value != null,
            $"UIManager не знайшов UI: {type.Name}"
        );

        return value as T;
    }
}