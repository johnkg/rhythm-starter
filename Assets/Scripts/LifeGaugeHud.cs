using UnityEngine;

/// Life bar for the Game scene: vertical bar just left of the lanes, green > yellow > red.
/// Throwaway IMGUI, like the rest of the HUD.
public class LifeGaugeHud : MonoBehaviour
{
    [SerializeField] Judge judge;
    [SerializeField] NoteSpawner spawner;
    [SerializeField] Camera cam;   // optional, falls back to Camera.main

    void Start()
    {
        if (cam == null) cam = Camera.main;
    }

    void OnGUI()
    {
        if (judge == null || spawner == null || spawner.Lanes == null || cam == null) return;
        GUI.depth = 6;   // behind pause and results overlays

        float v = judge.Life.Value;
        float leftEdge = cam.WorldToScreenPoint(new Vector3(spawner.LaneX(0) - spawner.LaneSpacing * 0.5f - 0.5f, 0f, 0f)).x;
        float w = 22f;
        float x = Mathf.Max(10f, leftEdge - w);
        float top = Screen.height * 0.22f, h = Screen.height * 0.5f;

        GUI.color = new Color(0f, 0f, 0f, 0.6f);
        GUI.Box(new Rect(x - 3f, top - 3f, w + 6f, h + 6f), GUIContent.none);

        GUI.color = v > 0.5f ? new Color(0.3f, 0.9f, 0.4f, 1f) : v > 0.25f ? new Color(1f, 0.85f, 0.2f, 1f) : new Color(1f, 0.3f, 0.3f, 1f);
        float fill = h * v;
        if (fill > 0.5f) GUI.Box(new Rect(x, top + h - fill, w, fill), GUIContent.none);
        GUI.color = Color.white;

        var small = new GUIStyle(GUI.skin.label) { fontSize = 20 };
        GUI.Label(new Rect(x - 10f, top + h + 8f, 90f, 28f), judge.Life.NoFail ? "NO FAIL" : Mathf.RoundToInt(v * 100f) + "%", small);
    }
}
