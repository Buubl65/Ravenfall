using UnityEngine;
using UnityEngine.UI;
using TMPro;

/// Попап "підібрано предмет". Скрипт висить на КОРЕНІ префаба UI предмета (як UIItem в оригіналі):
/// в Awake підписується на підбір і сам себе вимикає, а при підборі вмикається знову.
/// Екземпляр префаба має бути АКТИВНИМ на старті сцени, інакше Awake не виконається.
public class UiItemPickUp : MonoBehaviour
{
    [SerializeField] private Image m_Image;
    [SerializeField] private GameObject m_InfoPanel;
    [SerializeField] private TextMeshProUGUI m_Text;

    [Header("Input")]
    [SerializeField] private UIInput m_Input;

    [Header("Settings")]
    [SerializeField] private bool m_PauseGame = true;

    [Header("Audio")]
    [SerializeField] private AudioClip m_ShowClip;
    [SerializeField] private AudioClip m_CloseClip;

    private int m_ShownFrame;

    // --------------------------------------------------------------------

    private void Awake()
    {
        Debug.Assert(m_Input, "UiItemPickUp: не призначено m_Input", gameObject);
        Debug.Assert(m_Image, "UiItemPickUp: не призначено m_Image", gameObject);
        Debug.Assert(m_InfoPanel, "UiItemPickUp: не призначено m_InfoPanel", gameObject);
        Debug.Assert(m_Text, "UiItemPickUp: не призначено m_Text", gameObject);

        PickupItem.ItemPickedUp += OnItemPickedUp;
        gameObject.SetActive(false);
    }

    // --------------------------------------------------------------------

    private void OnDisable()
    {
        if (m_Input) m_Input.ReleaseUI(this);
        GamePause.Release(this);
    }

    private void OnDestroy()
    {
        PickupItem.ItemPickedUp -= OnItemPickedUp;
    }

    // --------------------------------------------------------------------

    private void OnItemPickedUp(ItemData item)
    {
        Show(item);
    }

    // --------------------------------------------------------------------

    public void Show(ItemData item)
    {
        if (item == null)
            return;

        if (m_Image)
        {
            m_Image.sprite = item.Icon;
            m_Image.gameObject.SetActive(item.Icon != null);
        }

        if (m_InfoPanel)
            m_InfoPanel.SetActive(true);

        if (m_Text)
            m_Text.text = item.ItemName;

        // Перемикаємо Action Map на UI (це ж скидає старі натискання)
        if (m_Input)
            m_Input.AcquireUI(this);
        m_ShownFrame = Time.frameCount;

        if (m_PauseGame)
            GamePause.Acquire(this);

        gameObject.SetActive(true);
        PlayClip(m_ShowClip);
    }

    // --------------------------------------------------------------------

    private void Update()
    {
        if (!m_Input || !m_Input.IsUIOwner(this) || Time.frameCount == m_ShownFrame)
            return;

        if (m_Input.IsConfirmDown() || m_Input.IsCancelDown())
            Hide();
    }

    // --------------------------------------------------------------------

    public void Hide()
    {
        if (m_Input)
            m_Input.ReleaseUI(this);

        if (m_PauseGame)
            GamePause.Release(this);

        gameObject.SetActive(false);
        PlayClip(m_CloseClip);
    }

    // --------------------------------------------------------------------

    private void PlayClip(AudioClip clip)
    {
        if (clip != null && Camera.main != null)
            AudioSource.PlayClipAtPoint(clip, Camera.main.transform.position);
    }
}