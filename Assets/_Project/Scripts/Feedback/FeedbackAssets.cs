using UnityEngine;

/// <summary>
/// Small shared helpers for the feedback layer: a runtime white sprite and an unlit
/// sprite material. Created lazily so no extra assets are needed in the project.
/// </summary>
public static class FeedbackAssets
{
    private static Sprite white;
    private static Material spriteMaterial;

    /// <summary>A 1x1 world-unit white square sprite.</summary>
    public static Sprite White
    {
        get
        {
            if (white == null)
            {
                var tex = new Texture2D(4, 4, TextureFormat.RGBA32, false);
                var pixels = new Color32[16];
                for (int i = 0; i < pixels.Length; i++) pixels[i] = new Color32(255, 255, 255, 255);
                tex.SetPixels32(pixels);
                tex.filterMode = FilterMode.Point;
                tex.Apply();
                white = Sprite.Create(tex, new Rect(0, 0, 4, 4), new Vector2(0.5f, 0.5f), 4f);
            }
            return white;
        }
    }

    /// <summary>Unlit material that respects vertex colour (particles, trails, ghosts).</summary>
    public static Material SpriteMaterial
    {
        get
        {
            if (spriteMaterial == null)
            {
                Shader shader = Shader.Find("Universal Render Pipeline/2D/Sprite-Unlit-Default");
                if (shader == null) shader = Shader.Find("Sprites/Default");
                spriteMaterial = new Material(shader);
            }
            return spriteMaterial;
        }
    }
}
