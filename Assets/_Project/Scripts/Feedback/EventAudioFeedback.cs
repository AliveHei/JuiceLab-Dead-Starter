using UnityEngine;

/// <summary>
/// Improvement 3 - Event-based audio.
/// Three distinct sounds: paddle contact (low thock), brick destruction (bright pop whose
/// pitch rises with the combo), ball loss (descending sweep). Clips live in
/// Assets/_Project/Resources/Feedback. Volumes are balanced so repeated events stay even,
/// and a tiny minimum gap stops bursts of brick sounds from stacking into distortion.
/// </summary>
public class EventAudioFeedback : MonoBehaviour
{
    [Header("Clips (auto-loaded from Resources/Feedback if empty)")]
    [SerializeField] private AudioClip paddleClip;
    [SerializeField] private AudioClip brickClip;
    [SerializeField] private AudioClip lossClip;

    [Header("Mix")]
    [Range(0f, 1f)] [SerializeField] private float paddleVolume = 0.55f;
    [Range(0f, 1f)] [SerializeField] private float brickVolume = 0.45f;
    [Range(0f, 1f)] [SerializeField] private float lossVolume = 0.8f;
    [SerializeField] private float minGap = 0.03f;
    [SerializeField] private float comboPitchStep = 0.04f;
    [SerializeField] private int comboPitchMax = 10;

    [Header("Debug")]
    [Tooltip("Tick to test the muted version: visual feedback must still be clear.")]
    [SerializeField] private bool mute;

    private AudioSource source;
    private float lastPaddle = -1f, lastBrick = -1f;

    private void Awake()
    {
        if (paddleClip == null) paddleClip = Resources.Load<AudioClip>("Feedback/paddle");
        if (brickClip == null) brickClip = Resources.Load<AudioClip>("Feedback/brick");
        if (lossClip == null) lossClip = Resources.Load<AudioClip>("Feedback/loss");

        source = gameObject.AddComponent<AudioSource>();
        source.playOnAwake = false;
        source.spatialBlend = 0f;
    }

    private void OnEnable()
    {
        GameEvents.BallHitPaddle += OnPaddle;
        GameEvents.BrickDestroyed += OnBrick;
        GameEvents.BallLost += OnLoss;
    }

    private void OnDisable()
    {
        GameEvents.BallHitPaddle -= OnPaddle;
        GameEvents.BrickDestroyed -= OnBrick;
        GameEvents.BallLost -= OnLoss;
    }

    private void Update()
    {
        if (source != null) source.mute = mute;
    }

    private void OnPaddle(ImpactInfo info)
    {
        if (Time.unscaledTime - lastPaddle < minGap) return;
        lastPaddle = Time.unscaledTime;
        Play(paddleClip, paddleVolume, Random.Range(0.97f, 1.03f));
    }

    private void OnBrick(ImpactInfo info)
    {
        if (Time.unscaledTime - lastBrick < minGap) return;
        lastBrick = Time.unscaledTime;
        float pitch = 1f + Mathf.Min(info.Combo, comboPitchMax) * comboPitchStep + Random.Range(-0.02f, 0.02f);
        Play(brickClip, brickVolume, pitch);
    }

    private void OnLoss() => Play(lossClip, lossVolume, 1f);

    private void Play(AudioClip clip, float volume, float pitch)
    {
        if (clip == null || source == null) return;
        source.pitch = pitch;
        source.PlayOneShot(clip, volume);
    }
}
