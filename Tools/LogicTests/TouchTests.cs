using System;

static class TouchTests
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
        var centres = new[] { 400f, 500f, 600f, 700f };
        Check("nearest left of all", TouchLayout.NearestLane(0f, centres), 0);
        Check("nearest right of all", TouchLayout.NearestLane(1900f, centres), 3);
        Check("nearest on lane 2", TouchLayout.NearestLane(610f, centres), 2);
        Check("nearest between 1 and 2 (just left)", TouchLayout.NearestLane(549f, centres), 1);
        Check("nearest between 1 and 2 (just right)", TouchLayout.NearestLane(551f, centres), 2);
        Check("no lanes", TouchLayout.NearestLane(100f, new float[0]), -1);
        Check("null lanes", TouchLayout.NearestLane(100f, null), -1);

        // Pause button: top-right square, y from the bottom.
        Check("pause size small screen", TouchLayout.PauseButtonSize(400f), 64);
        Check("pause size 1080p", Math.Round(TouchLayout.PauseButtonSize(1080f)), 130);
        Check("pause hit", TouchLayout.InPauseButton(1900f, 1070f, 1920f, 1080f), true);
        Check("pause miss left", TouchLayout.InPauseButton(1000f, 1070f, 1920f, 1080f), false);
        Check("pause miss below", TouchLayout.InPauseButton(1900f, 500f, 1920f, 1080f), false);

        // Tracker: finger keeps its lane, two fingers on one lane release only when both are up.
        var t = new TouchTracker();
        Check("down f0 lane1", t.Down(0, 1), 1);
        Check("down f1 lane3", t.Down(1, 3), 3);
        Check("fingers", t.ActiveFingers, 2);
        Check("duplicate down ignored", t.Down(0, 2), -1);
        Check("bad lane ignored", t.Down(5, -1), -1);
        Check("held lanes", string.Join(",", t.HeldLanes().ToArray()), "1,3");
        Check("up f0", t.Up(0), 1);
        Check("up unknown", t.Up(9), -1);
        Check("down f2 lane3", t.Down(2, 3), 3);
        Check("up f1 while f2 still on lane 3", t.Up(1), -1);
        Check("up f2 last on lane 3", t.Up(2), 3);
        Check("empty", t.ActiveFingers, 0);
        t.Down(0, 0); t.Clear();
        Check("clear", t.ActiveFingers, 0);

        Console.WriteLine(fails == 0 ? "ALL OK" : fails + " FAILED");
        if (fails != 0) Environment.Exit(1);
    }
}
