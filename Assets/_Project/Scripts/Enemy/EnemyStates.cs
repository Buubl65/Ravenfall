using UnityEngine;

namespace Ravenfall.Enemies
{
    internal abstract class EnemyState
    {
        public abstract void Enter(EnemyController e);
        public virtual void Tick(EnemyController e) { }

        protected static bool Detect(EnemyController e)
        {
            if (!e.Eyes.Observe()) return false;
            e.Change(e.alert);
            return true;
        }
    }

    internal sealed class Inactive : EnemyState
    {
        public override void Enter(EnemyController e) => e.Shutdown(false);
    }

    internal sealed class Wake : EnemyState
    {
        public override void Enter(EnemyController e) => e.View.Play("Wake");
        public override void Tick(EnemyController e)
        {
            if (e.View.Finished("Wake")) e.Change(e.idle);
        }
    }

    internal sealed class Idle : EnemyState
    {
        private float pause;
        private float remaining;

        public override void Enter(EnemyController e)
        {
            e.View.Play("Idle");
            pause = e.data.idlePause;
            remaining = e.data.idleTurnAngle;
        }

        public override void Tick(EnemyController e)
        {
            if (Detect(e)) return;
            if (e.route.SelectPoint(e.patrol))
            {
                e.Change(e.route);
                return;
            }

            if (remaining <= 0) return;
            pause -= Time.deltaTime;
            if (pause > 0) return;

            float step = Mathf.Min(remaining, e.data.idleTurnSpeed * Time.deltaTime);
            e.transform.Rotate(0, step, 0);
            remaining -= step;
            if (remaining <= 0)
            {
                pause = e.data.idlePause;
                remaining = e.data.idleTurnAngle;
            }
        }
    }

    internal sealed class Patrol : EnemyState
    {
        private int index;
        private Transform point;

        public bool SelectPoint(Transform[] points)
        {
            for (int i = 0; i < points.Length; i++)
            {
                index %= points.Length;
                point = points[index++];
                if (point) return true;
            }
            return false;
        }

        public override void Enter(EnemyController e) => e.View.Play("Idle");
        public override void Tick(EnemyController e)
        {
            if (Detect(e)) return;
            if (!point || e.Move.Travel(point.position))
            {
                e.Move.Stop();
                if (!SelectPoint(e.patrol)) e.Change(e.idle);
            }
            e.View.Locomotion(e.Move.Speed, false);
        }
    }

    internal sealed class Alert : EnemyState
    {
        public override void Enter(EnemyController e)
        {
            e.View.Play("Alert");
            e.Sound(e.data.alert);
            e.OnPlayerDetected.Invoke();
        }

        public override void Tick(EnemyController e)
        {
            e.Eyes.Observe(true);
            e.Move.Face(e.Eyes.LastSeen);
            if (e.View.Finished("Alert")) e.Change(e.chase);
        }
    }

    internal sealed class Chase : EnemyState
    {
        public override void Enter(EnemyController e) => e.View.Play("Idle");
        public override void Tick(EnemyController e)
        {
            if (!e.Eyes.Observe(true))
            {
                e.Change(e.search);
                return;
            }
            if (e.Eyes.InReach)
            {
                e.Move.Stop();
                e.Move.Face(e.Eyes.LastSeen);
                if (e.attack.Ready)
                {
                    e.Change(e.attack);
                    return;
                }
            }
            else if (e.Move.Travel(e.Eyes.LastSeen, true)) e.Move.Face(e.Eyes.LastSeen);
            e.View.Locomotion(e.Move.Speed, true);
        }
    }

    internal sealed class Search : EnemyState
    {
        private float remaining;
        private bool arrived;

        public override void Enter(EnemyController e)
        {
            arrived = false;
            remaining = e.data.searchSeconds;
            e.View.Play("Idle");
        }

        public override void Tick(EnemyController e)
        {
            if (Detect(e)) return;
            if (!arrived)
            {
                arrived = e.Move.Travel(e.Eyes.LastSeen);
                if (arrived) e.Move.Stop();
                e.View.Locomotion(e.Move.Speed, false);
                return;
            }
            e.View.Play("Idle");
            e.transform.Rotate(0, e.data.turn * .4f * Time.deltaTime, 0);
            remaining -= Time.deltaTime;
            if (remaining <= 0) e.Change(e.idle);
        }
    }

    internal sealed class Attack : EnemyState
    {
        private float next;
        private bool pending;
        public bool Ready => Time.time >= next;

        public override void Enter(EnemyController e)
        {
            pending = true;
            next = Time.time + e.data.cooldown;
            e.View.Play("Windup", true);
            e.OnAttack.Invoke();
        }

        public void Contact(EnemyController e)
        {
            if (!pending) return;
            pending = false;
            if (e.Eyes.Strike()) e.Sound(e.data.impact);
        }

        public override void Tick(EnemyController e)
        {
            if (e.View.Finished("Attack")) e.Change(e.chase);
        }
    }

    internal sealed class Hit : EnemyState
    {
        public override void Enter(EnemyController e)
        {
            e.View.Play("Hit", true);
            e.Sound(e.data.hurt);
        }

        public override void Tick(EnemyController e)
        {
            if (e.View.Finished("Hit")) e.Change(e.Eyes.Observe(true) ? e.chase : e.idle);
        }
    }

    internal sealed class Dead : EnemyState
    {
        public override void Enter(EnemyController e)
        {
            e.Shutdown(true);
            e.View.Play("Death");
            e.Sound(e.data.death);
        }
    }
}
