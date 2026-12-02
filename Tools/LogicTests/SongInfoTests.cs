using System;
using System.Collections.Generic;

static class SongInfoTests
{
    static int fails;
    static void Check(string name, object got, object want)
    {
        bool ok = got.ToString() == want.ToString();
        if (!ok) fails++;
        Console.WriteLine((ok ? "PASS " : "FAIL ") + name + "  got=" + got + " want=" + want);
    }

    static void Main()
    {
        // Old style song: one chart, one unnamed difficulty, old best score key.
        var old = new SongInfo { id = "demo", title = "Demo", chart = "demo", level = 3 };
        Check("legacy: one chart", old.Difficulties().Count, 1);
        Check("legacy: chart name", old.Difficulties()[0].chart, "demo");
        Check("legacy: level", old.Difficulties()[0].level, 3);
        Check("legacy: no label", old.Difficulties()[0].Label, "");
        Check("legacy: same list each call", ReferenceEquals(old.Difficulties(), old.Difficulties()), true);

        // Song with four difficulties.
        var song = new SongInfo { id = "s", title = "Song", chart = "s_normal", level = 4 };
        song.difficulties.Add(new DifficultyInfo { name = "Easy", chart = "s_easy", level = 2, lanes = 4 });
        song.difficulties.Add(new DifficultyInfo { name = "Normal", chart = "s_normal", level = 4, lanes = 5 });
        song.difficulties.Add(new DifficultyInfo { name = "Extreme", chart = "s_extreme", level = 7, lanes = 7 });
        song.difficulties.Add(new DifficultyInfo { name = "Impossible", chart = "s_impossible", level = 10, lanes = 7 });
        Check("four difficulties", song.Difficulties().Count, 4);
        Check("label with lanes", song.Difficulties()[2].Label, "Extreme 7K");
        Check("label without lanes", new DifficultyInfo { name = "Easy" }.Label, "Easy");

        GameSession.Select(song, 1);
        Check("select: chart", GameSession.ChartName, "s_normal");
        Check("select: index", GameSession.DifficultyIndex, 1);
        Check("best key per difficulty", GameSession.CurrentBestKey(), "best_s_Normal");
        GameSession.Select(song, 3);
        Check("impossible chart", GameSession.ChartName, "s_impossible");
        Check("impossible best key", GameSession.CurrentBestKey(), "best_s_Impossible");
        GameSession.Select(song, 9);   // out of range: clamps to the last one
        Check("clamp high", GameSession.DifficultyIndex, 3);
        GameSession.Select(song, -2);
        Check("clamp low", GameSession.DifficultyIndex, 0);

        GameSession.Select(old, 2);
        Check("legacy select: chart", GameSession.ChartName, "demo");
        Check("legacy select: old best key", GameSession.CurrentBestKey(), "best_demo");
        Check("legacy select: index clamped", GameSession.DifficultyIndex, 0);

        GameSession.Selected = null; GameSession.Difficulty = null;
        Check("nothing selected: no chart", GameSession.ChartName == null, true);
        Check("nothing selected: default key", GameSession.CurrentBestKey(), "best_default");
        Check("BestKey old signature", GameSession.BestKey("x"), "best_x");

        Console.WriteLine(fails == 0 ? "ALL OK" : fails + " FAILED");
        if (fails != 0) Environment.Exit(1);
    }
}
