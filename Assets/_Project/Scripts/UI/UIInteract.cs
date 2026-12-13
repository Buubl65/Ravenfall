using System;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

/// Підказка на екрані, коли гравець навівся на об'єкт, з яким можна взаємодіяти.
/// Показує тільки іконку кнопки взаємодії.
public class UIInteract : MonoBehaviour, IInteractionPrompter
{
    [Serializable]
    public struct KeyIcon
    {
        [Tooltip("Шлях контролу, наприклад <Keyboard>/e або <Gamepad>/buttonSouth")]
        public string ControlPath;

        public Sprite Icon;
    }

    [SerializeField] private GameObject m_Panel;
    [SerializeField] private TextMeshProUGUI m_Text;

    [Header("Key hint")]
    [Tooltip("PlayerInput гравця - з нього береться дія та поточна схема керування")]
    [SerializeField] private PlayerInput m_PlayerInput;

    [SerializeField] private string m_ActionName = "Interact";

    [Tooltip("Image, в якому буде показана іконка кнопки")]
    [SerializeField] private Image m_KeyIcon;

    [SerializeField] private KeyIcon[] m_Icons;

    // --------------------------------------------------------------------

    private void Awake()
    {
        Debug.Assert(m_Panel, "UIInteract: не призначено m_Panel", gameObject);
        Debug.Assert(m_KeyIcon, "UIInteract: не призначено m_KeyIcon", gameObject);

        Hide();
    }

    // --------------------------------------------------------------------

    public void Show(string text)
    {
        m_Text.text = text;
        RefreshKeyHint();
        m_Panel.SetActive(true);
    }

    // --------------------------------------------------------------------

    public void Hide()
    {
        if (m_Panel) m_Panel.SetActive(false);
    }

    // --------------------------------------------------------------------

    private void RefreshKeyHint()
    {
        if (!m_PlayerInput)
        {
            SetKeyIcon(null);
            return;
        }

        InputAction action = m_PlayerInput.actions.FindAction(m_ActionName, false);

        if (action == null)
        {
            SetKeyIcon(null);
            return;
        }

        string scheme = m_PlayerInput.currentControlScheme;

        for (int i = 0; i < action.bindings.Count; i++)
        {
            InputBinding binding = action.bindings[i];

            if (binding.isComposite || binding.isPartOfComposite)
                continue;

            if (!string.IsNullOrEmpty(scheme) &&
                !string.IsNullOrEmpty(binding.groups) &&
                !binding.groups.Contains(scheme))
            {
                continue;
            }

            SetKeyIcon(FindIcon(binding.effectivePath));
            return;
        }

        SetKeyIcon(null);
    }

    // --------------------------------------------------------------------

    private Sprite FindIcon(string controlPath)
    {
        if (m_Icons == null)
            return null;

        foreach (var entry in m_Icons)
        {
            if (string.Equals(
                entry.ControlPath,
                controlPath,
                StringComparison.OrdinalIgnoreCase))
            {
                return entry.Icon;
            }
        }

        return null;
    }

    // --------------------------------------------------------------------

    private void SetKeyIcon(Sprite icon)
    {
        bool hasIcon = icon != null;

        if (m_KeyIcon)
        {
            m_KeyIcon.sprite = icon;
            m_KeyIcon.gameObject.SetActive(hasIcon);
        }
    }
}
