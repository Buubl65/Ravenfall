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

    public IEnumerator LoadLevelRoutine(string sceneName)
    {
        if (isTransitioning)
            yield break;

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
            time += Time.deltaTime;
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
            time += Time.deltaTime;
            fadeCanvas.alpha = 1f - Mathf.Clamp01(time / fadeDuration);
            yield return null;
        }

        fadeCanvas.alpha = 0f;
        fadeCanvas.blocksRaycasts = false;
    }
}
