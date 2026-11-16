using System.Collections;
using UnityEngine;

/// <summary>
/// Improvement 5 - Additional technique: ball trail.
/// A fading, tapering trail follows the ball so its speed and direction are easy to read.
/// When the ball is lost and relaunched from the start position the trail is cleared so
/// it never draws a streak across the screen.
/// </summary>
public class BallTrailFeedback : MonoBehaviour
{
    [SerializeField] private float trailTime = 0.22f;
    [SerializeField] private float widthFactor = 0.85f;
    [Range(0f, 1f)] [SerializeField] private float startAlpha = 0.55f;

    private TrailRenderer trail;

    private void Awake()
    {
        Ball ball = FindFirstObjectByType<Ball>();
        if (ball == null) return;

        var sr = ball.GetComponentInChildren<SpriteRenderer>();
        float diameter = sr != null ? sr.bounds.size.x : 0.4f;
        Color c = sr != null ? sr.color : Color.white;

        var go = new GameObject("BallTrail");
        go.transform.SetParent(ball.transform, false);
        trail = go.AddComponent<TrailRenderer>();
        trail.sharedMaterial = FeedbackAssets.SpriteMaterial;
        trail.time = trailTime;
        trail.minVertexDistance = 0.04f;
        trail.numCapVertices = 4;
        trail.widthMultiplier = diameter * widthFactor;
        trail.widthCurve = AnimationCurve.Linear(0f, 1f, 1f, 0f);
        trail.sortingOrder = -1;

        var gradient = new Gradient();
        gradient.SetKeys(
            new[] { new GradientColorKey(c, 0f), new GradientColorKey(c, 1f) },
            new[] { new GradientAlphaKey(startAlpha, 0f), new GradientAlphaKey(0f, 1f) });
        trail.colorGradient = gradient;
    }

    private void OnEnable() => GameEvents.BallLost += OnBallLost;
    private void OnDisable() => GameEvents.BallLost -= OnBallLost;

    private void OnBallLost()
    {
        if (trail != null) StartCoroutine(ClearTrail());
    }

    private IEnumerator ClearTrail()
    {
        trail.emitting = false;   // ball is about to teleport back to its start
        trail.Clear();
        yield return null;
        trail.Clear();
        trail.emitting = true;
    }
}
