using System;
using System.Collections.Generic;
using UnityEngine;

public class UIManager : MonoBehaviour
{
    public static UIManager Instance { get; private set; }

    private readonly Dictionary<Type, Component> _cachedUI = new();

    private void Awake()
    {
        Instance = this;
    }

    public static T Get<T>() where T : Component
    {
        UIManager ui = Instance;

        Type type = typeof(T);

        if (!ui._cachedUI.ContainsKey(type))
        {
            T component = ui.GetComponentInChildren<T>(true);

            if (component != null)
            {
                ui._cachedUI.Add(type, component);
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