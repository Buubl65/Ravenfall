using UnityEngine;

namespace Ravenfall.Enemies
{
    [RequireComponent(typeof(Animator))]
    public sealed class EnemyAnimation : MonoBehaviour
    {
        private EnemyController owner;
        private Animator animator;
        private string current;

        internal void Bind(EnemyController enemy)
        {
            owner = enemy;
            animator = GetComponent<Animator>();
            animator.applyRootMotion = false;
            animator.keepAnimatorStateOnDisable = true;
        }

        internal void Hide()
        {
            current = null;
            gameObject.SetActive(false);
        }

        internal void Dormant()
        {
            animator.enabled = true;
            animator.Play("Death", 0, 1);
            animator.Update(0);
            animator.enabled = false;
            current = null;
        }

        internal void Play(string motion, bool restart = false)
        {
            if (!restart && current == motion) return;
            animator.enabled = true;
            if (current == null || restart && current == motion)
                animator.Play(motion, 0, 0);
            else
                animator.CrossFadeInFixedTime(motion, .08f, 0, 0);
            current = motion;
        }

        internal bool Finished(string motion)
        {
            var state = animator.GetCurrentAnimatorStateInfo(0);
            return !animator.IsInTransition(0) && state.IsName(motion) && state.normalizedTime >= 1;
        }

        internal void Locomotion(float speed, bool chase)
        {
            animator.SetFloat("Stride", Mathf.Clamp(speed / (chase ? 1.65f : .8f), .35f, 2));
            Play(speed < .06f ? "Idle" : chase ? "Chase" : "Walk");
        }

        public void Contact() => owner.Contact();
        public void Footstep() => owner.Step();
        public void Swing() => owner.Swing();
    }
}
