using System;

static class LifeGaugeTests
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
        var g = new LifeGauge();
        Check("start", g.Value, 0.8f);
        g.Perfect(); Check("perfect", Math.Round(g.Value, 3), 0.815);
        g.Great();   Check("great", Math.Round(g.Value, 3), 0.825);
        g.Good();    Check("good", Math.Round(g.Value, 3), 0.829);
        g.Miss();    Check("miss", Math.Round(g.Value, 3), 0.769);
        g.Drop();    Check("drop", Math.Round(g.Value, 3), 0.719);
        for (int i = 0; i < 100; i++) g.Perfect();
        Check("clamped at 1", g.Value, 1f);
        Check("not failed", g.Failed, false);

        // Misses empty the gauge and fail exactly once.
        var f = new LifeGauge();
        int failEvents = 0;
        f.OnFailed += () => failEvents++;
        int misses = 0;
        while (!f.Failed && misses < 100) { f.Miss(); misses++; }
        Check("misses to fail from start", misses, 14);
        Check("failed", f.Failed, true);
        Check("gauge empty", f.Value, 0f);
        f.Miss(); f.Perfect();
        Check("fail event once", failEvents, 1);
        Check("no recovery after fail", f.Value, 0f);

        // Recovery between misses keeps it alive.
        var r = new LifeGauge();
        for (int i = 0; i < 200; i++) { r.Miss(); for (int k = 0; k < 6; k++) r.Perfect(); }
        Check("steady play survives", r.Failed, false);

        // No Fail: gauge moves, never fails.
        var n = new LifeGauge { NoFail = true };
        for (int i = 0; i < 50; i++) n.Miss();
        Check("nofail value empty", n.Value, 0f);
        Check("nofail not failed", n.Failed, false);

        Console.WriteLine(fails == 0 ? "ALL OK" : fails + " FAILED");
        if (fails != 0) Environment.Exit(1);
    }
}
