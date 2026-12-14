using UnityEngine;

namespace Ravenfall.Enemies
{
    [CreateAssetMenu(menuName = "Ravenfall/Enemy")]
    public sealed class EnemyData : ScriptableObject
    {
        [Min(1)] public int health = 100, damage = 20;
        [Min(.1f)] public float walk = .8f, chase = 1.65f, turn = 150f;
        [Min(0)] public float stoppingDistance = .35f;
        [Min(.1f)] public float sight = 9, pursuit = 16, searchSeconds = 5;
        [Range(1,360)] public float fieldOfView = 115;
        public LayerMask obstacles = Physics.DefaultRaycastLayers;
        [Min(.1f)] public float reach = 1.45f, cooldown = 2.4f;
        public SoundCue alert, swing, impact, step, hurt, death;

        [Header("Idle scanning")]
        [Min(0)] public float idlePause = 2f;
        [Tooltip("Degrees per turn. Set to zero to keep facing forward.")]
        [Range(0, 180)] public float idleTurnAngle = 90f;
        [Min(1)] public float idleTurnSpeed = 45f;
    }
}
