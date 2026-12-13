using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using Unity.Cinemachine;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using Object = UnityEngine.Object;

// Run against the authored scene with -batchmode -executeMethod CinemaBoxOfficeVerification.Run.
[InitializeOnLoad]
internal static class CinemaBoxOfficeVerification
{
    private const string Session = "Ravenfall.BoxOfficeVerification";
    private const string Cinema = "Assets/_Project/Cinema/";
    private static IEnumerator steps;
    private static int lastFrame;
    private static double deadline;
    private static string checkpoint;
    private static Keyboard keyboard;
    private static Mouse mouse;

    static CinemaBoxOfficeVerification()
    {
        if (Application.isBatchMode && SessionState.GetBool(Session, false)) Watch();
    }

    public static void Run()
    {
        if (!Application.isBatchMode) throw new InvalidOperationException("Use batch mode.");
        EditorSceneManager.OpenScene("Assets/_Project/Levels/CinemaBoxOffice.unity");
        SessionState.SetBool(Session, true);
        Watch();
        EditorApplication.EnterPlaymode();
    }

    private static void Watch()
    {
        deadline = EditorApplication.timeSinceStartup + 100;
        EditorApplication.update -= Tick;
        EditorApplication.update += Tick;
    }

    private static void Tick()
    {
        try
        {
            if (EditorApplication.timeSinceStartup > deadline) throw new TimeoutException(checkpoint);
            if (!EditorApplication.isPlaying || Time.frameCount < 3 || Time.frameCount == lastFrame) return;
            lastFrame = Time.frameCount;
            steps ??= CheckScene();
            if (!steps.MoveNext()) End(0);
        }
        catch (Exception ex)
        {
            Debug.LogException(ex);
            End(1);
        }
    }

    private static void End(int result)
    {
        EditorApplication.update -= Tick;
        SessionState.EraseBool(Session);
        EditorApplication.Exit(result);
    }

    private static void Check(bool pass, string detail)
    {
        if (!pass) throw new InvalidOperationException(detail);
        Debug.Log("PASS cinema / " + detail);
    }

    private static IEnumerable WaitFor(Func<bool> ready, string reason)
    {
        checkpoint = reason;
        double until = EditorApplication.timeSinceStartup + 10;
        while (!ready())
        {
            if (EditorApplication.timeSinceStartup > until) throw new TimeoutException(reason);
            yield return null;
        }
    }

    private static IEnumerable Tap(Key key)
    {
        InputSystem.QueueStateEvent(keyboard, new KeyboardState(key));
        yield return null;
        InputSystem.QueueStateEvent(keyboard, new KeyboardState());
        yield return null;
    }

    private static IEnumerable Click(CashRegister register, KeypadKey key)
    {
        var button = register.GetComponentsInChildren<KeypadButton>().Single(b => b.Key == key);
        var output = register.GetComponent<CameraCloseup>().OutputCamera;
        Vector2 position = output.WorldToScreenPoint(button.transform.position);
        var ray = output.ScreenPointToRay(position);
        Check(button.GetComponent<Collider>().Raycast(ray, out _, output.farClipPlane),
            "visible physical key " + key);
        InputSystem.QueueStateEvent(mouse, new MouseState { position = position }.WithButton(MouseButton.Left));
        yield return null;
        InputSystem.QueueStateEvent(mouse, new MouseState { position = position });
        yield return null;
    }

    private static IEnumerator CheckScene()
    {
        InputSystem.settings.editorInputBehaviorInPlayMode = InputSettings.EditorInputBehaviorInPlayMode.AllDeviceInputAlwaysGoesToGameView;
        InputSystem.settings.backgroundBehavior = InputSettings.BackgroundBehavior.IgnoreFocus;
        keyboard = InputSystem.AddDevice<Keyboard>();
        mouse = InputSystem.AddDevice<Mouse>();
        var actor = Object.FindFirstObjectByType<PlayerInteractor>();
        var controls = actor.GetComponent<PlayerInput>();
        // A headless player can start before it has any devices to pair.
        if (!controls.user.valid)
        {
            controls.enabled = false;
            controls.enabled = true;
        }
        controls.SwitchCurrentControlScheme("Keyboard&Mouse", keyboard, mouse);
        var register = Object.FindFirstObjectByType<CashRegister>();
        var puzzle = register.GetComponent<CodePuzzle>();
        var camera = register.GetComponent<CameraCloseup>();
        var reward = register.GetComponentInChildren<PickupItem>();
        var display = register.transform.Find("Display").GetComponent<TMP_Text>();
        var inventory = actor.Inventory;
        var brain = Camera.main.GetComponent<CinemachineBrain>();
        var gameplayCamera = brain.ActiveVirtualCamera;
        var ui = Object.FindFirstObjectByType<UiItemPickUp>(FindObjectsInactive.Include);
        var drawer = register.transform.Find("Drawer");
        Vector3 shut = drawer.localPosition;
        int solutions = 0;
        puzzle.OnSolved.AddListener(() => solutions++);

        foreach (var frame in Tap(Key.E)) yield return frame;
        foreach (var frame in WaitFor(() => camera.IsActive && !brain.IsBlending, "register interaction ray and camera blend")) yield return frame;
        Check(controls.currentActionMap.name == "UI" && brain.ActiveVirtualCamera != gameplayCamera, "close-up owns player input");
        Vector3 start = actor.transform.position;
        foreach (var frame in Tap(Key.W)) yield return frame;
        Check(Vector2.Distance(new Vector2(start.x,start.z), new Vector2(actor.transform.position.x,actor.transform.position.z)) < .001f, "movement is blocked");

        foreach (var frame in Click(register,KeypadKey.Nine)) yield return frame;
        Check(display.text == "9", "world-space display");
        foreach (var frame in Click(register,KeypadKey.Clear)) yield return frame;
        Check(puzzle.Entered == "" && display.text == "", "Clear");
        foreach (var frame in Click(register,KeypadKey.Nine)) yield return frame;
        foreach (var frame in Click(register,KeypadKey.Enter)) yield return frame;
        Check(!puzzle.IsSolved && display.text == "" && !register.DrawerOpen, "incorrect code resets entry");
        string answer = new SerializedObject(puzzle).FindProperty("correctCode").stringValue;
        var wrongDigit = answer[0] == '0' ? KeypadKey.One : KeypadKey.Zero;
        for (int i = 0; i < answer.Length; i++)
            foreach (var frame in Click(register,wrongDigit)) yield return frame;
        foreach (var frame in Click(register,KeypadKey.Enter)) yield return frame;
        Check(!puzzle.IsSolved && display.text == "" && !register.DrawerOpen, "full-length wrong code can be retried");

        foreach (var frame in Tap(Key.Escape)) yield return frame;
        foreach (var frame in WaitFor(() => camera.IsInactive && !brain.IsBlending, "escape and return blend")) yield return frame;
        Check(controls.currentActionMap.name == "Player" && brain.ActiveVirtualCamera == gameplayCamera, "gameplay restored");

        register.Interact(actor);
        register.GetComponent<CloseupInspection>().Close();
        foreach (var frame in WaitFor(() => camera.IsInactive, "cancel during activation")) yield return frame;
        Check(controls.currentActionMap.name == "Player", "early cancel releases input");
        // Stand between the lens and the keypad. The character must not mask a key.
        actor.transform.position += Vector3.forward * .63f;
        Physics.SyncTransforms();
        foreach (var frame in Tap(Key.E)) yield return frame;
        foreach (var frame in WaitFor(() => camera.IsActive && !brain.IsBlending, "reopen register")) yield return frame;
        foreach (char digit in answer)
            foreach (var frame in Click(register,(KeypadKey)(digit - '0'))) yield return frame;
        Check(display.text == answer && !puzzle.IsSolved, "exact digits including leading zero, Enter required");
        foreach (var frame in Click(register,KeypadKey.Nine)) yield return frame;
        Check(puzzle.Entered == answer, "length limit");
        foreach (var frame in Click(register,KeypadKey.Enter)) yield return frame;
        Check(puzzle.IsSolved && solutions == 1, "correct code solves once without clues");
        foreach (var frame in WaitFor(() => register.DrawerOpen && camera.IsInactive, "animation event and automatic return")) yield return frame;
        Check(drawer.localPosition.z < shut.z - .25f, "drawer reached its open pose");
        Check(reward.IsTaken && !reward.gameObject.activeSelf && inventory.HasItem(reward.ItemData) && ui.gameObject.activeSelf, "automatic inventory grant, hidden model and pickup popup");
        foreach (var frame in Tap(Key.Escape)) yield return frame;
        Check(controls.currentActionMap.name == "Player", "pickup popup releases final UI ownership");
        register.Interact(actor); register.OnDrawerOpened(); puzzle.Confirm(); puzzle.Clear();
        Check(!inventory.HasItem(reward.ItemData,2) && solutions == 1 && puzzle.Entered == answer, "solved input and duplicate reward blocked");

        var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(Cinema + "Cash Register.prefab");
        var second = Object.Instantiate(prefab, Vector3.right * 6, Quaternion.identity).GetComponent<CashRegister>();
        var pending = second.GetComponentInChildren<PickupItem>();
        inventory.AddItem(pending.ItemData, int.MaxValue - 1);
        second.Interact(actor);
        var other = second.GetComponent<CodePuzzle>();
        foreach (char digit in answer) other.EnterDigit(digit - '0');
        other.Confirm();
        foreach (var frame in Tap(Key.Escape)) yield return frame;
        foreach (var frame in WaitFor(() => second.DrawerOpen && second.GetComponent<CameraCloseup>().IsInactive, "exit during drawer animation")) yield return frame;
        Check(other.IsSolved && !pending.IsTaken && pending.gameObject.activeSelf, "refused inventory grant leaves reward in open drawer");
        inventory.RemoveItem(pending.ItemData,2);
        second.Interact(actor); second.Interact(actor);
        Check(pending.IsTaken && inventory.HasItem(pending.ItemData,int.MaxValue-1) && !inventory.HasItem(pending.ItemData,int.MaxValue), "retry adds exactly one without another solve");
        foreach (var frame in Tap(Key.Escape)) yield return frame;

        var board = Object.FindFirstObjectByType<MovieSchedule>();
        board.GetComponent<InteractableObject>().Interact(actor);
        var boardCamera = board.GetComponent<CameraCloseup>();
        foreach (var frame in WaitFor(() => boardCamera.IsActive, "board inspection")) yield return frame;
        Check(board.transform.Find("Listings").GetComponent<TMP_Text>().text.Contains("Близнюки"), "schedule listings");
        foreach (var frame in Tap(Key.Escape)) yield return frame;
        foreach (var frame in WaitFor(() => boardCamera.IsInactive, "leave board")) yield return frame;
        var note = AssetDatabase.LoadAssetAtPath<DocumentData>(Cinema+"Four Tickets.asset");
        Object.FindFirstObjectByType<DocumentPickup>().Interact(actor);
        Check(actor.DocumentLog.HasDocument(note) && controls.currentActionMap.name == "UI", "note collected and reader opened");
        foreach (var frame in Tap(Key.E)) yield return frame;
        Check(!actor.DocumentLog.IsUnread(note) && controls.currentActionMap.name == "Player", "note read and archived");
    }
}
