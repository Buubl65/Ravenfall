using UnityEngine;

namespace Ravenfall.Enemies
{
    internal sealed class EnemyDetection
    {
        private readonly Transform owner;
        private readonly EnemyData data;
        private Transform player;
        private IDamageable target;
        private float retry;
        public Vector3 LastSeen { get; private set; }

        public EnemyDetection(Transform owner, EnemyData data)
        {
            this.owner = owner;
            this.data = data;
        }

        public bool Observe(bool pursuing = false)
        {
            if (!player || !player.gameObject.activeInHierarchy)
            {
                if (Time.time < retry) return false;
                retry = Time.time + 1;
                var actor = GameObject.FindWithTag("Player");
                player = actor ? actor.transform : null;
                target = actor ? actor.GetComponent<IDamageable>() : null;
            }
            if (!Visible(pursuing ? data.pursuit : Mathf.Min(data.sight, data.pursuit), data.fieldOfView))
                return false;
            LastSeen = player.position;
            return true;
        }

        public bool InReach => Visible(data.reach, 90);

        private bool Visible(float distance, float angle)
        {
            if (!player || !player.gameObject.activeInHierarchy || target == null || target.CurrentHealth <= 0)
                return false;
            Vector3 delta = player.position - owner.position;
            if (delta.sqrMagnitude > distance * distance) return false;
            delta.y = 0;
            if (Vector3.Angle(owner.forward, delta) > angle * .5f) return false;
            Vector3 eye = owner.position + Vector3.up * .9f;
            return !Physics.Linecast(eye, player.position + Vector3.up * .9f, out var hit,
                data.obstacles, QueryTriggerInteraction.Ignore) || hit.transform.IsChildOf(player);
        }

        public bool Strike()
        {
            if (!InReach) return false;
            target.TakeDamage(data.damage);
            return true;
        }
    }
}
