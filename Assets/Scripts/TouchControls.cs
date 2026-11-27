using UnityEngine;
using UnityEngine.InputSystem.EnhancedTouch;
using Touch = UnityEngine.InputSystem.EnhancedTouch.Touch;

/// Touch input for the Game scene. A finger down on the playfield presses the nearest lane, lifting releases it.
/// Several fingers work at once. Uses the Input System touch event timestamps, so judging is not tied to frames.
/// Also draws the pause button (top-right), which is the only way to pause without a keyboard.
/// Only does anything when a touchscreen is used, so keyboard and gamepad play is unaffected.
public class TouchControls : MonoBehaviour
{
    [SerializeField] Judge judge;
    [SerializeField] NoteSpawner spawner;
    [SerializeField] PauseMenu pause;
    [SerializeField] Camera cam;   // optional, falls back to Camera.main

    readonly TouchTracker tracker = new TouchTracker();
    float[] centres;
    int centresForWidth = -1;
    bool touchSeen;

#if UNITY_WEBGL
    bool ShowPauseButton => true;          // phones and tablets are the point of the web build
#else
    bool ShowPauseButton => touchSeen;     // desktop: only once a finger was actually used
#endif

    void OnEnable()
    {
        EnhancedTouchSupport.Enable();
        Touch.onFingerDown += OnFingerDown;
        Touch.onFingerUp += OnFingerUp;
    }

    void OnDisable()
    {
        Touch.onFingerDown -= OnFingerDown;
        Touch.onFingerUp -= OnFingerUp;
        EnhancedTouchSupport.Disable();
        tracker.Clear();
    }

    void Start()
    {
        if (cam == null) cam = Camera.main;
    }

    /// Screen x of every lane centre. Recomputed when the window size changes (rotation, browser resize).
    void EnsureCentres()
    {
        if (centres != null && centresForWidth == Screen.width) return;
        if (spawner == null || spawner.Lanes == null || cam == null) return;
        centres = new float[spawner.Lanes.Length];
        for (int i = 0; i < centres.Length; i++)
            centres[i] = cam.WorldToScreenPoint(new Vector3(spawner.LaneX(i), spawner.HitY, 0f)).x;
        centresForWidth = Screen.width;
    }

    void OnFingerDown(Finger finger)
    {
        touchSeen = true;
        if (judge == null || spawner == null || spawner.Lanes == null) return;
        EnsureCentres();
        if (centres == null) return;

        var pos = finger.screenPosition;
        if (TouchLayout.InPauseButton(pos.x, pos.y, Screen.width, Screen.height)) return;   // IMGUI button handles it

        int lane = tracker.Down(finger.index, TouchLayout.NearestLane(pos.x, centres));
        if (lane >= 0) judge.PressLane(lane, finger.currentTouch.startTime);
    }

    void OnFingerUp(Finger finger)
    {
        if (judge == null) return;
        int lane = tracker.Up(finger.index);
        if (lane >= 0) judge.ReleaseLane(lane, finger.currentTouch.time);
    }

    void OnGUI()
    {
        if (!ShowPauseButton || pause == null) return;
        float s = TouchLayout.PauseButtonSize(Screen.height);
        var style = new GUIStyle(GUI.skin.button) { fontSize = (int)(s * 0.4f) };
        if (GUI.Button(new Rect(Screen.width - s, 0f, s, s), "II", style)) pause.RequestPause();
    }
}
