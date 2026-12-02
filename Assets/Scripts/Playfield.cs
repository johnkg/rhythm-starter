using UnityEngine;

/// Builds the playfield picture at runtime from the chart's lane count, so 4 and 5 lane songs both look right:
/// dark panel, tinted lane strips, dividers, receptors on the hit line, hit line glow.
/// Also widens the camera if the lanes would not fit the screen (narrow windows, phones held upright).
/// Visual only. Only needs the white square sprite that HitEffects also makes.
public class Playfield : MonoBehaviour
{
    [SerializeField] NoteSpawner spawner;
    [SerializeField] Camera cam;   // optional, falls back to Camera.main

    const float Height = 14f;       // covers spawn line down to below the hit line
    const float CentreY = 1.5f;     // same centre the game camera looks at

    Sprite sprite;

    void Start()
    {
        if (spawner == null || spawner.Lanes == null) { enabled = false; return; }   // chart failed to load
        if (cam == null) cam = Camera.main;

        var tex = Texture2D.whiteTexture;
        sprite = Sprite.Create(tex, new Rect(0, 0, tex.width, tex.height), new Vector2(0.5f, 0.5f), tex.width);   // 1 world unit square

        int n = spawner.Lanes.Length;
        float sp = spawner.LaneSpacing;
        float width = n * sp;
        float left = spawner.LaneX(0) - sp * 0.5f;

        Make("Panel", new Vector3(0f, CentreY, 0f), new Vector3(width + 0.4f, Height, 1f), new Color(0f, 0f, 0f, 0.5f), -30);

        for (int i = 0; i < n; i++)
        {
            var c = LaneStyle.NoteColor(i, n);
            Make("Lane" + i, new Vector3(spawner.LaneX(i), CentreY, 0f), new Vector3(sp * 0.96f, Height, 1f),
                new Color(c.r, c.g, c.b, 0.07f), -20);
            Make("Receptor" + i, new Vector3(spawner.LaneX(i), spawner.HitY, 0f), new Vector3(sp * 0.86f, 0.3f, 1f),
                new Color(c.r, c.g, c.b, 0.35f), -8);
        }
        for (int i = 0; i <= n; i++)
            Make("Divider" + i, new Vector3(left + i * sp, CentreY, 0f), new Vector3(0.03f, Height, 1f),
                new Color(1f, 1f, 1f, 0.15f), -19);

        Make("HitGlow", new Vector3(0f, spawner.HitY, 0f), new Vector3(width, 0.45f, 1f), new Color(1f, 1f, 1f, 0.10f), -7);
        Make("HitLine", new Vector3(0f, spawner.HitY, 0f), new Vector3(width, 0.06f, 1f), new Color(1f, 1f, 1f, 0.9f), -6);

        FitCamera(width);
    }

    /// Keep all lanes on screen. Never smaller than the default size, so spawn and hit line stay visible.
    void FitCamera(float playfieldWidth)
    {
        if (cam == null || !cam.orthographic || cam.aspect <= 0f) return;
        float needed = (playfieldWidth * 0.5f + 0.8f) / cam.aspect;   // half width in world units / aspect = half height
        if (needed > cam.orthographicSize) cam.orthographicSize = needed;
    }

    void Make(string name, Vector3 pos, Vector3 scale, Color color, int order)
    {
        var go = new GameObject(name);
        go.transform.SetParent(transform, false);
        go.transform.localPosition = pos;
        go.transform.localScale = scale;
        var sr = go.AddComponent<SpriteRenderer>();
        sr.sprite = sprite;
        sr.color = color;
        sr.sortingOrder = order;
    }
}
