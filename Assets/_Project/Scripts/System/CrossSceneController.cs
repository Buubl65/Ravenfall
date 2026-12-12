using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

public class CrossSceneController : MonoBehaviour
{
    public static CrossSceneController Instance { get; private set; }

    [Header("Fade")]
    [SerializeField] private CanvasGroup fadeCanvas;
    [SerializeField] private float fadeDuration = 0.5f;

    private bool isTransitioning;
    public bool IsTransitioning => isTransitioning;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    private void OnDestroy() { if (Instance == this) Instance = null; }

    private void OnDisable()
    {
        StopAllCoroutines();
        CancelTransition();
    }

    // Also used by the persistent operation's finally block on cancellation.
    public void CancelTransition()
    {
        isTransitioning = false;
        if (fadeCanvas)
        {
            fadeCanvas.alpha = 0f;
            fadeCanvas.blocksRaycasts = false;
        }
    }

    public IEnumerator LoadLevelRoutine(string sceneName)
    {
        if (isTransitioning)
            yield break;

        if (string.IsNullOrWhiteSpace(sceneName) || !Application.CanStreamedLevelBeLoaded(sceneName))
        {
            Debug.LogError($"Scene is not available: {sceneName}", this);
            yield break;
        }
        isTransitioning = true;

        yield return FadeToBlack();

        AsyncOperation load = SceneManager.LoadSceneAsync(sceneName);

        if (load == null)
        {
            Debug.LogError($"Не вдалося завантажити сцену: {sceneName}");
            isTransitioning = false;
            yield break;
        }

        while (!load.isDone)
            yield return null;

        yield return null;
    }

    public IEnumerator FinishTransition()
    {
        yield return FadeFromBlack();
        isTransitioning = false;
    }

    private IEnumerator FadeToBlack()
    {
        if (fadeCanvas == null)
            yield break;

        fadeCanvas.blocksRaycasts = true;

        float time = 0f;

        while (time < fadeDuration)
        {
            time += Time.unscaledDeltaTime;
            fadeCanvas.alpha = Mathf.Clamp01(time / fadeDuration);
            yield return null;
        }

        fadeCanvas.alpha = 1f;
    }

    private IEnumerator FadeFromBlack()
    {
        if (fadeCanvas == null)
            yield break;

        float time = 0f;

        while (time < fadeDuration)
        {
            time += Time.unscaledDeltaTime;
            fadeCanvas.alpha = 1f - Mathf.Clamp01(time / fadeDuration);
            yield return null;
        }

        fadeCanvas.alpha = 0f;
        fadeCanvas.blocksRaycasts = false;
    }
}
