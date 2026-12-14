using UnityEngine;
using UnityEngine.Events;

public sealed class OnEnableEvent : MonoBehaviour
{
    [SerializeField] private UnityEvent onEnabled = new();
    private void OnEnable() => onEnabled.Invoke();
}
