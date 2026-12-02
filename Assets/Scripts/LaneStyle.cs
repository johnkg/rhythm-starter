using UnityEngine;

/// Lane colours. 7 lanes use white/blue with a yellow centre, 5 lanes use the classic green/red/yellow/blue/orange row, 4 lanes use
/// outer/inner pairs (pink, cyan). Anything else falls back to the 4-lane look.
public static class LaneStyle
{
    static readonly Color[] Five =
    {
        new Color(0.20f, 0.90f, 0.30f, 1f),   // green
        new Color(1.00f, 0.25f, 0.25f, 1f),   // red
        new Color(1.00f, 0.90f, 0.20f, 1f),   // yellow
        new Color(0.30f, 0.55f, 1.00f, 1f),   // blue
        new Color(1.00f, 0.60f, 0.15f, 1f),   // orange
    };
    static readonly Color White = new Color(0.92f, 0.92f, 1.00f, 1f);      // 7 lanes: white / blue / white / yellow ... like o2jam
    static readonly Color Blue = new Color(0.30f, 0.55f, 1.00f, 1f);
    static readonly Color Yellow = new Color(1.00f, 0.85f, 0.20f, 1f);
    static readonly Color Outer = new Color(1.00f, 0.45f, 0.62f, 1f);
    static readonly Color Inner = new Color(0.35f, 0.85f, 1.00f, 1f);

    public static Color NoteColor(int lane, int laneCount)
    {
        if (laneCount == 5 && lane >= 0 && lane < 5) return Five[lane];
        if (laneCount == 7 && lane >= 0 && lane < 7) return lane == 3 ? Yellow : (lane == 1 || lane == 5) ? Blue : White;
        bool outer = lane == 0 || lane == laneCount - 1;
        return outer ? Outer : Inner;
    }
}
