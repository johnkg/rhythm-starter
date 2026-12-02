using System;

/// Life gauge. Pure logic, no Unity. Hits refill it, misses drain it, empty = stage failed.
/// Numbers are a first guess to tune by feel: about 14 misses in a row empty it from the start value.
public sealed class LifeGauge
{
    public const float Start = 0.8f;
    public const float PerfectGain = 0.015f;
    public const float GreatGain = 0.010f;
    public const float GoodGain = 0.004f;
    public const float MissLoss = 0.06f;
    public const float DropLoss = 0.05f;     // hold released too early or dropped by pausing

    /// 0..1.
    public float Value { get; private set; } = Start;

    /// With NoFail the gauge still moves, but it never fails the song.
    public bool NoFail;

    public bool Failed { get; private set; }

    /// Raised once, when the gauge empties.
    public event Action OnFailed;

    public void Perfect() => Add(PerfectGain);
    public void Great() => Add(GreatGain);
    public void Good() => Add(GoodGain);
    public void Miss() => Add(-MissLoss);
    public void Drop() => Add(-DropLoss);

    void Add(float delta)
    {
        if (Failed) return;
        Value = Math.Max(0f, Math.Min(1f, Value + delta));
        if (Value <= 0f && !NoFail)
        {
            Failed = true;
            OnFailed?.Invoke();
        }
    }
}
