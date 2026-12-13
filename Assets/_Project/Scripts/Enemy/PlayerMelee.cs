using UnityEngine;

[RequireComponent(typeof(MainCharacterMovement))]
public sealed class PlayerMelee : MonoBehaviour
{
    [SerializeField, Min(1)] private int damage = 25;
    [SerializeField, Min(.1f)] private float reach = 1.65f, cooldown = .85f;
    private MainCharacterMovement movement;
    private float next;

    private void Awake() => movement = GetComponent<MainCharacterMovement>();
    private void OnEnable() => movement.OnAttackPressed += Strike;
    private void OnDisable() => movement.OnAttackPressed -= Strike;

    private void Strike()
    {
        if (Time.timeScale == 0 || Time.time < next) return;
        next = Time.time + cooldown;
        Vector3 origin = transform.position + Vector3.up;
        if (Physics.Raycast(origin, transform.forward, out var hit, reach,
            Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore))
            hit.collider.GetComponentInParent<IDamageable>()?.TakeDamage(damage);
    }
}
