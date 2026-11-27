using System.Collections.Generic;

/// Touch to lane mapping. Pure logic, no Unity, so it can be tested without an editor.
public static class TouchLayout
{
    /// Index of the lane whose centre is closest to x (all in screen pixels). -1 if there are no lanes.
    /// A finger always maps to some lane: a phone screen is much wider than the playfield, and a miss-tap
    /// next to the lanes should still count for the nearest one.
    public static int NearestLane(float x, float[] centres)
    {
        int best = -1;
        float bestDist = float.MaxValue;
        for (int i = 0; centres != null && i < centres.Length; i++)
        {
            float d = x - centres[i];
            if (d < 0f) d = -d;
            if (d < bestDist) { bestDist = d; best = i; }
        }
        return best;
    }

    /// True if the point is inside the square pause button in the top-right corner.
    /// y is measured from the BOTTOM of the screen, like touch positions.
    public static bool InPauseButton(float x, float y, float screenW, float screenH)
    {
        float s = PauseButtonSize(screenH);
        return x >= screenW - s && y >= screenH - s;
    }

    /// Side of the pause button in pixels. Big enough for a thumb.
    public static float PauseButtonSize(float screenH) => screenH * 0.12f < 64f ? 64f : screenH * 0.12f;
}

/// Remembers which lane each finger went down on. A finger keeps its lane until it lifts,
/// even if it slides sideways, so a hold stays a hold.
public sealed class TouchTracker
{
    readonly Dictionary<int, int> laneOfFinger = new Dictionary<int, int>();

    public int ActiveFingers => laneOfFinger.Count;

    /// Finger went down on a lane. Always a press for that lane. A repeated down for a known finger is ignored (-1).
    public int Down(int finger, int lane)
    {
        if (lane < 0 || laneOfFinger.ContainsKey(finger)) return -1;
        laneOfFinger[finger] = lane;
        return lane;
    }

    /// Finger lifted. Returns the lane to release, or -1 if unknown or if another finger still holds that lane.
    public int Up(int finger)
    {
        int lane;
        if (!laneOfFinger.TryGetValue(finger, out lane)) return -1;
        laneOfFinger.Remove(finger);
        foreach (var kv in laneOfFinger) if (kv.Value == lane) return -1;
        return lane;
    }

    /// Lanes that currently have at least one finger. For releasing everything on pause or scene exit.
    public List<int> HeldLanes()
    {
        var set = new HashSet<int>(laneOfFinger.Values);
        return new List<int>(set);
    }

    public void Clear() => laneOfFinger.Clear();
}
