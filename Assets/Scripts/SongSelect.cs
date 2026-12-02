using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

/// Song select screen. Reads Resources/songs.json. Throwaway IMGUI UI, swap for real UI later.
/// Up/Down (or W/S, d-pad) = song. Left/Right = difficulty. Enter / Space / A = play. C = calibration. O = settings. N = no fail. Esc = quit.
public class SongSelect : MonoBehaviour
{
    SongList list = new SongList();
    int index;
    int diff;    // chosen difficulty, same position in every song (clamped per song)
    InputAction left, right, up, down, confirm, calibrate, options, quit, noFail;
    PreviewPlayer preview;

#if UNITY_WEBGL
    const string Hint = "Up/Down = song    Left/Right = difficulty    Enter = play    C = calibrate    O = settings    N = no fail";   // a browser tab cannot quit itself
#else
    const string Hint = "Up/Down = song    Left/Right = difficulty    Enter = play    C = calibrate    O = settings    N = no fail    Esc = quit";
#endif

    void Awake()
    {
        var asset = Resources.Load<TextAsset>("songs");
        if (asset != null) list = JsonUtility.FromJson<SongList>(asset.text);
        else Debug.LogError("Resources/songs.json not found");

        // Coming back from a song: start on the one just played.
        if (GameSession.Selected != null)
        {
            int found = list.songs.FindIndex(s => s.id == GameSession.Selected.id);
            if (found >= 0) index = found;
        }
        diff = GameSession.DifficultyIndex;

        preview = gameObject.AddComponent<PreviewPlayer>();   // also adds the AudioSource it needs
    }

    void Start()
    {
        RequestPreview();
    }

    void RequestPreview()
    {
        preview.Request(list.songs.Count > 0 ? list.songs[index] : null);
    }

    void OnEnable()
    {
        left = Make("left", "<Keyboard>/leftArrow", "<Gamepad>/dpad/left");
        right = Make("right", "<Keyboard>/rightArrow", "<Gamepad>/dpad/right");
        up = Make("up", "<Keyboard>/upArrow", "<Keyboard>/w", "<Gamepad>/dpad/up");
        down = Make("down", "<Keyboard>/downArrow", "<Keyboard>/s", "<Gamepad>/dpad/down");
        confirm = Make("confirm", "<Keyboard>/enter", "<Keyboard>/space", "<Gamepad>/buttonSouth");
        calibrate = Make("calibrate", "<Keyboard>/c", "<Gamepad>/buttonWest");
        options = Make("options", "<Keyboard>/o", "<Gamepad>/buttonNorth");
        quit = Make("quit", "<Keyboard>/escape");
        noFail = Make("noFail", "<Keyboard>/n");

        left.performed += _ => ChangeDifficulty(-1);
        right.performed += _ => ChangeDifficulty(1);
        up.performed += _ => Move(-1);
        down.performed += _ => Move(1);
        confirm.performed += _ => Play();
        calibrate.performed += _ => SceneManager.LoadScene(GameSession.CalibrationScene);
        options.performed += _ => SceneManager.LoadScene(GameSession.SettingsScene);
        noFail.performed += _ => GameSettings.NoFail = !GameSettings.NoFail;
#if !UNITY_WEBGL
        quit.performed += _ => Application.Quit();
#endif
    }

    void OnDisable()
    {
        foreach (var a in new[] { left, right, up, down, confirm, calibrate, options, quit, noFail }) { a?.Disable(); a?.Dispose(); }
    }

    static InputAction Make(string name, params string[] paths)
    {
        var a = new InputAction(name, InputActionType.Button);
        foreach (var p in paths) a.AddBinding(p);
        a.Enable();
        return a;
    }

    void Move(int dir)
    {
        if (list.songs.Count == 0) return;
        index = (index + dir + list.songs.Count) % list.songs.Count;
        RequestPreview();
    }

    /// Difficulty index to use for a song: the chosen one, or the hardest it has.
    int DiffFor(SongInfo s) => Mathf.Min(diff, s.Difficulties().Count - 1);

    void ChangeDifficulty(int dir)
    {
        if (list.songs.Count == 0) return;
        int count = list.songs[index].Difficulties().Count;
        diff = Mathf.Clamp(DiffFor(list.songs[index]) + dir, 0, count - 1);
    }

    void Play()
    {
        if (list.songs.Count == 0) return;
        preview.Stop();
        GameSession.Select(list.songs[index], DiffFor(list.songs[index]));
        SceneManager.LoadScene(GameSession.GameScene);
    }

    void OnGUI()
    {
        var title = new GUIStyle(GUI.skin.label) { fontSize = 40, fontStyle = FontStyle.Bold };
        var row = new GUIStyle(GUI.skin.label) { fontSize = 30 };

        GUI.Label(new Rect(40, 30, 1200, 60), "Select Song", title);

        if (list.songs.Count == 0)
        {
            GUI.Label(new Rect(40, 110, 1200, 50), "No songs. Check Resources/songs.json", row);
            return;
        }

        // Rows are buttons: tap a song to select it, tap the selected one to play. Keys work as before.
        float rowH = Mathf.Max(50f, Screen.height * 0.08f);
        row.alignment = TextAnchor.MiddleLeft;
        for (int i = 0; i < list.songs.Count; i++)
        {
            var s = list.songs[i];
            var d = s.Difficulties()[DiffFor(s)];
            int best = PlayerPrefs.GetInt(GameSession.BestKey(s.id, d.name), 0);
            GUI.color = i == index ? Color.yellow : Color.white;
            string cursor = i == index ? "> " : "   ";
            string text = $"{cursor}{s.title} - {s.artist}    {d.Label}    Lv {d.level}    {s.bpm:0} BPM    Best {best}";
            if (GUI.Button(new Rect(40, 110 + i * rowH, Screen.width - 80, rowH - 6f), text, row))
            {
                if (i == index) Play();
                else { index = i; RequestPreview(); }
            }
        }
        GUI.color = Color.white;

        // Touch / mouse buttons for the keyboard shortcuts.
        float bh = Mathf.Max(50f, Screen.height * 0.08f), bw = (Screen.width - 80f - 60f) / 4f, by = Screen.height - bh * 2.3f;
        var btn = new GUIStyle(GUI.skin.button) { fontSize = 30 };

        // Difficulty buttons for the selected song (only when it has more than one chart).
        var levels = list.songs[index].Difficulties();
        if (levels.Count > 1)
        {
            float dw = (Screen.width - 80f - 20f * (levels.Count - 1)) / levels.Count, dy = by - bh * 1.3f;
            for (int i = 0; i < levels.Count; i++)
            {
                GUI.color = i == DiffFor(list.songs[index]) ? Color.yellow : Color.white;
                if (GUI.Button(new Rect(40 + i * (dw + 20f), dy, dw, bh), levels[i].Label, btn)) diff = i;
            }
            GUI.color = Color.white;
        }

        if (GUI.Button(new Rect(40, by, bw, bh), "Play", btn)) Play();
        if (GUI.Button(new Rect(40 + bw + 20, by, bw, bh), "Calibrate", btn)) SceneManager.LoadScene(GameSession.CalibrationScene);
        if (GUI.Button(new Rect(40 + (bw + 20) * 2, by, bw, bh), "Settings", btn)) SceneManager.LoadScene(GameSession.SettingsScene);
        if (GUI.Button(new Rect(40 + (bw + 20) * 3, by, bw, bh), GameSettings.NoFail ? "No Fail: ON" : "No Fail: OFF", btn)) GameSettings.NoFail = !GameSettings.NoFail;

        GUI.Label(new Rect(40, Screen.height - 60, 1600, 50),
            Hint, row);
    }
}
