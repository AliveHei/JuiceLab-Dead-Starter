using TMPro;
using UnityEngine;

/// <summary>
/// Visual cue for ball loss (so the event is clear even with audio muted):
/// the LIVES text flashes red and punches in size, then returns to normal.
/// </summary>
public class LifeLossFeedback : MonoBehaviour
{
    [SerializeField] private float punchScale = 0.5f;
    [SerializeField] private float duration = 0.5f;
    [SerializeField] private Color flashColor = new Color(1f, 0.25f, 0.25f, 1f);
    [SerializeField] private AnimationCurve curve = new AnimationCurve(
        new Keyframe(0f, 0f), new Keyframe(0.15f, 1f), new Keyframe(0.6f, 0.6f), new Keyframe(1f, 0f));

    private TMP_Text livesText;
    private Vector3 baseScale;
    private Color baseColor;
    private float t = 1f;

    private void Awake()
    {
        GameObject go = GameObject.Find("LivesText");
        if (go != null) livesText = go.GetComponent<TMP_Text>();
        if (livesText != null)
        {
            baseScale = livesText.rectTransform.localScale;
            baseColor = livesText.color;
        }
    }

    private void OnEnable() => GameEvents.BallLost += OnBallLost;

    private void OnDisable()
    {
        GameEvents.BallLost -= OnBallLost;
        if (livesText != null)
        {
            livesText.rectTransform.localScale = baseScale;
            livesText.color = baseColor;
        }
        t = 1f;
    }

    private void OnBallLost() => t = 0f;

    private void Update()
    {
        if (livesText == null || t >= 1f) return;

        t = Mathf.Min(1f, t + Time.deltaTime / duration);
        float a = t >= 1f ? 0f : curve.Evaluate(t);
        livesText.rectTransform.localScale = baseScale * (1f + punchScale * a);
        livesText.color = Color.Lerp(baseColor, flashColor, a);
    }
}
