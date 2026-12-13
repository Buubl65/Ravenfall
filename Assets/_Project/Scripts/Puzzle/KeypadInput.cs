using UnityEngine;

[RequireComponent(typeof(CloseupInspection), typeof(CodePuzzle))]
public sealed class KeypadInput : MonoBehaviour
{
    private CloseupInspection inspection;
    private CodePuzzle puzzle;
    private void Awake()
    {
        inspection = GetComponent<CloseupInspection>();
        puzzle = GetComponent<CodePuzzle>();
    }

    private void Update()
    {
        if (puzzle.IsSolved || !inspection.TryGetPress(out Vector2 point)) return;
        var output = inspection.OutputCamera;
        if (!output) return;
        var button = PickButton(output.ScreenPointToRay(point), output.farClipPlane);
        if (!button || button.GetComponentInParent<KeypadInput>() != this) return;

        button.Press();
        switch (button.Key)
        {
            case KeypadKey.Clear: puzzle.Clear(); break;
            case KeypadKey.Enter: puzzle.Confirm(); break;
            default: puzzle.EnterDigit((int)button.Key); break;
        }
    }

    private KeypadButton PickButton(Ray ray, float distance)
    {
        Collider nearest = null;
        foreach (var hit in Physics.RaycastAll(ray, distance, Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore))
        {
            if (hit.distance >= distance || hit.collider.transform.IsChildOf(inspection.ActorRoot)) continue;
            distance = hit.distance;
            nearest = hit.collider;
        }
        return nearest ? nearest.GetComponentInParent<KeypadButton>() : null;
    }
}
