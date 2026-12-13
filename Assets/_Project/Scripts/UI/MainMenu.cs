using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public sealed class MainMenu : MonoBehaviour
{
    [Header("New game")]
    [SerializeField] private string firstLevel = "S_PrototypeLevel2";
    [Header("Prologue")]
    [SerializeField, TextArea(2, 5)] private string[] pages =
    {
        "Ітан Вейл не бачив Мію вже вісім років.",
        "Тієї ночі хтось постукав у двері. На порозі лежав лист від Мії.\nНа штемпелі стояла сьогоднішня дата.",
        "У конверті була фотографія. Мія зовсім не змінилася.\nНа звороті її рукою було написано «Я чекатиму».",
        "Ітан повернувся до Рейвенфолла.\nКрізь туман він ледве розгледів порожню вулицю."
    };
    [SerializeField, Min(.1f)] private float secondsPerPage = 4.5f;
    [SerializeField, Min(0)] private float fadeSeconds = .65f;

    [Header("Scene references")]
    [SerializeField] private CanvasGroup menu;
    [SerializeField] private Button startButton;
    [SerializeField] private CanvasGroup blackout;
    [SerializeField] private TMP_Text story;
    private bool playing, advance, skip;

    private void Awake()
    {
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        blackout.alpha = 0;
        blackout.blocksRaycasts = false;
        story.alpha = 0;
        startButton.onClick.AddListener(StartGame);
    }

    private void Update()
    {
        var keys = Keyboard.current;
        var pad = Gamepad.current;
        bool confirm = keys != null && (keys.enterKey.wasPressedThisFrame || keys.spaceKey.wasPressedThisFrame)
            || pad != null && pad.buttonSouth.wasPressedThisFrame;
        if (!playing)
        {
            if (confirm) StartGame();
            return;
        }
        if (confirm || Mouse.current?.leftButton.wasPressedThisFrame == true) advance = true;
        if (keys?.escapeKey.wasPressedThisFrame == true || pad?.startButton.wasPressedThisFrame == true)
            skip = true;
    }

    public void StartGame()
    {
        if (playing) return;
        if (!Application.CanStreamedLevelBeLoaded(firstLevel) || firstLevel == gameObject.scene.name)
        {
            Debug.LogError($"Check MainMenu First Level and Scene List: {firstLevel}", this);
            return;
        }
        playing = true;
        menu.interactable = false;
        blackout.blocksRaycasts = true;
        Cursor.visible = false;
        StartCoroutine(PlayIntro());
    }

    private IEnumerator PlayIntro()
    {
        for (float t = 0; t < fadeSeconds && !skip; t += Time.unscaledDeltaTime)
        {
            blackout.alpha = Mathf.SmoothStep(0, 1, t / fadeSeconds);
            yield return null;
        }
        blackout.alpha = 1;
        menu.gameObject.SetActive(false);
        foreach (string page in pages)
        {
            if (skip) break;
            if (string.IsNullOrWhiteSpace(page)) continue;
            advance = false;
            story.text = page;
            yield return FadeText(0, 1);
            for (float t = 0; t < secondsPerPage && !advance && !skip; t += Time.unscaledDeltaTime)
                yield return null;
            yield return FadeText(1, 0);
        }
        story.alpha = 0;
        // The menu and its own blackout are destroyed when the new scene activates.
        CrossSceneController.Ensure().StartNewGame(firstLevel);
    }

    private IEnumerator FadeText(float from, float to)
    {
        for (float t = 0; t < fadeSeconds && !skip; t += Time.unscaledDeltaTime)
        {
            story.alpha = Mathf.SmoothStep(from, to, t / fadeSeconds);
            yield return null;
        }
        story.alpha = to;
    }
}
