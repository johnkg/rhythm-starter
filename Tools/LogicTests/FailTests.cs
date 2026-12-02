using System;
using System.Collections.Generic;
using System.Reflection;
using UnityEngine;

// A chart nobody plays: the gauge drains, the song fails, the clock stops, no best score is saved.
// Same chart with No Fail: the song runs to the end and shows normal results.
static class FailTests
{
    const BindingFlags F = BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;
    static int fails;
    static void Check(string name, object got, object want)
    {
        bool ok = got.ToString() == want.ToString();
        if (!ok) fails++;
        Console.WriteLine((ok ? "PASS " : "FAIL ") + name + "  got=" + got + " want=" + want);
    }
    static void Set(object o, string n, object v)
    {
        var f = o.GetType().GetField(n, F);
        if (f != null) { f.SetValue(o, v); return; }
        o.GetType().GetProperty(n, F).GetSetMethod(true).Invoke(o, new[] { v });
    }
    static object Get(object o, string n) { return o.GetType().GetField(n, F).GetValue(o); }
    static void Call(object o, string n, params object[] a) { o.GetType().GetMethod(n, F).Invoke(o, a); }

    static void Play(bool noFail, out Judge judge, out ResultsScreen results, out Conductor conductor, out int failEvents)
    {
        GameSettings.NoFail = noFail;
        conductor = new Conductor();
        Set(conductor, "music", new AudioSource());
        Set(conductor, "startDelay", 0f);
        Time.realtimeSinceStartupAsDouble = 0; AudioSettings.dspTime = 0;
        Call(conductor, "Awake"); Call(conductor, "Start");

        var lanes = new List<NoteRuntime>[5];                      // 5 lanes on purpose
        for (int i = 0; i < 5; i++) lanes[i] = new List<NoteRuntime>();
        for (int i = 0; i < 20; i++)
            lanes[i % 5].Add(new NoteRuntime { data = new NoteData { time_ms = 2000 + i * 300, lane = i % 5 } });
        var spawner = new NoteSpawner();
        Set(spawner, "Lanes", lanes); Set(spawner, "TotalNotes", 20); Set(spawner, "LastNoteTime", 2000 + 19 * 0.3 + 0.0);
        Set(spawner, "LastNoteTime", (2000 + 19 * 300) / 1000.0);

        judge = new Judge();
        Set(judge, "spawner", spawner);
        Call(judge, "Awake"); Call(judge, "Start");
        int count = 0;
        judge.Life.OnFailed += () => count++;

        results = new ResultsScreen();
        Set(results, "judge", judge);
        Set(results, "spawner", spawner);

        for (double t = 0; t <= 15.0; t += 0.005)
        {
            Time.realtimeSinceStartupAsDouble = t;
            Call(judge, "Update");
            Call(results, "Update");
        }
        failEvents = count;
    }

    static void Main()
    {
        Judge j; ResultsScreen r; Conductor c; int ev;

        Play(false, out j, out r, out c, out ev);
        Check("fail: gauge empty", j.Life.Failed, true);
        Check("fail: event once", ev, 1);
        Check("fail: results shown", r.Shown, true);
        Check("fail: marked failed", r.Failed, true);
        Check("fail: rank F", Get(r, "rank"), "F");
        Check("fail: clock stopped", c.Paused, true);
        Check("fail: only misses before fail (14 of 20)", j.MissCount, 14);
        Check("fail: no best saved", PlayerPrefs.GetInt(GameSession.BestKey("default"), 0), 0);

        Play(true, out j, out r, out c, out ev);
        Check("nofail: not failed", j.Life.Failed, false);
        Check("nofail: all 20 notes missed", j.MissCount, 20);
        Check("nofail: results shown at the end", r.Shown, true);
        Check("nofail: not a fail screen", r.Failed, false);
        Check("nofail: no best saved", PlayerPrefs.GetInt(GameSession.BestKey("default"), 0), 0);

        GameSettings.NoFail = false;
        Console.WriteLine(fails == 0 ? "ALL OK" : fails + " FAILED");
        if (fails != 0) Environment.Exit(1);
    }
}
