using System;
using System.Collections.Generic;

/// One entry in Resources/songs.json.
/// audio = Resources path without extension, e.g. "Audio/demo" -> Assets/Resources/Audio/demo.ogg
/// chart = name of Resources/Charts/<chart>.json
[Serializable]
public class SongInfo
{
    public string id;       // unique, used as high score key
    public string title;
    public string artist;
    public float bpm;
    public string audio;
    public string chart;
    public int level;
    public float previewStart;   // seconds into the audio where the select-screen preview starts. 0 = automatic

    /// Optional. Several charts for one song (Easy 4 lanes, Normal 5, Extreme / Impossible 7).
    /// Empty = old style: one chart, the fields above.
    public List<DifficultyInfo> difficulties = new List<DifficultyInfo>();

    [NonSerialized] List<DifficultyInfo> single;

    /// The charts to choose from. Never empty: a song without a difficulties list gets one unnamed entry.
    public List<DifficultyInfo> Difficulties()
    {
        if (difficulties != null && difficulties.Count > 0) return difficulties;
        if (single == null) single = new List<DifficultyInfo> { new DifficultyInfo { name = "", chart = chart, level = level } };
        return single;
    }
}

/// One playable chart of a song.
[Serializable]
public class DifficultyInfo
{
    public string name;    // "Easy", "Normal", "Extreme", "Impossible". Part of the best score key, so do not rename casually
    public string chart;   // Resources/Charts/<chart>.json
    public int level;
    public int lanes;      // 4, 5 or 7. Informational (the chart file decides). 0 = unknown

    /// "Easy 4K", "Extreme 7K". Unnamed single chart gives "".
    public string Label => string.IsNullOrEmpty(name) ? "" : lanes > 0 ? name + " " + lanes + "K" : name;
}

[Serializable]
public class SongList
{
    public List<SongInfo> songs = new List<SongInfo>();
}

/// Carries the picked song between scenes.
public static class GameSession
{
    // Scene names. Add all three to File > Build Settings.
    public const string MenuScene = "SongSelect";
    public const string GameScene = "Game";
    public const string CalibrationScene = "Calibration";
    public const string SettingsScene = "Settings";

    public static SongInfo Selected;          // null if Game scene is started directly in editor
    public static DifficultyInfo Difficulty;  // chart picked for Selected. Null = Selected.chart
    public static int DifficultyIndex;        // remembered by song select, so coming back keeps your difficulty

    /// Pick a song and one of its charts.
    public static void Select(SongInfo song, int difficultyIndex)
    {
        Selected = song;
        var list = song.Difficulties();
        DifficultyIndex = difficultyIndex < 0 ? 0 : difficultyIndex >= list.Count ? list.Count - 1 : difficultyIndex;
        Difficulty = list[DifficultyIndex];
    }

    /// Chart file name for the game scene. Null if nothing was picked (Game scene started directly).
    public static string ChartName => Difficulty != null ? Difficulty.chart : Selected != null ? Selected.chart : null;

    /// Best scores are kept per song and difficulty. Songs without difficulties keep the old key, so saved scores survive.
    public static string BestKey(string songId, string difficultyName = "") =>
        string.IsNullOrEmpty(difficultyName) ? "best_" + songId : "best_" + songId + "_" + difficultyName;

    /// Best score key of the run being played.
    public static string CurrentBestKey() =>
        BestKey(Selected != null ? Selected.id : "default", Difficulty != null ? Difficulty.name : "");
}
