using UnityEngine;
using UnityEngine.Playables;

public class MiaRunShot : PlayableAsset
{

    public AnimationClip run;

    public Vector3 startPosition;
    public Vector3 endPosition;

    private void GetRoute(Transform origin, out Vector3 start, out Vector3 end)
    {
        var route = origin.GetComponentInChildren<MiaRunRoute>();
        start = route ? origin.InverseTransformPoint(route.transform.position) : startPosition;
        end = route && route.finish ? origin.InverseTransformPoint(route.finish.position) : endPosition;
    }

#if UNITY_EDITOR
    [UnityEditor.DrawGizmo(UnityEditor.GizmoType.Selected | UnityEditor.GizmoType.NonSelected)]
    private static void DrawRoute(PlayableDirector director, UnityEditor.GizmoType gizmoType)
    {
        if (director.playableAsset is not UnityEngine.Timeline.TimelineAsset timeline) return;
        foreach (var track in timeline.GetOutputTracks())
        foreach (var clip in track.GetClips())
        {
            if (clip.asset is not MiaRunShot shot) continue;
            var origin = director.transform;
            shot.GetRoute(origin, out var localStart, out var localEnd);
            Vector3 start = origin.TransformPoint(localStart);
            Vector3 end = origin.TransformPoint(localEnd);
            Color previous = Gizmos.color;
            Gizmos.color = Color.green;
            Gizmos.DrawSphere(start, 0.18f);
            Gizmos.DrawLine(start, end);
            Vector3 along = (end - start).normalized;
            Vector3 side = Vector3.Cross(origin.up, along).normalized;
            Vector3 middle = (start + end) * 0.5f;
            Gizmos.DrawLine(middle, middle - along * 0.6f + side * 0.3f);
            Gizmos.DrawLine(middle, middle - along * 0.6f - side * 0.3f);
            Gizmos.color = Color.red;
            Gizmos.DrawSphere(end, 0.18f);
            Gizmos.color = previous;
            UnityEditor.Handles.Label(start + Vector3.up * 0.3f, "Мия · Старт");
            UnityEditor.Handles.Label(end + Vector3.up * 0.3f, "Мия · Финиш");
        }
    }
#endif

    public override Playable CreatePlayable(PlayableGraph graph, GameObject owner)
    {
        var playable = ScriptPlayable<Shot>.Create(graph);
        var shot = playable.GetBehaviour();
        shot.settings = this;
        shot.origin = owner.transform;
        return playable;
    }

    private sealed class Shot : PlayableBehaviour
    {
        public MiaRunShot settings;
        public Transform origin;
        private GameObject actor;
        private Vector3 start;
        private Vector3 end;
        private Transform originalParent;
        private Vector3 originalPosition;
        private Quaternion originalRotation;
        private Vector3 originalScale;

        public override void OnBehaviourPlay(Playable playable, FrameData info)
        {
            if (!Application.isPlaying || actor || !settings.run) return;
            var route = origin.GetComponentInChildren<MiaRunRoute>();
            if (!route || !route.previewModel || !route.finish) return;
            actor = route.previewModel;
            start = route.transform.position;
            end = route.finish.position;
            var body = actor.transform;
            originalParent = body.parent;
            originalPosition = body.localPosition;
            originalRotation = body.localRotation;
            originalScale = body.localScale;
            body.SetParent(null, false);
            body.SetPositionAndRotation(start, Quaternion.identity);
            body.localScale = Vector3.one;
            actor.SetActive(true);
            settings.run.SampleAnimation(actor, 0f);
            // The run clip's skeleton uses -Z for up and -Y for forward under Node_19.
            var skeleton = body.Find("Node_19");
            var modelBasis = skeleton
                ? Quaternion.LookRotation(-skeleton.up, -skeleton.forward)
                : Quaternion.identity;
            var direction = Vector3.ProjectOnPlane(end - start, Vector3.up);
            if (direction.sqrMagnitude > 0.000001f)
                body.rotation = Quaternion.LookRotation(direction) * Quaternion.Euler(0f, route.facingOffset, 0f)
                    * Quaternion.Inverse(modelBasis);

            FitToRoute(route.height);
            body.position = start;
        }

        private void FitToRoute(float height)
        {
            float bottom = float.PositiveInfinity;
            float top = float.NegativeInfinity;
            foreach (var renderer in actor.GetComponentsInChildren<Renderer>())
            {
                if (!renderer.enabled) continue;
                if (renderer is SkinnedMeshRenderer skin && skin.sharedMesh)
                {
                    var mesh = new Mesh();
                    skin.BakeMesh(mesh);
                    foreach (var vertex in mesh.vertices)
                    {
                        float y = skin.transform.TransformPoint(vertex).y;
                        bottom = Mathf.Min(bottom, y);
                        top = Mathf.Max(top, y);
                    }
                    Object.Destroy(mesh);
                }
                else if (renderer is MeshRenderer)
                {
                    bottom = Mathf.Min(bottom, renderer.bounds.min.y);
                    top = Mathf.Max(top, renderer.bounds.max.y);
                }
            }
            if (top <= bottom) return;
            float scale = height / (top - bottom);
            actor.transform.localScale = Vector3.one * scale;
            Vector3 footOffset = Vector3.up * ((actor.transform.position.y - bottom) * scale);
            start += footOffset;
            end += footOffset;
        }

        public override void PrepareFrame(Playable playable, FrameData info)
        {
            if (!actor) return;
            float time = (float)playable.GetTime();
            float progress = Mathf.Clamp01(time / (float)playable.GetDuration());
            settings.run.SampleAnimation(actor, Mathf.Repeat(time, settings.run.length));
            actor.transform.position = Vector3.Lerp(start, end, progress);
        }

        public override void OnBehaviourPause(Playable playable, FrameData info) => Clear();
        public override void OnPlayableDestroy(Playable playable) => Clear();

        private void Clear()
        {
            if (actor)
            {
                actor.SetActive(false);
                var body = actor.transform;
                body.SetParent(originalParent, false);
                body.SetLocalPositionAndRotation(originalPosition, originalRotation);
                body.localScale = originalScale;
            }
            actor = null;
        }
    }
}
