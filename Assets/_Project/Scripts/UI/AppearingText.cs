using UnityEngine;
using UnityEngine.Events;

/// Ефект друкарської машинки для TextMeshProUGUI: текст з'являється по літері, з опційним звуком.
/// Вішається на ТОЙ САМИЙ об'єкт, де стоїть TextMeshProUGUI.
public class AppearingText : MonoBehaviour
{
    [SerializeField] private bool m_AppearOnEnable = false;
    [SerializeField] private AudioClip[] m_CharacterClips;
    [SerializeField] private float m_TimePerCharacter = 0.1f;
    [SerializeField] private float m_TimePerSound = 0.1f;
    [Tooltip("Став true, якщо гра на паузі (Time.timeScale = 0), інакше текст не з'являтиметься")]
    [SerializeField] private bool m_UseUnscaledTime;
    [SerializeField] private AudioSource m_AudioSource;

    public UnityEvent OnStartShowing;
    public UnityEvent OnShowAll;

    private TMPro.TextMeshProUGUI m_Text;

    private float m_CurrentTime;
    private float m_AudioTime;
    private int m_CharacterCount;
    private bool m_SettingText;

    public bool HasShownAll { get { return !enabled; } }

    // --------------------------------------------------------------------

    private void Awake()
    {
        if (!m_AppearOnEnable)
            enabled = false;

        m_Text = GetComponent<TMPro.TextMeshProUGUI>();
    }

    // --------------------------------------------------------------------

    private void OnEnable()
    {
        if (m_AppearOnEnable && !m_SettingText)
            if (!m_Text) m_Text = GetComponent<TMPro.TextMeshProUGUI>();
        Show(m_Text.text);
    }

    // --------------------------------------------------------------------

    public void Show()
    {
        if (!m_Text) m_Text = GetComponent<TMPro.TextMeshProUGUI>();
        Show(m_Text.text);
    }

    // --------------------------------------------------------------------

    public void Show(string text)
    {
        if (!m_Text) m_Text = GetComponent<TMPro.TextMeshProUGUI>();
        m_CurrentTime = 0;
        m_AudioTime = 0;
        m_Text.text = text ?? string.Empty;
        m_Text.ForceMeshUpdate(true);
        m_CharacterCount = m_Text.textInfo.characterCount;
        m_Text.maxVisibleCharacters = 0;
        OnStartShowing?.Invoke();

        m_SettingText = true;
        enabled = true;
        m_SettingText = false;
    }

    // --------------------------------------------------------------------

    public void Clear()
    {
        if (!m_Text) m_Text = GetComponent<TMPro.TextMeshProUGUI>();
        m_Text.text = "";
        enabled = false;
    }

    // --------------------------------------------------------------------

    private void Update()
    {
        float delta = m_UseUnscaledTime ? Time.unscaledDeltaTime : Time.deltaTime;
        m_CurrentTime += delta;
        m_AudioTime += delta;
        if (m_TimePerCharacter > 0f && m_CurrentTime < m_TimePerCharacter) return;
        int advance = m_TimePerCharacter <= 0f ? m_CharacterCount : Mathf.FloorToInt(m_CurrentTime / m_TimePerCharacter);
        if (m_TimePerCharacter > 0f) m_CurrentTime -= advance * m_TimePerCharacter;
        m_Text.maxVisibleCharacters = Mathf.Min(m_CharacterCount, m_Text.maxVisibleCharacters + advance);
        int last = m_Text.maxVisibleCharacters - 1;
        // TMP character indices exclude rich-text markup and match visible glyphs.
        if (last >= 0 && m_AudioSource && m_CharacterClips != null && m_CharacterClips.Length > 0 &&
            m_AudioTime >= m_TimePerSound && !char.IsWhiteSpace(m_Text.textInfo.characterInfo[last].character))
        {
            m_AudioTime = 0f;
            AudioClip clip = m_CharacterClips[Random.Range(0, m_CharacterClips.Length)];
            if (clip) m_AudioSource.PlayOneShot(clip);
        }
        if (m_Text.maxVisibleCharacters >= m_CharacterCount) ShowAllText();
    }

    // --------------------------------------------------------------------

    public void ShowAllText()
    {
        if (HasShownAll) return;
        m_Text.maxVisibleCharacters = m_CharacterCount;
        enabled = false;
        OnShowAll?.Invoke();
    }
}