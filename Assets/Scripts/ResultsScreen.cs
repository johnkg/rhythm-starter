using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

/// Shows results when the last note is done. Saves best score per song.
/// On the results screen: Esc / B = song select, Enter / Space / A = retry.
public class ResultsScreen : MonoBehaviour
{
    [SerializeField] Judge judge;
    [SerializeField] NoteSpawner spawner;
    [SerializeField] float endDelaySec = 1.5f;   // wait after last note before showing

    bool shown;
    public bool Shown => shown;
    bool newBest;
    bool failed;
    public bool Failed => failed;
    int bestBefore;
    string rank = "";
    InputAction retry, back;

    void OnEnable()
    {
        retry = new InputAction("retry", InputActionType.Button);
        retry.AddBinding("<Keyboard>/enter");
        retry.AddBinding("<Keyboard>/space");
        retry.AddBinding("<Gamepad>/buttonSouth");
        retry.performed += _ => { if (shown) SceneManager.LoadScene(SceneManager.GetActiveScene().name); };
        retry.Enable();

        back = new InputAction("back", InputActionType.Button);
        back.AddBinding("<Keyboard>/escape");
        back.AddBinding("<Gamepad>/buttonEast");
        back.performed += _ => { if (shown) SceneManager.LoadScene(GameSession.MenuScene); };   // during play, PauseMenu owns Esc
        back.Enable();
    }

    void OnDisable()
    {
        retry?.Disable(); retry?.Dispose();
        back?.Disable(); back?.Dispose();
    }

    void Update()
    {
        if (shown || !Conductor.Instance.Started) return;

        // Life gauge empty: stop the song and show the fail screen. Judging stops with the clock.
        if (judge.Life.Failed)
        {
            Conductor.Instance.Pause();
            Show(true);
            return;
        }

        if (judge.AllNotesDone && Conductor.Instance.SongTime >= spawner.LastNoteTime + endDelaySec)
            Show(false);
    }

    void Show(bool failedRun)
    {
        shown = true;
        failed = failedRun;

        float acc = judge.Accuracy;
        rank = failed ? "F" : acc >= 0.95f ? "S" : acc >= 0.85f ? "A" : acc >= 0.70f ? "B" : acc >= 0.50f ? "C" : "D";

        string key = GameSession.CurrentBestKey();
        bestBefore = PlayerPrefs.GetInt(key, 0);
        // A failed run or a No Fail run never counts as a best score.
        newBest = !failed && !GameSettings.NoFail && judge.Score > bestBefore;
        if (newBest)
        {
            PlayerPrefs.SetInt(key, judge.Score);
            PlayerPrefs.Save();
        }
    }

    static string SongTitle()
    {
        string d = GameSession.Difficulty != null ? GameSession.Difficulty.Label : "";
        return d.Length > 0 ? GameSession.Selected.title + "  (" + d + ")" : GameSession.Selected.title;
    }

    void OnGUI()
    {
        if (!shown) return;
        GUI.depth = -10;   // draw on top of HUD

        var big = new GUIStyle(GUI.skin.label) { fontSize = 120, fontStyle = FontStyle.Bold, alignment = TextAnchor.MiddleCenter };
        var mid = new GUIStyle(GUI.skin.label) { fontSize = 34, alignment = TextAnchor.MiddleCenter };

        var r = new Rect(Screen.width * 0.2f, Screen.height * 0.08f, Screen.width * 0.6f, Screen.height * 0.84f);
        GUI.Box(r, GUIContent.none);
        GUILayout.BeginArea(r);

        string title = failed ? "STAGE FAILED" : GameSession.Selected != null ? SongTitle() : "Results";
        GUILayout.Label(title, mid);
        GUILayout.Label(rank, big);
        GUILayout.Label($"Score  {judge.Score}", mid);
        GUILayout.Label($"Accuracy  {judge.Accuracy * 100f:0.0}%     Max combo  {judge.MaxCombo}", mid);
        GUILayout.Label($"Perfect {judge.PerfectCount}   Great {judge.GreatCount}   Good {judge.GoodCount}", mid);
        GUILayout.Label($"Miss {judge.MissCount}   Dropped holds {judge.DropCount}", mid);

        bool fc = !failed && judge.MissCount == 0 && judge.DropCount == 0;
        if (fc) GUILayout.Label("FULL COMBO", mid);
        if (failed) GUILayout.Label("Life ran out", mid);
        else if (GameSettings.NoFail) GUILayout.Label("No Fail: best score not saved", mid);
        else GUILayout.Label(newBest ? "NEW BEST!" : $"Best  {bestBefore}", mid);

        var st = judge.Stats;
        if (st.Count > 0) GUILayout.Label($"Timing  {st.Summary()}", mid);
        string hint = st.OffsetHint();
        if (hint != null) GUILayout.Label(hint, mid);
        GUILayout.EndArea();

        // Buttons work with mouse and touch. Keys still work too.
        var btn = new GUIStyle(GUI.skin.button) { fontSize = 32 };
        float bw = r.width * 0.4f, bh = r.height * 0.09f, by = r.yMax - bh * 1.4f;
        if (GUI.Button(new Rect(r.x + r.width * 0.07f, by, bw, bh), "Retry  (Enter)", btn)) SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        if (GUI.Button(new Rect(r.x + r.width * 0.53f, by, bw, bh), "Song select  (Esc)", btn)) SceneManager.LoadScene(GameSession.MenuScene);
    }
}
