using UnityEngine;

/// <summary>
/// Improvement 1 - Brick impact effect.
/// When a brick is destroyed: a burst of square debris in the brick's colour plus a
/// short "ghost" flash where the brick was. Uses ONE reused ParticleSystem and a small
/// ghost pool, so repeated hits never pile up objects. Particles live under ~0.6 s.
/// </summary>
public class BrickImpactFeedback : MonoBehaviour
{
    [Header("Debris particles")]
    [SerializeField] private int particleCount = 14;
    [SerializeField] private Vector2 speedRange = new Vector2(2.5f, 6.5f);
    [SerializeField] private Vector2 sizeRange = new Vector2(0.07f, 0.17f);
    [SerializeField] private Vector2 lifetimeRange = new Vector2(0.35f, 0.6f);
    [SerializeField] private float gravity = 1.5f;

    [Header("Ghost flash")]
    [SerializeField] private float ghostDuration = 0.14f;
    [SerializeField] private float ghostGrow = 1.25f;

    private ParticleSystem ps;

    private class Ghost
    {
        public Transform transform;
        public SpriteRenderer renderer;
        public float age = -1f;
        public Color color;
        public Vector2 size;
    }

    private readonly Ghost[] ghosts = new Ghost[8];
    private int nextGhost;

    private void Awake()
    {
        BuildParticleSystem();
        for (int i = 0; i < ghosts.Length; i++) ghosts[i] = BuildGhost(i);
    }

    private void OnEnable() => GameEvents.BrickDestroyed += OnBrickDestroyed;
    private void OnDisable() => GameEvents.BrickDestroyed -= OnBrickDestroyed;

    private void BuildParticleSystem()
    {
        var go = new GameObject("BrickDebris");
        go.transform.SetParent(transform, false);
        ps = go.AddComponent<ParticleSystem>();
        ps.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);

        var main = ps.main;
        main.loop = true;
        main.playOnAwake = false;
        main.simulationSpace = ParticleSystemSimulationSpace.World;
        main.gravityModifier = gravity;
        main.maxParticles = 400;
        main.startLifetime = lifetimeRange.y;
        main.startSize = sizeRange.y;

        var emission = ps.emission;
        emission.enabled = true;
        emission.rateOverTime = 0f;

        var shape = ps.shape;
        shape.enabled = false;

        var sizeOverLifetime = ps.sizeOverLifetime;
        sizeOverLifetime.enabled = true;
        sizeOverLifetime.size = new ParticleSystem.MinMaxCurve(1f, AnimationCurve.Linear(0f, 1f, 1f, 0f));

        var colorOverLifetime = ps.colorOverLifetime;
        colorOverLifetime.enabled = true;
        var gradient = new Gradient();
        gradient.SetKeys(
            new[] { new GradientColorKey(Color.white, 0f), new GradientColorKey(Color.white, 1f) },
            new[] { new GradientAlphaKey(1f, 0f), new GradientAlphaKey(1f, 0.6f), new GradientAlphaKey(0f, 1f) });
        colorOverLifetime.color = gradient;

        var rend = go.GetComponent<ParticleSystemRenderer>();
        rend.sharedMaterial = FeedbackAssets.SpriteMaterial;
        rend.sortingOrder = 10;

        ps.Play();
    }

    private Ghost BuildGhost(int index)
    {
        var go = new GameObject("BrickGhost_" + index);
        go.transform.SetParent(transform, false);
        var sr = go.AddComponent<SpriteRenderer>();
        sr.sprite = FeedbackAssets.White;
        sr.sharedMaterial = FeedbackAssets.SpriteMaterial;
        sr.sortingOrder = 5;
        go.SetActive(false);
        return new Ghost { transform = go.transform, renderer = sr };
    }

    private void OnBrickDestroyed(ImpactInfo info)
    {
        EmitDebris(info);
        StartGhost(info);
    }

    private void EmitDebris(ImpactInfo info)
    {
        for (int i = 0; i < particleCount; i++)
        {
            var emit = new ParticleSystem.EmitParams();
            Vector2 offset = new Vector2(
                Random.Range(-0.5f, 0.5f) * info.Size.x,
                Random.Range(-0.5f, 0.5f) * info.Size.y);
            emit.position = new Vector3(info.Center.x + offset.x, info.Center.y + offset.y, 0f);

            Vector2 dir = Random.insideUnitCircle.normalized;
            dir.y += 0.3f;
            emit.velocity = dir.normalized * Random.Range(speedRange.x, speedRange.y);
            emit.startLifetime = Random.Range(lifetimeRange.x, lifetimeRange.y);
            emit.startSize = Random.Range(sizeRange.x, sizeRange.y);
            emit.startColor = Color.Lerp(info.Color, Color.white, Random.Range(0.1f, 0.5f));
            ps.Emit(emit, 1);
        }
    }

    private void StartGhost(ImpactInfo info)
    {
        Ghost g = ghosts[nextGhost];
        nextGhost = (nextGhost + 1) % ghosts.Length;   // reuse, never allocate
        g.age = 0f;
        g.color = Color.Lerp(info.Color, Color.white, 0.6f);
        g.size = info.Size;
        g.transform.position = new Vector3(info.Center.x, info.Center.y, 0f);
        g.transform.localScale = new Vector3(g.size.x, g.size.y, 1f);
        g.renderer.color = new Color(g.color.r, g.color.g, g.color.b, 0.85f);
        g.transform.gameObject.SetActive(true);
    }

    private void Update()
    {
        for (int i = 0; i < ghosts.Length; i++)
        {
            Ghost g = ghosts[i];
            if (g.age < 0f) continue;

            g.age += Time.deltaTime;
            float t = g.age / ghostDuration;
            if (t >= 1f)
            {
                g.age = -1f;
                g.transform.gameObject.SetActive(false);
                continue;
            }

            float grow = Mathf.Lerp(1f, ghostGrow, t);
            g.transform.localScale = new Vector3(g.size.x * grow, g.size.y * grow, 1f);
            g.renderer.color = new Color(g.color.r, g.color.g, g.color.b, 0.85f * (1f - t));
        }
    }
}
