using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class CrossSceneController : MonoBehaviour
{
    public static CrossSceneController Instance { get; private set; }

    [Header("Fade")]
    [SerializeField] private CanvasGroup fadeCanvas;
    [SerializeField, Min(0)] private float fadeDuration = .5f;
    private CanvasGroup overlay;
    public bool IsTransitioning { get; private set; }

    // The authored component can live on a child of Core or even on level geometry.
    // Only the dedicated runner and its overlay survive the level change.
    private void Awake()
    {
        if (Instance == this) return;
        var runner = Ensure();
        runner.fadeDuration = fadeDuration;
        if (fadeCanvas)
        {
            runner.fadeCanvas = fadeCanvas;
            SetFade(fadeCanvas, 0);
        }
    }

    internal static CrossSceneController Ensure()
    {
        if (Instance) return Instance;
        var host = new GameObject("Level transition");
        host.SetActive(false);
        DontDestroyOnLoad(host);
        Instance = host.AddComponent<CrossSceneController>();
        host.SetActive(true);
        Instance.overlay = CreateOverlay(host.transform);
        return Instance;
    }

    private static CanvasGroup CreateOverlay(Transform parent)
    {
        var canvas = new GameObject("Fade", typeof(Canvas), typeof(CanvasGroup), typeof(GraphicRaycaster));
        canvas.transform.SetParent(parent, false);
        var screen = canvas.GetComponent<Canvas>();
        screen.renderMode = RenderMode.ScreenSpaceOverlay;
        screen.sortingOrder = short.MaxValue;
        var image = new GameObject("Black", typeof(Image)).GetComponent<Image>();
        image.transform.SetParent(canvas.transform, false);
        image.color = Color.black;
        image.rectTransform.anchorMin = Vector2.zero;
        image.rectTransform.anchorMax = Vector2.one;
        image.rectTransform.offsetMin = image.rectTransform.offsetMax = Vector2.zero;
        var group = canvas.GetComponent<CanvasGroup>();
        SetFade(group, 0);
        return group;
    }

    private void OnDestroy()
    {
        if (Instance == this) Instance = null;
    }

    private void OnDisable()
    {
        if (Instance != this) return;
        StopAllCoroutines();
        CancelTransition();
    }

    public void CancelTransition()
    {
        IsTransitioning = false;
        GamePause.Release(this);
        SetFade(overlay, 0);
        SetFade(fadeCanvas, 0);
    }

    public IEnumerator LoadLevelRoutine(string sceneName)
    {
        if (IsTransitioning) yield break;
        if (string.IsNullOrWhiteSpace(sceneName) || !Application.CanStreamedLevelBeLoaded(sceneName))
        {
            Debug.LogError($"Scene is not available: {sceneName}");
            yield break;
        }

        IsTransitioning = true;
        GamePause.Acquire(this);
        yield return Fade(fadeCanvas ? fadeCanvas : overlay, 0, 1);
        SetFade(overlay, 1);
        GameSession.Capture(SceneManager.GetActiveScene());
        yield return SceneManager.LoadSceneAsync(sceneName, LoadSceneMode.Single);
    }

    public IEnumerator FinishTransition()
    {
        yield return Fade(overlay, 1, 0);
        CancelTransition();
    }

    private IEnumerator Fade(CanvasGroup group, float from, float to)
    {
        for (float t = 0; t < fadeDuration; t += Time.unscaledDeltaTime)
        {
            SetFade(group, Mathf.Lerp(from, to, t / fadeDuration));
            yield return null;
        }
        SetFade(group, to);
    }

    private static void SetFade(CanvasGroup group, float alpha)
    {
        if (!group) return;
        group.alpha = alpha;
        group.blocksRaycasts = alpha > 0;
    }
}
