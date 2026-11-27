using System;

/// Timing statistics for judged hits. Pure logic, no Unity. Judge fills it, the F3 overlay and results screen read it.
/// Delta convention is the same as Judge: seconds, negative = early, positive = late. Misses are not recorded (no delta).
public sealed class HitStats
{
    public const int Bins = 13;          // histogram: centre bin = on time, 6 bins each side
    public const float BinMs = 20f;      // bin width. Range is about -130 .. +130 ms, edge bins collect the rest
    public const int RecentSize = 8;

    readonly int[] bins = new int[Bins];
    readonly float[] recent = new float[RecentSize];   // ring buffer, deltas in ms
    int recentNext;
    double sumMs, sumSqMs;

    public int Count { get; private set; }
    public int Early { get; private set; }
    public int Late { get; private set; }
    public float MinMs { get; private set; }
    public float MaxMs { get; private set; }

    public float MeanMs => Count == 0 ? 0f : (float)(sumMs / Count);

    public float StdDevMs
    {
        get
        {
            if (Count < 2) return 0f;
            double mean = sumMs / Count;
            double v = sumSqMs / Count - mean * mean;
            return v <= 0 ? 0f : (float)Math.Sqrt(v);
        }
    }

    /// Rhythm-game convention: standard deviation x 10. Lower = steadier.
    public float UnstableRate => StdDevMs * 10f;

    public int Bin(int i) => bins[i];
    public int MaxBin { get { int m = 0; foreach (var b in bins) if (b > m) m = b; return m; } }
    public int RecentCount => Math.Min(Count, RecentSize);

    /// i = 0 is the newest hit. Milliseconds.
    public float Recent(int i)
    {
        int idx = ((recentNext - 1 - i) % RecentSize + RecentSize) % RecentSize;
        return recent[idx];
    }

    public void Record(float deltaSec)
    {
        float ms = deltaSec * 1000f;
        if (Count == 0) { MinMs = ms; MaxMs = ms; }
        else { if (ms < MinMs) MinMs = ms; if (ms > MaxMs) MaxMs = ms; }

        Count++;
        sumMs += ms;
        sumSqMs += (double)ms * ms;
        if (ms < 0f) Early++; else if (ms > 0f) Late++;

        int bin = (int)Math.Round(ms / BinMs) + Bins / 2;
        bins[Math.Max(0, Math.Min(Bins - 1, bin))]++;

        recent[recentNext] = ms;
        recentNext = (recentNext + 1) % RecentSize;
    }

    public void Reset()
    {
        Array.Clear(bins, 0, bins.Length);
        Array.Clear(recent, 0, recent.Length);
        recentNext = 0; Count = 0; Early = 0; Late = 0;
        sumMs = 0; sumSqMs = 0; MinMs = 0; MaxMs = 0;
    }

    /// Centre of histogram bin i in ms (bin 6 = 0).
    public static float BinCentreMs(int i) => (i - Bins / 2) * BinMs;

    /// One line for the overlay, e.g. "mean +12.3 ms  sd 18.2  UR 182".
    public string Summary() =>
        Count == 0 ? "no hits yet" : $"mean {MeanMs:+0.0;-0.0;0.0} ms  sd {StdDevMs:0.0}  UR {UnstableRate:0}";

    /// Advice for the results screen. Needs enough hits to mean anything. Null when there is nothing to say.
    /// Sign matches Conductor.userOffsetSec: hitting late means raise the audio offset by about the mean.
    public string OffsetHint(int minHits = 20, float thresholdMs = 10f)
    {
        if (Count < minHits || Math.Abs(MeanMs) < thresholdMs) return null;
        float r = (float)Math.Round(MeanMs);
        return MeanMs > 0
            ? $"You hit {r:0} ms late on average. Try audio offset {r:+0} ms in Settings."
            : $"You hit {-r:0} ms early on average. Try audio offset {r:0} ms in Settings.";
    }
}
