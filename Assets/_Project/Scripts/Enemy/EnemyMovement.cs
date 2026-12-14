using UnityEngine;
using UnityEngine.AI;

namespace Ravenfall.Enemies
{
    internal sealed class EnemyMovement
    {
        private readonly NavMeshAgent agent;
        private readonly EnemyData data;
        private float repath;
        private bool requested;
        private bool Ready => agent.enabled && agent.isOnNavMesh;
        public float Speed => Ready ? agent.velocity.magnitude : 0;

        public EnemyMovement(NavMeshAgent agent, EnemyData data)
        {
            this.agent = agent;
            this.data = data;
            agent.angularSpeed = data.turn;
            agent.updateRotation = false;
            agent.stoppingDistance = Mathf.Min(data.stoppingDistance, data.reach * .7f);
        }

        public void SetActive(bool active)
        {
            Stop();
            agent.enabled = active;
            if (active && !Ready) Debug.LogWarning("Enemy needs a baked NavMesh at its feet.", agent);
        }

        public void Stop()
        {
            if (Ready) agent.ResetPath();
            requested = false;
            repath = 0;
        }

        public void Face(Vector3 point)
        {
            var direction = point - agent.transform.position;
            direction.y = 0;
            if (direction.sqrMagnitude > .0001f)
                agent.transform.rotation = Quaternion.RotateTowards(agent.transform.rotation,
                    Quaternion.LookRotation(direction), data.turn * Time.deltaTime);
        }

        // Patrol and search also finish at the end of a partial path.
        public bool Travel(Vector3 point, bool chase = false)
        {
            if (!Ready) return true;
            agent.speed = chase ? data.chase : data.walk;
            // A carved doorway can reopen while the agent still holds a partial path.
            if (!requested || (Time.time >= repath && !agent.pathPending &&
                (chase || agent.isPathStale || agent.pathStatus == NavMeshPathStatus.PathPartial)))
            {
                requested = agent.SetDestination(point);
                repath = Time.time + (chase ? .2f : .75f);
                // Let navigation update before testing the previous path's remaining distance.
                return !requested;
            }
            if (agent.pathPending) return false;
            if (!requested || !agent.hasPath || agent.remainingDistance <= agent.stoppingDistance + .06f)
                return true;
            Face(agent.steeringTarget);
            return false;
        }
    }
}
