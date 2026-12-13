using System.Collections;
using UnityEngine;
using UnityEngine.Rendering;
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

    internal void StartNewGame(string sceneName)
    {
        if (!IsTransitioning) StartCoroutine(NewGameRoutine(sceneName));
    }

    private IEnumerator NewGameRoutine(string sceneName)
    {
        try
        {
            yield return LoadLevelRoutine(sceneName, true);
            if (IsTransitioning) yield return FinishTransition();
        }
        finally
        {
            if (IsTransitioning) CancelTransition();
        }
    }

    public IEnumerator LoadLevelRoutine(string sceneName, bool newGame = false)
    {
        if (IsTransitioning) yield break;
        if (string.IsNullOrWhiteSpace(sceneName) || !Application.CanStreamedLevelBeLoaded(sceneName))
        {
            Debug.LogError($"Scene is not available: {sceneName}");
            yield break;
        }

        IsTransitioning = true;
        GamePause.Acquire(this);
        if (!newGame) yield return Fade(fadeCanvas ? fadeCanvas : overlay, 0, 1);
        SetFade(overlay, 1);
        if (newGame) GameSession.BeginNewGame();
        else GameSession.Capture(SceneManager.GetActiveScene());
        yield return SceneManager.LoadSceneAsync(sceneName, LoadSceneMode.Single);
    }

    public IEnumerator FinishTransition()
    {
        // For a door, wait after the teleport so we warm the destination view.
        yield return WaitForSceneRendering();
        yield return Fade(overlay, 1, 0);
        CancelTransition();
    }

    private static IEnumerator WaitForSceneRendering()
    {
        if (SystemInfo.graphicsDeviceType == GraphicsDeviceType.Null) yield break;

        int lastRender = -1;
        void Rendered(ScriptableRenderContext context, Camera camera)
        {
            if (camera.cameraType == CameraType.Game && (!camera.targetTexture || camera == Camera.main))
                lastRender = Time.frameCount;
        }

        RenderPipelineManager.endCameraRendering += Rendered;
        try
        {
            int seen = -1;
            int readyFrames = 0;
            float quietTime = 0;
            GraphicsFence? fence = null;
            while (true)
            {
                yield return null;
#if UNITY_EDITOR
                if (UnityEditor.ShaderUtil.anythingCompiling)
                {
                    readyFrames = 0;
                    quietTime = 0;
                    fence = null;
                    seen = lastRender;
                    continue;
                }
#endif
                if (fence.HasValue)
                {
                    if (fence.Value.passed) break;
                    continue;
                }
                // A batch editor or a scene without a main camera may not present a Game view.
                if (lastRender == seen && !Application.isBatchMode && Camera.main &&
                    GraphicsSettings.currentRenderPipeline != null) continue;
                seen = lastRender;
                readyFrames++;
                quietTime += Time.unscaledDeltaTime;
                if (readyFrames < 3 || quietTime < .25f) continue;
                // D3D11 can report fence support without supporting async queue polling.
                if (!SystemInfo.supportsGraphicsFence || !SystemInfo.supportsAsyncCompute) break;
                fence = Graphics.CreateAsyncGraphicsFence();
            }
        }
        finally
        {
            RenderPipelineManager.endCameraRendering -= Rendered;
        }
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
