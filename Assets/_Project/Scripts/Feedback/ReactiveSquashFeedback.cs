using UnityEngine;

/// <summary>
/// Improvement 2 - Reactive animation.
/// Paddle: squashes, stretches sideways and recoils slightly on ball contact.
/// Ball: squashes along the surface it just hit.
/// Only the VISUAL child transforms are animated - colliders and Rigidbodies are never touched.
/// The scale is computed from a curve each frame (not accumulated), so repeated hits can
/// never leave a permanent distortion; it snaps back to the exact original when finished.
/// </summary>
public class ReactiveSquashFeedback : MonoBehaviour
{
    [Header("Paddle")]
    [SerializeField] private float paddleSquash = 0.35f;
    [SerializeField] private float paddleStretch = 0.12f;
    [SerializeField] private float paddleRecoil = 0.08f;
    [SerializeField] private float paddleDuration = 0.22f;

    [Header("Ball")]
    [SerializeField] private float ballSquash = 0.30f;
    [SerializeField] private float ballDuration = 0.16f;

    [Tooltip("0 -> attack, overshoot, settle. Evaluated over normalized time.")]
    [SerializeField] private AnimationCurve curve = new AnimationCurve(
        new Keyframe(0f, 0f), new Keyframe(0.18f, 1f), new Keyframe(0.55f, -0.2f), new Keyframe(1f, 0f));

    private Transform paddleVisual;
    private Vector3 paddleBaseScale, paddleBasePos;
    private float paddleT = 1f;

    private Transform ballVisual;
    private Vector3 ballBaseScale;
    private float ballT = 1f;
    private bool ballHorizontalSurface = true;   // true: hit floor/ceiling-like surface

    private void Awake()
    {
        Paddle paddle = FindFirstObjectByType<Paddle>();
        if (paddle != null)
        {
            var sr = paddle.GetComponentInChildren<SpriteRenderer>();
            if (sr != null)
            {
                paddleVisual = sr.transform;
                paddleBaseScale = paddleVisual.localScale;
                paddleBasePos = paddleVisual.localPosition;
            }
        }

        Ball ball = FindFirstObjectByType<Ball>();
        if (ball != null)
        {
            var sr = ball.GetComponentInChildren<SpriteRenderer>();
            if (sr != null)
            {
                ballVisual = sr.transform;
                ballBaseScale = ballVisual.localScale;
            }
        }
    }

    private void OnEnable()
    {
        GameEvents.BallHitPaddle += OnHitPaddle;
        GameEvents.BallHitWall += OnHitWall;
    }

    private void OnDisable()
    {
        GameEvents.BallHitPaddle -= OnHitPaddle;
        GameEvents.BallHitWall -= OnHitWall;
        ResetVisuals();
    }

    private void OnHitPaddle(ImpactInfo info)
    {
        paddleT = 0f;
        StartBall(info.Normal);
    }

    private void OnHitWall(ImpactInfo info) => StartBall(info.Normal);

    private void StartBall(Vector2 normal)
    {
        ballT = 0f;
        ballHorizontalSurface = Mathf.Abs(normal.y) >= Mathf.Abs(normal.x);
    }

    private void Update()
    {
        if (paddleVisual != null && paddleT < 1f)
        {
            paddleT = Mathf.Min(1f, paddleT + Time.deltaTime / paddleDuration);
            float a = paddleT >= 1f ? 0f : curve.Evaluate(paddleT);
            paddleVisual.localScale = new Vector3(
                paddleBaseScale.x * (1f + paddleStretch * a),
                paddleBaseScale.y * (1f - paddleSquash * a),
                paddleBaseScale.z);
            paddleVisual.localPosition = paddleBasePos + Vector3.down * (paddleRecoil * a);
        }

        if (ballVisual != null && ballT < 1f)
        {
            ballT = Mathf.Min(1f, ballT + Time.deltaTime / ballDuration);
            float a = ballT >= 1f ? 0f : curve.Evaluate(ballT);
            float squash = 1f - ballSquash * a;
            float stretch = 1f + ballSquash * a * 0.8f;
            ballVisual.localScale = ballHorizontalSurface
                ? new Vector3(ballBaseScale.x * stretch, ballBaseScale.y * squash, ballBaseScale.z)
                : new Vector3(ballBaseScale.x * squash, ballBaseScale.y * stretch, ballBaseScale.z);
        }
    }

    private void ResetVisuals()
    {
        if (paddleVisual != null)
        {
            paddleVisual.localScale = paddleBaseScale;
            paddleVisual.localPosition = paddleBasePos;
        }
        if (ballVisual != null) ballVisual.localScale = ballBaseScale;
        paddleT = ballT = 1f;
    }
}
