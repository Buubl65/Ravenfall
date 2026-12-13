using System;
using UnityEngine;

[RequireComponent(typeof(MainCharacterMovement), typeof(InventoryHolder), typeof(Animator))]
public sealed class PlayerMelee : MonoBehaviour, IInventoryEquipmentSource
{
    [SerializeField] private ItemData stick;
    [SerializeField] private GameObject heldModel;
    [SerializeField] private AudioClip swing;
    [SerializeField, Min(1)] private int damage = 25;
    [SerializeField, Min(.1f)] private float reach = 1.65f, cooldown = .85f;

    public ItemData EquippedItem { get; private set; }
    public int? AvailableAmmo => null;
    public event Action EquipmentChanged;

    private static readonly int Attack = Animator.StringToHash("Attack");
    private MainCharacterMovement movement;
    private Animator animator;
    private Inventory inventory;
    private IDamageable health;
    private GameObject held;
    private float next;
    private bool pending;

    private void Awake()
    {
        movement = GetComponent<MainCharacterMovement>();
        inventory = GetComponent<InventoryHolder>().Inventory;
        animator = GetComponent<Animator>();
        health = GetComponent<IDamageable>();
    }

    private void OnEnable()
    {
        movement.OnAttackPressed += Strike;
        inventory.OnChanged += Refresh;
        Refresh();
    }

    private void OnDisable()
    {
        movement.OnAttackPressed -= Strike;
        inventory.OnChanged -= Refresh;
        pending = false;
        if (held) held.SetActive(false);
    }

    private void Refresh()
    {
        ItemData item = inventory.HasItem(stick) ? stick : null;
        if (item && !held)
        {
            Transform hand = transform.Find("Node_19/sh1model/0/1/7/8/9/10");
            if (!hand || !heldModel)
            {
                Debug.LogError("Itan needs the right hand bone and stick prefab.", this);
                return;
            }
            held = Instantiate(heldModel, hand, false);
        }
        if (held) held.SetActive(item != null);
        if (!item) pending = false;
        if (EquippedItem == item) return;
        EquippedItem = item;
        EquipmentChanged?.Invoke();
    }

    private bool CanStrike => isActiveAndEnabled && EquippedItem && Time.timeScale > 0 &&
        !CutsceneController.BlocksPlayerControl && (health == null || health.CurrentHealth > 0);

    private void Strike()
    {
        if (!CanStrike || Time.time < next || !animator.isActiveAndEnabled || animator.layerCount < 2 ||
            animator.GetCurrentAnimatorStateInfo(1).IsName("StickAttack") || animator.IsInTransition(1) &&
            animator.GetNextAnimatorStateInfo(1).IsName("StickAttack")) return;
        pending = true;
        next = Time.time + cooldown;
        animator.SetTrigger(Attack);
    }

    // Animation events on A_ItanStickAttack.
    public void StickSwing()
    {
        if (pending && CanStrike && swing) AudioSource.PlayClipAtPoint(swing, transform.position, .65f);
    }

    public void StickContact()
    {
        if (!pending) return;
        pending = false;
        if (!CanStrike) return;

        Vector3 origin = transform.position + Vector3.up;
        const float radius = .28f;
        if (!Physics.SphereCast(origin, radius, transform.forward, out var hit,
            Mathf.Max(0, reach - radius), Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore)) return;
        var target = hit.collider.GetComponentInParent<IDamageable>();
        if (target == null || ReferenceEquals(target, health)) return;
        if (Physics.Linecast(origin, hit.point, out var obstruction, Physics.DefaultRaycastLayers,
            QueryTriggerInteraction.Ignore) && obstruction.collider != hit.collider) return;
        target.TakeDamage(damage);
    }
}
