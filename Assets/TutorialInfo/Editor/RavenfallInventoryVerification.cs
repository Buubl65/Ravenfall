using System;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.UIElements;
using Doc = UnityEngine.UIElements.UIDocument;

[InitializeOnLoad]
internal static class RavenfallInventoryVerification
{
    const string Session = "Ravenfall.Inventory.Verification";
    static readonly string Root = "Assets/_Project/";
    static int stage, frame;
    static InventoryHolder holder;
    static GameObject player;
    static ItemData key;
    static Keyboard keyboard;
    static DocumentData note;
    static DocumentData longNote;
    static RavenfallInventoryTestSource vitals;
    static InventoryUIController menu;
    static Doc doc;
    static RenderTexture preview;
    static double timeout;
    static double settle;

    static RavenfallInventoryVerification()
    {
        if (Application.isBatchMode && SessionState.GetBool(Session, false)) Register();
    }
    public static void Run()
    {
        if (!Application.isBatchMode)
            throw new InvalidOperationException("Run this verification with Unity -batchmode on a test copy of the project.");
        var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(Root + "Prefab/Itan.prefab");
        var nested = prefab.GetComponentInChildren<InventoryUIController>(true);
        Check(nested != null, "nested inventory");
        Doc ui = nested.GetComponent<Doc>();
        Check(ui.panelSettings && ui.visualTreeAsset && ui.panelSettings.themeStyleSheet, "panel, layout, theme");
        Check(AssetDatabase.LoadAssetAtPath<ItemData>(Root + "ScriptableObject/123.asset").Icon, "key icon");
        Debug.Log("Inventory panel mode: " + ui.panelSettings.screenMatchMode);
        EditorSceneManager.NewScene(NewSceneSetup.EmptyScene);
        SessionState.SetBool(Session, true);
        Register();
        EditorApplication.EnterPlaymode();
    }

    static void Register()
    {
        timeout = EditorApplication.timeSinceStartup + 90;
        EditorApplication.update -= Tick;
        EditorApplication.update += Tick;
    }
    static void Check(bool pass, string name)
    {
        if (!pass) throw new Exception("Verification failed: " + name);
    }
    static void Tick()
    {
        try
        {
            if (EditorApplication.timeSinceStartup > timeout) throw new TimeoutException();
            if (!EditorApplication.isPlaying || Time.frameCount <= frame + 1) return;
            frame = Time.frameCount;
            switch (stage++)
            {
                case 0:
                    InputSystem.settings.editorInputBehaviorInPlayMode = InputSettings.EditorInputBehaviorInPlayMode.AllDeviceInputAlwaysGoesToGameView;
                    InputSystem.settings.backgroundBehavior = InputSettings.BackgroundBehavior.IgnoreFocus;
                    keyboard = InputSystem.AddDevice<Keyboard>();
                    var mouse = InputSystem.AddDevice<Mouse>();
                    player = UnityEngine.Object.Instantiate(AssetDatabase.LoadAssetAtPath<GameObject>(Root + "Prefab/Itan.prefab"));
                    var controls = player.GetComponent<PlayerInput>();
                    controls.SwitchCurrentControlScheme("Keyboard&Mouse", keyboard, mouse);
                    controls.actions.FindAction("Player/Previous").performed += _ => Debug.Log("Verified Previous action performed");
                    player.GetComponent<UIInput>().InventoryRequested += () => Debug.Log("Verified UIInput inventory request");
                    holder = player.GetComponent<InventoryHolder>();
                    key = AssetDatabase.LoadAssetAtPath<ItemData>(Root + "ScriptableObject/123.asset");
                    note = AssetDatabase.LoadAssetAtPath<DocumentData>(Root + "ScriptableObject/New Document Data.asset");
                    holder.Inventory.AddItem(key, 3);
                    holder.DocumentLog.AddDocument(note);
                    menu = player.GetComponentInChildren<InventoryUIController>(true);
                    doc = menu.GetComponent<Doc>();
                    if (SystemInfo.graphicsDeviceType != UnityEngine.Rendering.GraphicsDeviceType.Null)
                    {
                        preview = new RenderTexture(1280, 720, 24);
                        preview.Create();
                        doc.panelSettings.targetTexture = preview;
                    }
                    break;
                case 1: Press(Key.Digit1); break;
                case 2:
                    Release();
                    Debug.Log("Inventory open state: " + doc.enabled + ", map " + player.GetComponent<PlayerInput>().currentActionMap?.name + ", timeScale " + Time.timeScale);
                    Check(doc.enabled && player.GetComponent<PlayerInput>().currentActionMap.name == "UI" && Time.timeScale == 0, "opening via Player/Previous");
                    Check(R.Q<Label>("quantity").text == "3" && R.Q<Button>("command").text == "Examine", "quantity, command");
                    Check(R.Q("viewport").worldBound.width > 100 && R.Q("portrait").worldBound.height > 15, "layout");
                    if (preview != null)
                    {
                        var old = RenderTexture.active;
                        RenderTexture.active = preview;
                        var bmp = new Texture2D(preview.width, preview.height);
                        bmp.ReadPixels(new Rect(0, 0, preview.width, preview.height), 0, 0);
                        bmp.Apply();
                        System.IO.File.WriteAllBytes("Logs/InventoryPreview.png", bmp.EncodeToPNG());
                        UnityEngine.Object.Destroy(bmp);
                        RenderTexture.active = old;
                    }
                    holder.Inventory.RemoveItem(key, 1);
                    Check(R.Q<Label>("quantity").text == "2", "live stack");
                    Press(Key.E);
                    break;
                case 3: Release(); Press(Key.E); break;
                case 4:
                    Release();
                    Check(!R.Q("examine").ClassListContains("hidden"), "examine");
                    Press(Key.Escape);
                    break;
                case 5:
                    Release();
                    Step(Vector2.down); Step(Vector2.down); Step(Vector2.right); menu.Confirm();
                    Check(!R.Q("archive").ClassListContains("hidden") && R.Q<Label>("body").text.Contains(note.Pages[0].Text), "document archive");
                    Check(holder.DocumentLog.IsUnread(note), "new document");
                    menu.Confirm(); Check(!holder.DocumentLog.IsUnread(note), "document read");
                    menu.Cancel(); Step(Vector2.down); menu.Confirm(); Check(holder.DocumentLog.IsUnread(note), "mark unread");
                    menu.Cancel(); Step(Vector2.left); Step(Vector2.left); menu.Confirm();
                    Check(!R.Q("options").ClassListContains("hidden"), "options");
                    menu.Cancel();
                    menu.Cancel();
                    Check(!doc.enabled && player.GetComponent<PlayerInput>().currentActionMap.name == "Player" && Time.timeScale == 1, "close and restore");
                    holder.Inventory.RemoveItem(key, 2);
                    Press(Key.Digit1);
                    break;
                case 6:
                    Release();
                    Check(doc.enabled && !R.Q("empty").ClassListContains("hidden"), "reopen with empty inventory");
                    menu.Confirm();
                    Check(!doc.enabled, "default exit on empty inventory");
                    vitals = player.AddComponent<RavenfallInventoryTestSource>();
                    for (int i = 0; i < 24; ++i) holder.Inventory.AddItem(UnityEngine.Object.Instantiate(key), i + 1);
                    longNote = ScriptableObject.CreateInstance<DocumentData>();
                    longNote.name = "Journal";
                    longNote.Pages = new[] {
                        new DocumentData.Page { Text = string.Join("\n", new string('a', 180).ToCharArray()) },
                        new DocumentData.Page { Text = "Last page." } };
                    holder.DocumentLog.AddDocument(longNote);
                    if (preview != null) doc.panelSettings.targetTexture = new RenderTexture(800, 600, 24);
                    Press(Key.Digit1);
                    break;
                case 7:
                    Release();
                    Check(R.Q<Label>("condition").text == "Fine", "initial health");
                    var health = player.GetComponent<PlayerHealth>();
                    health.TakeDamage(30); Check(R.Q<Label>("condition").text == "Caution", "yellow status");
                    health.TakeDamage(30); Check(R.Q<Label>("condition").text == "Wounded", "orange status");
                    health.TakeDamage(30); Check(R.Q<Label>("condition").text == "Critical", "critical status");
                    health.TakeDamage(int.MaxValue); Check(health.CurrentHealth == 0, "damage capped at zero");
                    health.Heal(int.MaxValue); Check(health.CurrentHealth == health.MaxHealth && R.Q<Label>("condition").text == "Fine", "healing restores status");
                    vitals.SetEquipment(key, 7); Check(R.Q<Label>("stock").text == "Stock: 7" && R.Q<Image>("weapon").sprite == key.Icon, "equipment event");
                    vitals.SetEquipment(key, null); Check(R.Q<Label>("stock").text == key.ItemName, "melee has no ammunition");
                    for (int i = 0; i < 23; ++i) Step(Vector2.right);
                    Check(R.Q<Label>("quantity").text == "24", "large inventory navigation");
                    settle = EditorApplication.timeSinceStartup + 0.3;
                    break;
                case 8:
                    if (EditorApplication.timeSinceStartup < settle) { stage--; return; }
                    var viewport = R.Q("viewport").worldBound;
                    var track = R.Q("track");
                    Check(viewport.Contains(track[23].worldBound.center) && !viewport.Contains(track[0].worldBound.center), "carousel scroll at 4:3");
                    Step(Vector2.down); Step(Vector2.right); menu.Confirm();
                    Step(Vector2.down); menu.Confirm();
                    Check(R.Q<Label>("body").text.EndsWith("Last page."), "entire multipage document");
                    break;
                case 9:
                    var scroll = R.Q<ScrollView>("pages");
                    Step(Vector2.down);
                    Check(scroll.scrollOffset.y > 0, "long document scroll");
                    menu.Cancel(); menu.Cancel(); menu.Cancel();
                    var another = AssetDatabase.LoadAssetAtPath<GameObject>(Root + "Prefab/Itan.prefab");
                    var second = UnityEngine.Object.Instantiate(another);
                    Check(second.GetComponent<InventoryHolder>().DocumentLog.IsUnread(note), "session journal survives player replacement");
                    Debug.Log("PASS: prefab, input, empty and large inventories, responsive layout, health and equipment events, document pages, read flags and scrolling, options, exit and reopen.");
                    End(0);
                    break;
            }
        }
        catch (Exception e) { Debug.LogException(e); End(1); }
    }
    static VisualElement R => doc.rootVisualElement;
    static void Press(Key key) { InputSystem.QueueStateEvent(keyboard, new KeyboardState(key)); InputSystem.Update(); }
    static void Release() { InputSystem.QueueStateEvent(keyboard, new KeyboardState()); InputSystem.Update(); }
    static void Step(Vector2 axis) { menu.Navigate(axis); menu.Navigate(Vector2.zero); }
    static void End(int code)
    {
        SessionState.SetBool(Session, false);
        EditorApplication.update -= Tick;
        EditorApplication.Exit(code);
    }
}
