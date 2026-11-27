using System;

static class HitStatsTests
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
        var s = new HitStats();
        Check("empty.summary", s.Summary(), "no hits yet");
        Check("empty.mean", s.MeanMs, 0);
        Check("empty.hint", s.OffsetHint() == null, true);

        // -20, 0, +20, +40 ms
        s.Record(-0.020f); s.Record(0f); s.Record(0.020f); s.Record(0.040f);
        Check("count", s.Count, 4);
        Check("mean", Math.Round(s.MeanMs, 2), 10);
        Check("sd", Math.Round(s.StdDevMs, 2), 22.36);          // population sd of -20,0,20,40
        Check("UR", Math.Round(s.UnstableRate, 1), 223.6);
        Check("early", s.Early, 1);
        Check("late", s.Late, 2);                                // exact 0 counts as neither
        Check("min", Math.Round(s.MinMs), -20);
        Check("max", Math.Round(s.MaxMs), 40);
        Check("bin on time", s.Bin(6), 1);
        Check("bin -20", s.Bin(5), 1);
        Check("bin +20", s.Bin(7), 1);
        Check("bin +40", s.Bin(8), 1);
        Check("binCentre", HitStats.BinCentreMs(8), 40);
        Check("maxBin", s.MaxBin, 1);

        // Edge bins collect everything beyond the range.
        s.Record(0.500f); s.Record(-0.500f);
        Check("bin far late", s.Bin(HitStats.Bins - 1), 1);
        Check("bin far early", s.Bin(0), 1);

        // Recent ring: newest first, only the last 8 are kept.
        s.Reset();
        Check("reset.count", s.Count, 0);
        Check("reset.maxBin", s.MaxBin, 0);
        for (int i = 1; i <= 10; i++) s.Record(i / 1000f);
        Check("recent.count", s.RecentCount, 8);
        Check("recent.newest", Math.Round(s.Recent(0)), 10);
        Check("recent.oldest", Math.Round(s.Recent(7)), 3);

        // Offset hint: needs enough hits and a mean past the threshold.
        s.Reset();
        for (int i = 0; i < 19; i++) s.Record(0.030f);
        Check("hint too few hits", s.OffsetHint() == null, true);
        s.Record(0.030f);
        Check("hint late", s.OffsetHint(), "You hit 30 ms late on average. Try audio offset +30 ms in Settings.");
        s.Reset();
        for (int i = 0; i < 20; i++) s.Record(-0.025f);
        Check("hint early", s.OffsetHint(), "You hit 25 ms early on average. Try audio offset -25 ms in Settings.");
        s.Reset();
        for (int i = 0; i < 20; i++) s.Record(0.005f);
        Check("hint small mean", s.OffsetHint() == null, true);

        Console.WriteLine(fails == 0 ? "ALL OK" : fails + " FAILED");
        if (fails != 0) Environment.Exit(1);
    }
}
