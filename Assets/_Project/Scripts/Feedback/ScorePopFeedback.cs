using TMPro;
using UnityEngine;

/// <summary>
/// Improvement 4 - Score animation.
/// When points are added the score text pops up in size and flashes a highlight colour,
/// then returns to normal. While enabled it takes over writing the score text
/// (HUD.ScoreHandledExternally = true) and always writes the CURRENT score, so rapid brick
/// hits can never show a stale number. When disabled it gives ownership back to the HUD
/// and calls RefreshScore().
/// </summary>
public class ScorePopFeedback : MonoBehaviour
{
    [SerializeField] private float popScale = 0.45f;
    [SerializeField] private float duration = 0.30f;
    [SerializeField] private Color flashColor = new Color(1f, 0.85f, 0.25f, 1f);
    [SerializeField] private AnimationCurve curve = new AnimationCurve(
        new Keyframe(0f, 0f), new Keyframe(0.2f, 1f), new Keyframe(1f, 0f));

    private HUD hud;
    private TMP_Text scoreText;
    private Vector3 baseScale;
    private Color baseColor;
    private float t = 1f;

    private void Awake()
    {
        hud = FindFirstObjectByType<HUD>();
        GameObject go = GameObject.Find("ScoreText");
        if (go != null) scoreText = go.GetComponent<TMP_Text>();
        if (scoreText != null)
        {
            baseScale = scoreText.rectTransform.localScale;
            baseColor = scoreText.color;
        }
    }

    private void OnEnable()
    {
        if (hud != null) hud.ScoreHandledExternally = true;
        GameEvents.ScoreChanged += OnScoreChanged;
    }

    private void OnDisable()
    {
        GameEvents.ScoreChanged -= OnScoreChanged;
        if (scoreText != null)
        {
            scoreText.rectTransform.localScale = baseScale;
            scoreText.color = baseColor;
        }
        if (hud != null)
        {
            hud.ScoreHandledExternally = false;
            hud.RefreshScore();
        }
        t = 1f;
    }

    private void OnScoreChanged(int score)
    {
        if (scoreText == null) return;
        scoreText.text = $"SCORE {score}";   // always the real, current score
        t = 0f;                              // restart (not stack) the pop
    }

    private void Update()
    {
        if (scoreText == null || t >= 1f) return;

        t = Mathf.Min(1f, t + Time.deltaTime / duration);
        float a = t >= 1f ? 0f : curve.Evaluate(t);
        scoreText.rectTransform.localScale = baseScale * (1f + popScale * a);
        scoreText.color = Color.Lerp(baseColor, flashColor, a);
    }
}
