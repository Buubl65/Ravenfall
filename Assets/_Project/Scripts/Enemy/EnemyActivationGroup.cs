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

        public void Activate()
        {
            if (!isActiveAndEnabled || busy || (once && used)) return;
            used = busy = true;
            StartCoroutine(Dispatch(++generation));
        }

        private IEnumerator Dispatch(int ticket)
        {
            for (int i = 0; i < enemies.Length; i++)
            {
                if (enemies[i]) enemies[i].Activate();
                if (ticket != generation) yield break;
                if (sequential && interval > 0 && i + 1 < enemies.Length)
                    yield return new WaitForSeconds(interval);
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
