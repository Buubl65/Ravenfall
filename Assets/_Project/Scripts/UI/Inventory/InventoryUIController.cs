using System;
using System.Collections;
using UnityEngine;
using UnityEngine.UIElements;
using ToolkitDocument = UnityEngine.UIElements.UIDocument;
using Cursor = UnityEngine.Cursor;

[RequireComponent(typeof(ToolkitDocument))]
public sealed class InventoryUIController : MonoBehaviour, IMenuInputReceiver
{
    private enum Page { Main, Archive, Options, Examine }
    private enum Focus { Items, Command, Footer }
    private static readonly string[] Footer = { "option", "exit", "documents-button" };
    private InventoryHolder holder;
    private UIInput input;
    private ToolkitDocument document;
    private InventoryItemsView items;
    private DocumentsView archive;
    private InventoryStatusView status;
    private InventoryOptionsView options;
    private VisualElement root;
    private Page page;
    private Focus focus;
    private int footer;
    private bool open;
    private int openedFrame;
    private Vector2Int direction;
    private Coroutine repeat;
    private CursorLockMode previousLock;
    private bool previousCursor;
    private Font font;

    private void Awake()
    {
        document = GetComponent<ToolkitDocument>();
        document.enabled = false;
        holder = GetComponentInParent<InventoryHolder>();
        input = GetComponentInParent<UIInput>();
        InventoryOptionsView.RestoreVolume();
    }

    private void OnEnable()
    {
        if (input && holder) input.InventoryRequested += Open;
    }

    private void OnDisable()
    {
        if (input) input.InventoryRequested -= Open;
        Close();
    }

    private void OnDestroy()
    {
        if (font) Destroy(font);
    }

    private bool OwnsInput() => open && root != null && input && input.IsUIOwner(this);

    private void Open()
    {
        if (open) return;
        open = true;
        openedFrame = Time.frameCount;
        previousLock = Cursor.lockState;
        previousCursor = Cursor.visible;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        input.AcquireUI(this);
        GamePause.Acquire(this);
        document.enabled = true;
        root = document.rootVisualElement.Q("screen");
        if (!font) font = Font.CreateDynamicFontFromOSFont(new[] { "Georgia", "Times New Roman", "Liberation Serif", "Noto Serif" }, 24);
        if (font) root.style.unityFontDefinition = FontDefinition.FromFont(font);

        items = new InventoryItemsView(root, slot =>
        {
            if (!OwnsInput()) return;
            items.Select(slot, holder.Inventory);
            focus = Focus.Items;
            PaintFocus();
        });
        root.Q("viewport").RegisterCallback<WheelEvent>(evt =>
        {
            if (!OwnsInput() || !items.Selected) return;
            float axis = evt.delta.y != 0 ? evt.delta.y : evt.delta.x;
            if (axis == 0) return;
            items.Move(axis > 0 ? 1 : -1, holder.Inventory);
            focus = Focus.Items;
            PaintFocus();
            evt.StopPropagation();
        });
        archive = new DocumentsView(root, holder.DocumentLog, BackToMain, OwnsInput);
        options = new InventoryOptionsView(root, BackToMain, OwnsInput);
        status = new InventoryStatusView(root, holder);
        status.Show();
        holder.Inventory.OnChanged += RefreshItems;
        for (int i = 0; i < Footer.Length; i++)
        {
            int slot = i;
            Click(Footer[i], () => { footer = slot; ActivateFooter(); });
        }
        Click("command", Examine);
        Click("examine-back", BackToMain);
        page = Page.Main;
        focus = Focus.Items;
        footer = 1;
        RefreshItems();
        ShowPage(Page.Main);
    }

    private void Click(string name, Action action)
    {
        root.Q<Button>(name).clicked += () => { if (OwnsInput()) action(); };
    }

    private void Close()
    {
        if (!open) return;
        open = false;
        ResetDirection();
        if (page == Page.Archive) archive.Close();
        holder.Inventory.OnChanged -= RefreshItems;
        status.Hide();
        document.enabled = false;
        root = null;
        items = null;
        archive = null;
        options = null;
        status = null;
        if (input) input.ReleaseUI(this);
        GamePause.Release(this);
        Cursor.lockState = previousLock;
        Cursor.visible = previousCursor;
    }

    private void RefreshItems()
    {
        ItemData examined = items.Selected;
        items.Refresh(holder.Inventory);
        if (!items.Selected) focus = Focus.Footer;
        if (focus == Focus.Command && !items.CanExamine) focus = Focus.Items;
        if (page == Page.Examine && items.Selected != examined) BackToMain();
        PaintFocus();
    }

    private void ShowPage(Page next)
    {
        ResetDirection();
        if (page == Page.Archive) archive.Close();
        page = next;
        root.Q("main").EnableInClassList("hidden", next != Page.Main);
        root.Q("archive").EnableInClassList("hidden", next != Page.Archive);
        root.Q("options").EnableInClassList("hidden", next != Page.Options);
        root.Q("examine").EnableInClassList("hidden", next != Page.Examine);
        if (next == Page.Archive) archive.Open();
        if (next == Page.Options) options.Open();
        PaintFocus();
    }

    private void BackToMain()
    {
        focus = page == Page.Examine && items.CanExamine ? Focus.Command : Focus.Footer;
        ShowPage(Page.Main);
    }

    private void Examine()
    {
        if (!items.CanExamine) return;
        ItemData item = items.Selected;
        root.Q<Label>("examine-title").text = InventoryItemsView.DisplayName(item);
        root.Q<Image>("detail-icon").sprite = item.Icon;
        root.Q("detail-icon").EnableInClassList("hidden", !item.Icon);
        root.Q<Label>("detail-text").text = item.Description;
        root.Q<ScrollView>("detail-scroll").scrollOffset = Vector2.zero;
        ShowPage(Page.Examine);
    }

    private void ActivateFooter()
    {
        if (footer == 0) ShowPage(Page.Options);
        else if (footer == 1) Close();
        else ShowPage(Page.Archive);
    }

    private void PaintFocus()
    {
        items.SetFocus(focus == Focus.Items);
        root.Q("command").EnableInClassList("active", focus == Focus.Command);
        for (int i = 0; i < Footer.Length; i++)
            root.Q(Footer[i]).EnableInClassList("active", focus == Focus.Footer && footer == i);
        root.Q("examine-back").EnableInClassList("active", page == Page.Examine);
    }

    public void Navigate(Vector2 value)
    {
        if (!OwnsInput()) return;
        Vector2Int next = Vector2Int.zero;
        if (Mathf.Max(Mathf.Abs(value.x), Mathf.Abs(value.y)) > 0.5f)
            next = Mathf.Abs(value.x) > Mathf.Abs(value.y)
                ? new Vector2Int((int)Mathf.Sign(value.x), 0) : new Vector2Int(0, (int)Mathf.Sign(value.y));
        if (next == direction) return;
        ResetDirection();
        if (next == Vector2Int.zero) return;
        direction = next;
        Move(next);
        if (direction == next) repeat = StartCoroutine(RepeatNavigation());
    }

    private IEnumerator RepeatNavigation()
    {
        yield return new WaitForSecondsRealtime(0.37f);
        var interval = new WaitForSecondsRealtime(0.13f);
        while (OwnsInput() && direction != Vector2Int.zero)
        {
            Move(direction);
            yield return interval;
        }
        direction = Vector2Int.zero;
        repeat = null;
    }

    private void ResetDirection()
    {
        direction = Vector2Int.zero;
        if (repeat != null) StopCoroutine(repeat);
        repeat = null;
    }

    private void Move(Vector2Int d)
    {
        if (page == Page.Archive) { archive.Move(d); return; }
        if (page == Page.Examine)
        {
            root.Q<ScrollView>("detail-scroll").scrollOffset -= new Vector2(0, d.y * 54);
            return;
        }
        if (page == Page.Options) { options.Move(d); return; }
        switch (focus)
        {
            case Focus.Items:
                if (d.y < 0) focus = Focus.Footer;
                else if (d.y > 0 && items.CanExamine) focus = Focus.Command;
                else if (d.x != 0) items.Move(d.x, holder.Inventory);
                break;
            case Focus.Command:
                if (d.y < 0) focus = Focus.Items;
                break;
            case Focus.Footer:
                if (d.y > 0 && items.Selected) focus = Focus.Items;
                else footer = Mathf.Clamp(footer + d.x, 0, Footer.Length - 1);
                break;
        }
        PaintFocus();
    }

    public void Confirm()
    {
        if (!OwnsInput() || Time.frameCount == openedFrame) return;
        if (page == Page.Archive) archive.Confirm();
        else if (page == Page.Options) options.Confirm();
        else if (page == Page.Examine) BackToMain();
        else if (page == Page.Main)
        {
            if (focus == Focus.Footer) ActivateFooter();
            else if (focus == Focus.Command) Examine();
            else if (items.CanExamine) { focus = Focus.Command; PaintFocus(); }
        }
    }

    public void Cancel()
    {
        if (!OwnsInput()) return;
        if (page == Page.Archive) archive.Cancel();
        else if (page != Page.Main) BackToMain();
        else if (focus == Focus.Command) { focus = Focus.Items; PaintFocus(); }
        else Close();
    }

}
