using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

/// <summary>
/// EXTRA (not part of the assessed Before/After comparison).
/// When the last life is lost, the game pauses and shows GAME OVER with the final score and
/// a RESTART button (or press R / Space). Restart rebuilds the bricks and relaunches the ball.
/// Built without editing gameplay scripts: it detects game over from GameEvents (lives jump
/// back up to the starting value) and builds its own UI at runtime.
/// </summary>
public class GameOverScreen : MonoBehaviour
{
    private GameObject panel;
    private TMP_Text scoreLabel;
    private int previousLives = -1;
    private int lastScore;
    private bool showing;

    private void Start()
    {
        if (GameManager.Instance != null) previousLives = GameManager.Instance.Lives;
        BuildUI();
        panel.SetActive(false);
    }

    private void OnEnable()
    {
        GameEvents.ScoreChanged += OnScoreChanged;
        GameEvents.LivesChanged += OnLivesChanged;
    }

    private void OnDisable()
    {
        GameEvents.ScoreChanged -= OnScoreChanged;
        GameEvents.LivesChanged -= OnLivesChanged;
        if (showing) Time.timeScale = 1f;
    }

    private void OnScoreChanged(int score)
    {
        if (score > 0) lastScore = score;   // the reset to 0 happens before LivesChanged
    }

    private void OnLivesChanged(int lives)
    {
        // GameManager resets lives to the starting value after the last life is lost.
        bool gameOver = previousLives > 0 && lives > previousLives;
        previousLives = lives;
        if (gameOver) Show();
    }

    private void Show()
    {
        showing = true;
        scoreLabel.text = $"FINAL SCORE  {lastScore}";
        panel.SetActive(true);
        Time.timeScale = 0f;
    }

    private void Update()
    {
        if (showing && (Input.GetKeyDown(KeyCode.R) || Input.GetKeyDown(KeyCode.Space)))
            Restart();
    }

    public void Restart()
    {
        if (!showing) return;
        showing = false;
        Time.timeScale = 1f;
        panel.SetActive(false);

        foreach (Brick brick in FindObjectsByType<Brick>(FindObjectsSortMode.None))
            Destroy(brick.gameObject);

        LevelBuilder builder = FindFirstObjectByType<LevelBuilder>();
        if (builder != null) builder.Build();

        lastScore = 0;
        if (GameManager.Instance != null) GameManager.Instance.ResetCombo();
        Ball ball = FindFirstObjectByType<Ball>();
        if (ball != null) ball.Launch();
    }

    private void BuildUI()
    {
        if (FindFirstObjectByType<EventSystem>() == null)
        {
            var es = new GameObject("EventSystem", typeof(EventSystem), typeof(StandaloneInputModule));
            es.transform.SetParent(transform, false);
        }

        var canvasGo = new GameObject("GameOverCanvas");
        canvasGo.transform.SetParent(transform, false);
        var canvas = canvasGo.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 100;
        var scaler = canvasGo.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920f, 1080f);
        canvasGo.AddComponent<GraphicRaycaster>();
        panel = canvasGo;

        var dim = NewChild("Dim", canvasGo.transform);
        Stretch(dim);
        dim.AddComponent<Image>().color = new Color(0f, 0f, 0f, 0.75f);

        CreateLabel("Title", canvasGo.transform, "GAME OVER", 150, new Vector2(0f, 180f), new Color(1f, 0.35f, 0.4f));
        scoreLabel = CreateLabel("Score", canvasGo.transform, "FINAL SCORE  0", 64, new Vector2(0f, 40f), Color.white);
        CreateLabel("Hint", canvasGo.transform, "Press R or Space to restart", 36, new Vector2(0f, -250f), new Color(1f, 1f, 1f, 0.6f));

        var buttonGo = NewChild("RestartButton", canvasGo.transform);
        var rt = buttonGo.GetComponent<RectTransform>();
        rt.anchorMin = rt.anchorMax = rt.pivot = new Vector2(0.5f, 0.5f);
        rt.sizeDelta = new Vector2(420f, 110f);
        rt.anchoredPosition = new Vector2(0f, -110f);
        var img = buttonGo.AddComponent<Image>();
        img.color = new Color(1f, 0.7f, 0.2f);
        var button = buttonGo.AddComponent<Button>();
        button.targetGraphic = img;
        button.onClick.AddListener(Restart);
        CreateLabel("Label", buttonGo.transform, "RESTART", 60, Vector2.zero, new Color(0.1f, 0.1f, 0.15f));
    }

    private static GameObject NewChild(string name, Transform parent)
    {
        var go = new GameObject(name, typeof(RectTransform));
        go.transform.SetParent(parent, false);
        return go;
    }

    private static void Stretch(GameObject go)
    {
        var rt = go.GetComponent<RectTransform>();
        rt.anchorMin = Vector2.zero;
        rt.anchorMax = Vector2.one;
        rt.offsetMin = rt.offsetMax = Vector2.zero;
    }

    private static TMP_Text CreateLabel(string name, Transform parent, string text, float size, Vector2 pos, Color color)
    {
        var go = NewChild(name, parent);
        var rt = go.GetComponent<RectTransform>();
        rt.anchorMin = rt.anchorMax = rt.pivot = new Vector2(0.5f, 0.5f);
        rt.sizeDelta = new Vector2(1400f, size * 1.4f);
        rt.anchoredPosition = pos;
        var label = go.AddComponent<TextMeshProUGUI>();
        label.text = text;
        label.fontSize = size;
        label.alignment = TextAlignmentOptions.Center;
        label.color = color;
        label.raycastTarget = false;
        return label;
    }
}
