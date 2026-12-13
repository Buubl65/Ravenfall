using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections;
using UnityEngine.Events;

public class UIDocument : MonoBehaviour
{
    [SerializeField] private UIInput m_Input;
    [SerializeField] private AudioSource m_AudioSource;
    [SerializeField] private Image m_PageImage;
    [SerializeField] private TextMeshProUGUI m_Text;
    [SerializeField] private TextMeshProUGUI m_PageNumber;
    [SerializeField] private float m_ImageFadeInTime = 0.25f;
    [SerializeField] private float m_ImageFadeOutTime = 0.15f;
    [SerializeField] private Color m_ImageFadeOutColor = new Color(0, 0, 0, 0);

    [Header("Callbacks")]
    [SerializeField] private UnityEvent m_OnFirstPageShown;
    [SerializeField] private UnityEvent m_OnMidPageShown;
    [SerializeField] private UnityEvent m_OnLastPageShown;
    [SerializeField] private UnityEvent m_OnUniquePageShown;
    [System.Serializable]
    private class ReadCallback
    {
        public DocumentData document = null;
        public UnityEvent onRead = new();
    }
    [SerializeField] private ReadCallback[] m_ReadCallbacks = {};

    private DocumentData m_CurrentData;
    private DocumentLog m_Log;
    private int m_CurrentPage;
    private Coroutine m_FadeRoutine;

    // --------------------------------------------------------------------

    private void Awake()
    {
        Debug.Assert(m_Input, "UIInput не призначено на UIDocument", gameObject);
        Debug.Assert(m_AudioSource, "AudioSource не призначено на UIDocument", gameObject);

        gameObject.SetActive(false);
    }

    // --------------------------------------------------------------------

    public void Show(DocumentData data) => Show(data, null);

    public void Show(DocumentData data, DocumentLog log)
    {
        if (data == null || data.Pages == null || data.Pages.Length == 0 || !m_Input)
            return;
        if (m_FadeRoutine != null) StopCoroutine(m_FadeRoutine);
        m_FadeRoutine = null;
        m_CurrentData = data;
        m_Log = log;

        m_PageNumber.gameObject.SetActive(data.ShowPageCount);

        m_CurrentPage = -1;
        m_PageImage.color = m_ImageFadeOutColor;

        m_Input.AcquireUI(this);
        gameObject.SetActive(true);

        PlayClip(data.ShowClip);
        ShowNextPage();
    }

    // --------------------------------------------------------------------

    private void ShowNextPage()
    {
        ++m_CurrentPage;
        FillPage(m_CurrentPage);
        if (m_CurrentPage > 0)
            PlayClip(m_CurrentData.PageClip);
    }

    // --------------------------------------------------------------------

    private void ShowPrevPage()
    {
        m_CurrentPage = Mathf.Max(0, m_CurrentPage - 1);
        FillPage(m_CurrentPage);
        if (m_CurrentPage > 0)
            PlayClip(m_CurrentData.PageClip);
    }

    // --------------------------------------------------------------------

    private void FillPage(int index)
    {
        var page = m_CurrentData.Pages[index];
        m_Text.text = page.Text;
        m_PageNumber.text = $"{index + 1}/{m_CurrentData.Pages.Length}";

        if (page.Image)
        {
            Color target = page.ChangeColor ? page.ImageColor : Color.white;
            StartFade(target, m_ImageFadeInTime);
            m_PageImage.sprite = page.Image;
        }
        else if (m_PageImage.color != m_ImageFadeOutColor)
        {
            StartFade(m_ImageFadeOutColor, m_ImageFadeOutTime);
        }

        if (m_CurrentData.Pages.Length == 1)
            m_OnUniquePageShown?.Invoke();
        else if (index == 0)
            m_OnFirstPageShown?.Invoke();
        else if (index == m_CurrentData.Pages.Length - 1)
            m_OnLastPageShown?.Invoke();
        else
            m_OnMidPageShown?.Invoke();
    }

    // --------------------------------------------------------------------

    private void PlayClip(AudioClip clip)
    {
        if (clip)
            m_AudioSource.PlayOneShot(clip);
    }

    private void StartFade(Color toColor, float time)
    {
        if (m_FadeRoutine != null)
            StopCoroutine(m_FadeRoutine);
        m_FadeRoutine = StartCoroutine(FadeImageColor(toColor, time));
    }

    private IEnumerator FadeImageColor(Color toColor, float time)
    {
        float t = 0;
        Color originalColor = m_PageImage.color;
        while (t < time)
        {
            t += Time.unscaledDeltaTime;
            m_PageImage.color = Color.Lerp(originalColor, toColor, t / time);
            yield return null;
        }
        m_PageImage.color = toColor;
        m_FadeRoutine = null;
    }

    // --------------------------------------------------------------------

    private void OnDisable()
    {
        StopAllCoroutines();
        m_FadeRoutine = null;
        if (m_Input) m_Input.ReleaseUI(this);
    }

    private void Update()
    {
        if (!m_Input || !m_Input.IsUIOwner(this) || m_CurrentData == null) return;
        if (m_Input.IsCancelDown())
            ShowPrevPage();

        else if (m_Input.IsConfirmDown())
        {
            if (m_CurrentPage == m_CurrentData.Pages.Length - 1)
                Hide();
            else
                ShowNextPage();
        }
    }

    private void Hide()
    {
        var read = m_CurrentData;
        m_Log?.SetRead(m_CurrentData, true);
        m_Log = null;
        PlayClip(m_CurrentData.CloseClip);

        gameObject.SetActive(false);
        m_CurrentData = null;
        foreach (var callback in m_ReadCallbacks)
            if (callback.document == read) callback.onRead.Invoke();

        m_Input.ReleaseUI(this);
    }
}
