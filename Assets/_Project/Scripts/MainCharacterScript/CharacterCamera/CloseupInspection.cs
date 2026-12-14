using System.Collections.Generic;
using UnityEngine;

// Binds the existing close-up and modal input stack for a world interaction.
[RequireComponent(typeof(CameraCloseup))]
public sealed class CloseupInspection : MonoBehaviour
{
    [SerializeField] private bool showPointer;
    private CameraCloseup view;
    private UIInput input;
    private readonly List<Renderer> hiddenActorRenderers = new();
    private bool pointerCaptured;
    private CursorLockMode previousLock;
    private bool previousVisibility;
    public Camera OutputCamera => view.OutputCamera;
    public Transform ActorRoot => input ? input.transform : null;

    private void Awake() => view = GetComponent<CameraCloseup>();
    private void OnEnable() => view.Closed += Release;

    public bool TryOpen(IInteractor actor)
    {
        if (!isActiveAndEnabled || !view.isActiveAndEnabled || !view.IsInactive || actor == null) return false;
        input = actor.transform.GetComponent<UIInput>();
        if (!input) return false;
        input.AcquireUI(this);
        // The actor can stand between the inspection camera and the controls.
        foreach (var renderer in actor.transform.GetComponentsInChildren<Renderer>())
        {
            if (renderer.forceRenderingOff) continue;
            hiddenActorRenderers.Add(renderer);
            renderer.forceRenderingOff = true;
        }
        if (showPointer)
        {
            pointerCaptured = true;
            previousLock = Cursor.lockState;
            previousVisibility = Cursor.visible;
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }
        view.Activate();
        return true;
    }

    public void Open(IInteractor actor) => TryOpen(actor);
    public void Close() => view.Deactivate();

    public bool TryGetPress(out Vector2 point)
    {
        point = default;
        return view.IsActive && input && input.TryGetPointerPress(this, out point);
    }

    private void Update()
    {
        if (input && input.IsUIOwner(this) && input.IsCancelDown()) Close();
    }

    private void OnDisable()
    {
        view.Closed -= Release;
        if (input) Close();
        Release();
    }

    private void Release()
    {
        foreach (var renderer in hiddenActorRenderers)
            if (renderer) renderer.forceRenderingOff = false;
        hiddenActorRenderers.Clear();
        if (pointerCaptured)
        {
            pointerCaptured = false;
            Cursor.lockState = previousLock;
            Cursor.visible = previousVisibility;
        }
        if (input) input.ReleaseUI(this);
        input = null;
    }
}
