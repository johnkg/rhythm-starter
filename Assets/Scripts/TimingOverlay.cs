using UnityEngine;
using UnityEngine.InputSystem;

/// Debug overlay for the Game scene. F3 toggles it (on a touchscreen use the small STATS button, bottom-right).
/// Shows frame rate, which clock is in use, and your hit timing: mean, spread, early/late split, histogram, last hits.
/// Use it on the web build to see how the browser behaves, and to pick an audio offset from real numbers.
/// Throwaway IMGUI, like the rest of the UI.
public class TimingOverlay : MonoBehaviour
{
    [SerializeField] Judge judge;

    bool visible;
    InputAction toggle;

    // Frame stats over one-second windows.
    float windowTime, worstFrame;
    int windowFrames;
    float fps, worstMs;

    void OnEnable()
    {
        toggle = new InputAction("toggleStats", InputActionType.Button);
        toggle.AddBinding("<Keyboard>/f3");
        toggle.performed += _ => visible = !visible;
        toggle.Enable();
    }

    void OnDisable()
    {
        toggle?.Disable();
        toggle?.Dispose();
    }

    void Update()
    {
        float dt = Time.unscaledDeltaTime;
        windowTime += dt;
        windowFrames++;
        if (dt > worstFrame) worstFrame = dt;
        if (windowTime >= 1f)
        {
            fps = windowFrames / windowTime;
            worstMs = worstFrame * 1000f;
            windowTime = 0f; windowFrames = 0; worstFrame = 0f;
        }
    }

    void OnGUI()
    {
        GUI.depth = -5;   // above HUD and effects, below pause and results

        float btnH = Mathf.Max(40f, Screen.height * 0.06f);
        if (GUI.Button(new Rect(Screen.width - 120f, Screen.height - btnH, 120f, btnH), visible ? "STATS x" : "STATS"))
            visible = !visible;
        if (!visible || judge == null) return;

        var st = judge.Stats;
        var small = new GUIStyle(GUI.skin.label) { fontSize = 20 };
        float x = Screen.width - 520f, y = 90f, line = 26f;
        GUI.Box(new Rect(x - 10f, y - 10f, 520f, 400f), GUIContent.none);

        GUI.Label(new Rect(x, y, 500f, line), $"FPS {fps:0}   worst frame {worstMs:0.0} ms", small); y += line;

        var tl = Conductor.Instance != null ? Conductor.Instance.Timeline : null;
        if (tl != null)
        {
            string mode = tl.PositionMode ? "audio position (web)" : "audio system clock";
            GUI.Label(new Rect(x, y, 500f, line), $"Clock {mode}", small); y += line;
            GUI.Label(new Rect(x, y, 500f, line),
                $"resets {tl.Clock.Resets}  rejected spikes {tl.Clock.RejectedSpikes}" + (tl.FreeRunning ? "  FREE-RUNNING" : ""), small); y += line;
        }

        GUI.Label(new Rect(x, y, 500f, line), $"Hits {st.Count}   {st.Summary()}", small); y += line;
        if (st.Count > 0)
        {
            GUI.Label(new Rect(x, y, 500f, line),
                $"early {st.Early}  late {st.Late}  min {st.MinMs:+0;-0} max {st.MaxMs:+0;-0} ms", small); y += line;
        }

        // Histogram: left = early, right = late.
        y += 6f;
        float barW = 34f, maxH = 110f;
        int peak = Mathf.Max(1, st.MaxBin);
        for (int i = 0; i < HitStats.Bins; i++)
        {
            float h = maxH * st.Bin(i) / peak;
            GUI.color = i == HitStats.Bins / 2 ? new Color(1f, 0.85f, 0.2f, 1f) : Color.white;
            GUI.Box(new Rect(x + i * (barW + 2f), y + maxH - h, barW, Mathf.Max(h, 1f)), GUIContent.none);
        }
        GUI.color = Color.white;
        y += maxH + 4f;
        GUI.Label(new Rect(x, y, 500f, line), "early <-  each bar 20 ms  -> late", small); y += line + 4f;

        // Last hits, newest first.
        var sb = new System.Text.StringBuilder("last: ");
        for (int i = 0; i < st.RecentCount; i++) sb.Append(st.Recent(i).ToString("+0;-0;0")).Append(' ');
        GUI.Label(new Rect(x, y, 500f, line), sb.ToString(), small);
    }
}
