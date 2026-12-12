// Standalone domain tests only. Unity ignores folders ending in ~.
public sealed class ItemData { }
public sealed class DocumentData { }
namespace UnityEngine
{
    public static class Time { public static float timeScale = 1f; }
    public enum RuntimeInitializeLoadType { SubsystemRegistration }
    public sealed class RuntimeInitializeOnLoadMethodAttribute : System.Attribute
    {
        public RuntimeInitializeOnLoadMethodAttribute(RuntimeInitializeLoadType type) { }
    }
}
