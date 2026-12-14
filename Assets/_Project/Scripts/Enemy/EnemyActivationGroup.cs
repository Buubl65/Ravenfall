using System.Collections;
using UnityEngine;

namespace Ravenfall.Enemies
{
    public sealed class EnemyActivationGroup : MonoBehaviour
    {
        public EnemyController[] enemies = {};
        public bool sequential, once = true;
        [Min(0)] public float interval = 1;
        private bool busy, used;
        private int generation;
        private int next;

        internal (bool used, int next) Capture() => (used, busy ? next : -1);

        internal void Restore((bool used, int next) saved)
        {
            used = saved.used;
            next = saved.next;
            busy = next >= 0;
        }

        private void Start()
        {
            if (busy && generation == 0) StartCoroutine(Dispatch(++generation));
        }

        public void Activate()
        {
            if (!isActiveAndEnabled || busy || (once && used)) return;
            used = busy = true;
            next = 0;
            StartCoroutine(Dispatch(++generation));
        }

        private IEnumerator Dispatch(int ticket)
        {
            while (next < enemies.Length)
            {
                if (next > 0 && sequential && interval > 0)
                    yield return new WaitForSeconds(interval);
                var enemy = enemies[next++];
                if (enemy) enemy.Activate();
                if (ticket != generation) yield break;
            }
            busy = false;
        }

        private void OnDisable() => CancelDispatch();

        private void CancelDispatch()
        {
            generation++;
            StopAllCoroutines();
            busy = false;
        }

        public void Deactivate()
        {
            CancelDispatch();
            foreach (var enemy in enemies)
                if (enemy) enemy.Deactivate();
        }
    }
}
