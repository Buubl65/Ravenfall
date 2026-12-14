using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

[Serializable]
public struct DialogLine
{
    public float Delay;
    public string Text;
    public AudioClip Clip;
}

[Serializable]
public class DialogData
{
    [SerializeField] private DialogLine[] m_Lines;

    private Dictionary<string, string> m_Tags = new Dictionary<string, string>();

    public int LineCount => m_Lines != null ? m_Lines.Length : 0;

    public bool IsValid()
    {
        return m_Lines != null && m_Lines.Length > 0;
    }

    public void SetTagReplacement(string tag, string replacement)
    {
        m_Tags[tag] = replacement;
    }

    public DialogLine GetLine(int index)
    {
        DialogLine line = m_Lines[index];
        foreach (var tagEntry in m_Tags)
        {
            line.Text = line.Text.Replace(tagEntry.Key, tagEntry.Value);
        }
        return line;
    }

    public void SetLines(DialogLine[] lines)
    {
        m_Lines = lines;
    }
}

/// Діалогове вікно: показує репліки по черзі, Confirm гортає далі. Викликається через UIDialog.Instance.Show(...).
/// Скрипт висить на корені префаба (спавниться HECore), на старті сам себе вимикає.
public class UIDialog : MonoBehaviour
{
    public static UIDialog Instance { get; private set; }

    [SerializeField] private GameObject m_Content;
    [SerializeField] private TextMeshProUGUI m_Text;

    /// Спрацьовує після останньої репліки (коли гравець натиснув Confirm)
    public event Action OnDialogEnded;
    [SerializeField] private UnityEngine.Events.UnityEvent onDialogEnded = new();

    private int m_CurrentLine;
    private DialogData m_Dialog;

    private AppearingText m_AppearingText;

    [SerializeField] private UIInput m_Input;
    private bool m_HideOnEnd;
    private bool m_Ended;
    private AudioSource m_AudioSource;

    // --------------------------------------------------------------------

    private void Awake()
    {
        Instance = this;

        m_AppearingText = GetComponentInChildren<AppearingText>(true);
        m_AudioSource = GetComponent<AudioSource>();

        gameObject.SetActive(false);
    }

    // --------------------------------------------------------------------

    private void OnDestroy()
    {
        if (Instance == this)
            Instance = null;
    }

    // --------------------------------------------------------------------

    public void Show(DialogData dialog, bool hideOnEnd = true)
    {
        if (dialog == null || !dialog.IsValid())
            return;

        if (!m_Input)
        {
            Debug.LogError("UIDialog: не призначено m_Input", this);
            return;
        }

        StopAllCoroutines();

        m_Dialog = dialog;
        m_HideOnEnd = hideOnEnd;
        m_CurrentLine = -1;
        m_Ended = false;

        m_Input.AcquireUI(this);

        gameObject.SetActive(true);
        ShowNextLine();
    }

    // --------------------------------------------------------------------

    private void ShowNextLine()
    {
        ++m_CurrentLine;

        var line = m_Dialog.GetLine(m_CurrentLine);
        if (line.Delay > 0)
        {
            m_Content.SetActive(false);

            if (m_AppearingText)
                m_AppearingText.Clear();
            else
                m_Text.text = "";

            StartCoroutine(ShowLineWithDelay(line));
        }
        else
        {
            ShowLine(line);
        }
    }

    // --------------------------------------------------------------------

    private IEnumerator ShowLineWithDelay(DialogLine line)
    {
        yield return new WaitForSecondsRealtime(line.Delay);
        ShowLine(line);
    }

    // --------------------------------------------------------------------

    private void ShowLine(DialogLine line)
    {
        if (m_AppearingText)
            m_AppearingText.Show(line.Text);
        else
            m_Text.text = line.Text;

        m_Content.SetActive(true);

        if (line.Clip && m_AudioSource)
            m_AudioSource.PlayOneShot(line.Clip);
    }

    // --------------------------------------------------------------------

    private void Update()
    {
        if (m_Ended || m_Dialog == null || !m_Input || !m_Input.IsUIOwner(this) ||
            !m_Content.activeSelf || !m_Input.IsConfirmDown())
            return;

        if (m_AppearingText && !m_AppearingText.HasShownAll)
        {
            m_AppearingText.ShowAllText();
            return;
        }
        if (m_CurrentLine == m_Dialog.LineCount - 1)
        {
            m_Ended = true;
            if (m_HideOnEnd)
                Hide();

            OnDialogEnded?.Invoke();
            onDialogEnded?.Invoke();
        }
        else
        {
            ShowNextLine();
        }
    }

    // --------------------------------------------------------------------

    private void OnDisable()
    {
        StopAllCoroutines();
        if (m_Input) m_Input.ReleaseUI(this);
    }

    public void Hide()
    {
        gameObject.SetActive(false);

        if (m_Input)
            m_Input.ReleaseUI(this);
    }
}
