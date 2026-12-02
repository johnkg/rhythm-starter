using System.Collections.Generic;
using UnityEngine;

/// Lane key bindings. Keyboard key is rebindable (saved in PlayerPrefs), gamepad layout is fixed.
/// Judge and ChartRecorder both read from here so they always agree.
/// Three layouts, picked by the chart's lane count: 4 lanes (D F J K), 5 lanes (D F Space J K),
/// 7 lanes (S D F Space J K L, like o2jam). Each layout has its own saved keys.
public static class KeyBindings
{
    public const int Lanes = 4;        // the standard layout, also what the chart recorder and settings default to
    public const int MaxLanes = 7;
    public static readonly int[] Layouts = { 4, 5, 7 };

    // Key names are Input System control names: "d", "f", "space", "semicolon", ...
    static readonly string[] DefaultKeys4 = { "d", "f", "j", "k" };
    static readonly string[] DefaultKeys5 = { "d", "f", "space", "j", "k" };
    static readonly string[] DefaultKeys7 = { "s", "d", "f", "space", "j", "k", "l" };

    static readonly string[][] Pad4 =
    {
        new[] { "<Gamepad>/dpad/left",  "<Gamepad>/buttonWest"  },
        new[] { "<Gamepad>/dpad/down",  "<Gamepad>/buttonSouth" },
        new[] { "<Gamepad>/dpad/up",    "<Gamepad>/buttonNorth" },
        new[] { "<Gamepad>/dpad/right", "<Gamepad>/buttonEast"  },
    };
    static readonly string[][] Pad5 =
    {
        new[] { "<Gamepad>/dpad/left",  "<Gamepad>/buttonWest"  },
        new[] { "<Gamepad>/dpad/down",  "<Gamepad>/buttonSouth" },
        new[] { "<Gamepad>/leftShoulder", "<Gamepad>/rightShoulder" },
        new[] { "<Gamepad>/dpad/up",    "<Gamepad>/buttonNorth" },
        new[] { "<Gamepad>/dpad/right", "<Gamepad>/buttonEast"  },
    };
    static readonly string[][] Pad7 =
    {
        new[] { "<Gamepad>/leftShoulder" },
        new[] { "<Gamepad>/dpad/left",  "<Gamepad>/buttonWest"  },
        new[] { "<Gamepad>/dpad/down",  "<Gamepad>/buttonSouth" },
        new[] { "<Gamepad>/leftTrigger", "<Gamepad>/rightTrigger" },
        new[] { "<Gamepad>/dpad/up",    "<Gamepad>/buttonNorth" },
        new[] { "<Gamepad>/dpad/right", "<Gamepad>/buttonEast"  },
        new[] { "<Gamepad>/rightShoulder" },
    };

    /// Which layout a chart with this many lanes plays on: 5 for 5, 7 for 7, otherwise the 4-lane one.
    public static int LayoutFor(int laneCount) => laneCount == 5 ? 5 : laneCount == 7 ? 7 : 4;

    static string[] Defaults(int layout) => layout == 5 ? DefaultKeys5 : layout == 7 ? DefaultKeys7 : DefaultKeys4;
    static string[][] Pad(int layout) => layout == 5 ? Pad5 : layout == 7 ? Pad7 : Pad4;

    // The 4-lane keys keep their old PlayerPrefs names, so saved settings survive.
    static string PrefKey(int layout, int lane) => (layout == 5 ? "lanekey5_" : layout == 7 ? "lanekey7_" : "lanekey") + lane;

    public static string KeyName(int lane, int laneCount = Lanes)
    {
        int layout = LayoutFor(laneCount);
        var d = Defaults(layout);
        if (lane < 0 || lane >= d.Length) return "";
        return PlayerPrefs.GetString(PrefKey(layout, lane), d[lane]);
    }

    /// Short label for UI, e.g. "D", "SPACE". Empty for lanes the layout has no key for.
    public static string KeyLabel(int lane, int laneCount = Lanes) => KeyName(lane, laneCount).ToUpperInvariant();

    /// Binding paths for one lane: the keyboard key plus the gamepad buttons. Empty if the layout has no such lane.
    public static string[] ForLane(int lane, int laneCount = Lanes)
    {
        int layout = LayoutFor(laneCount);
        if (lane < 0 || lane >= Defaults(layout).Length) return new string[0];
        var list = new List<string> { "<Keyboard>/" + KeyName(lane, laneCount) };
        list.AddRange(Pad(layout)[lane]);
        return list.ToArray();
    }

    /// Bind a key to a lane. If another lane already uses it, that lane gets this lane's old key (swap).
    public static void SetKey(int lane, string keyName, int laneCount = Lanes)
    {
        int layout = LayoutFor(laneCount);
        int count = Defaults(layout).Length;
        string old = KeyName(lane, laneCount);
        for (int other = 0; other < count; other++)
        {
            if (other != lane && KeyName(other, laneCount) == keyName)
                PlayerPrefs.SetString(PrefKey(layout, other), old);
        }
        PlayerPrefs.SetString(PrefKey(layout, lane), keyName);
    }

    /// Reset one layout (4, 5 or 7 lanes) to its default keys.
    public static void ResetAll(int laneCount = Lanes)
    {
        int layout = LayoutFor(laneCount);
        var d = Defaults(layout);
        for (int i = 0; i < d.Length; i++) PlayerPrefs.SetString(PrefKey(layout, i), d[i]);
    }

    /// Default keys of a layout as text, for the reset row, e.g. "S D F SPACE J K L".
    public static string DefaultsText(int laneCount) => string.Join(" ", Defaults(LayoutFor(laneCount))).ToUpperInvariant();
}
