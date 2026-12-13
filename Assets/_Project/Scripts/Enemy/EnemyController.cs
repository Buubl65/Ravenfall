using UnityEngine;
using UnityEngine.AI;
using UnityEngine.Events;

namespace Ravenfall.Enemies
{
    public enum EnemyStart { Hidden, Dormant, Active }

    [DisallowMultipleComponent]
    [RequireComponent(typeof(NavMeshAgent), typeof(CapsuleCollider), typeof(AudioSource))]
    public sealed class EnemyController : MonoBehaviour, IDamageable
    {
        public EnemyData data;
        public EnemyStart initial;
        public Transform[] patrol = {};
        public UnityEvent OnActivated = new(), OnDeactivated = new(), OnPlayerDetected = new(),
            OnAttack = new(), OnDamageReceived = new(), OnDeath = new();

        public int CurrentHealth { get; private set; }
        public string State => state?.GetType().Name;
        internal EnemyMovement Move { get; private set; }
        internal EnemyDetection Eyes { get; private set; }
        internal EnemyAnimation View { get; private set; }
        internal readonly Idle idle = new();
        internal readonly Patrol route = new();
        internal readonly Alert alert = new();
        internal readonly Chase chase = new();
        internal readonly Search search = new();
        internal readonly Attack attack = new();
        private readonly Hit hit = new();
        private readonly Inactive inactive = new();
        private readonly Dead dead = new();
        private readonly Wake wake = new();
        private EnemyState state;
        private CapsuleCollider body;
        private AudioSource source;
        private bool startRequested = true;

        internal readonly struct Snapshot
        {
            public readonly int health;
            public readonly bool active;
            public readonly Pose pose;

            public Snapshot(EnemyController enemy)
            {
                health = enemy.CurrentHealth;
                active = enemy.state != enemy.inactive && enemy.state != enemy.dead;
                pose = new Pose(enemy.transform.position, enemy.transform.rotation);
            }
        }

        private Snapshot? deferred;
        internal Snapshot? Capture() => state == null ? deferred : new Snapshot(this);

        internal void Restore(Snapshot saved)
        {
            if (!gameObject.activeInHierarchy)
            {
                deferred = saved;
                return;
            }
            Initialize();
            startRequested = false;
            Change(inactive);
            transform.SetPositionAndRotation(saved.pose.position, saved.pose.rotation);
            CurrentHealth = saved.health;
            if (CurrentHealth == 0)
            {
                state = dead;
                View.gameObject.SetActive(true);
                View.Dormant();
            }
            else if (saved.active) Begin(false);
        }

        private void Awake()
        {
            Initialize();
            if (deferred.HasValue)
            {
                Restore(deferred.Value);
                deferred = null;
            }
            if (initial == EnemyStart.Active && startRequested) enabled = true;
        }

        private void Initialize()
        {
            if (state != null) return;
            CurrentHealth = data.health;
            body = GetComponent<CapsuleCollider>();
            source = GetComponent<AudioSource>();
            View = GetComponentInChildren<EnemyAnimation>(true);
            View.Bind(this);
            Eyes = new EnemyDetection(transform, data);
            Move = new EnemyMovement(GetComponent<NavMeshAgent>(), data);
            Change(inactive);
        }

        private void Start()
        {
            if (initial == EnemyStart.Active && startRequested) Activate();
        }

        public void Activate()
        {
            Initialize();
            startRequested = false;
            if (state != inactive) return;
            Begin(initial == EnemyStart.Dormant);
            OnActivated.Invoke();
        }

        private void Begin(bool waking)
        {
            View.gameObject.SetActive(true);
            Move.SetActive(true);
            body.enabled = true;
            enabled = true;
            Change(waking ? wake : idle);
        }

        public void Deactivate()
        {
            Initialize();
            startRequested = false;
            if (state == dead || state == inactive) return;
            Change(inactive);
            OnDeactivated.Invoke();
        }

        internal void Shutdown(bool corpse)
        {
            enabled = false;
            Move.SetActive(false);
            body.enabled = false;
            source.Stop();
            if (corpse) return;
            if (initial == EnemyStart.Dormant) View.Dormant();
            else View.Hide();
        }

        public void TakeDamage(int amount)
        {
            if (amount <= 0 || state == null || state == inactive || state == dead) return;
            CurrentHealth = Mathf.Max(0, CurrentHealth - amount);
            bool killed = CurrentHealth == 0;
            Change(killed ? dead : hit);
            OnDamageReceived.Invoke();
            if (killed) OnDeath.Invoke();
        }

        internal void Change(EnemyState next)
        {
            Move.Stop();
            state = next;
            next.Enter(this);
        }

        internal void Sound(SoundCue cue)
        {
            if (cue == null) return;
            var clip = cue.GetClip(out float volume, out float pitch);
            if (!clip) return;
            source.pitch = pitch;
            source.PlayOneShot(clip, volume);
        }

        internal void Contact()
        {
            if (state == attack) attack.Contact(this);
        }

        internal void Swing()
        {
            if (state == attack) Sound(data.swing);
        }

        internal void Step()
        {
            if (state == route || state == chase || state == search) Sound(data.step);
        }

        private void Update()
        {
            if (Time.deltaTime > 0) state.Tick(this);
        }
    }
}
