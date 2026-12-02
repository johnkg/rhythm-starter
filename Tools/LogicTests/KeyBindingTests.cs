using System;
using UnityEngine;

static class KeyBindingTests
{
    static int fails;
    static void Check(string name, object got, object want)
    {
        bool ok = got.ToString() == want.ToString();
        if (!ok) fails++;
        Console.WriteLine((ok ? "PASS " : "FAIL ") + name + "  got=" + got + " want=" + want);
    }

    static string Keys() => KeyBindings.KeyName(0) + KeyBindings.KeyName(1) + KeyBindings.KeyName(2) + KeyBindings.KeyName(3);

    static void Main()
    {
        Check("defaults", Keys(), "dfjk");
        Check("label", KeyBindings.KeyLabel(2), "J");
        Check("lane0 bindings", string.Join(",", KeyBindings.ForLane(0)), "<Keyboard>/d,<Gamepad>/dpad/left,<Gamepad>/buttonWest");
        Check("lane3 bindings", string.Join(",", KeyBindings.ForLane(3)), "<Keyboard>/k,<Gamepad>/dpad/right,<Gamepad>/buttonEast");

        KeyBindings.SetKey(0, "a");
        Check("rebind free key", Keys(), "afjk");

        KeyBindings.SetKey(0, "f");   // f is lane 1's key: swap, lane 1 gets lane 0's old key "a"
        Check("rebind taken key swaps", Keys(), "fajk");

        KeyBindings.SetKey(2, "j");   // same key again, no change
        Check("rebind same key", Keys(), "fajk");

        KeyBindings.SetKey(3, "space");
        Check("special key name", KeyBindings.KeyLabel(3), "SPACE");
        Check("no duplicates", Keys(), "fajspace");

        KeyBindings.ResetAll();
        Check("reset", Keys(), "dfjk");

        // 5-lane layout: own defaults, own saved keys, 4-lane keys untouched.
        Check("5 defaults", string.Join(",", new[] { KeyBindings.KeyName(0, 5), KeyBindings.KeyName(1, 5), KeyBindings.KeyName(2, 5), KeyBindings.KeyName(3, 5), KeyBindings.KeyName(4, 5) }), "d,f,space,j,k");
        Check("layout for 5", KeyBindings.LayoutFor(5), 5);
        Check("layout for 4/3/6 falls back to 4", KeyBindings.LayoutFor(4) + "" + KeyBindings.LayoutFor(3) + KeyBindings.LayoutFor(6), "444");
        Check("layout for 7", KeyBindings.LayoutFor(7), 7);
        Check("5-lane centre bindings", string.Join(",", KeyBindings.ForLane(2, 5)), "<Keyboard>/space,<Gamepad>/leftShoulder,<Gamepad>/rightShoulder");
        Check("5-lane last bindings", string.Join(",", KeyBindings.ForLane(4, 5)), "<Keyboard>/k,<Gamepad>/dpad/right,<Gamepad>/buttonEast");
        Check("4-lane has no lane 4", KeyBindings.ForLane(4, 4).Length, 0);
        Check("extra lanes of a 6 lane chart get no keys", KeyBindings.ForLane(6, 6).Length, 0);
        // 7-lane layout (o2jam style): S D F Space J K L
        string k7 = ""; for (int i = 0; i < 7; i++) k7 += KeyBindings.KeyName(i, 7) + ",";
        Check("7 defaults", k7, "s,d,f,space,j,k,l,");
        Check("7-lane centre bindings", string.Join(",", KeyBindings.ForLane(3, 7)), "<Keyboard>/space,<Gamepad>/leftTrigger,<Gamepad>/rightTrigger");
        Check("7-lane outer bindings", string.Join(",", KeyBindings.ForLane(0, 7)) + "|" + string.Join(",", KeyBindings.ForLane(6, 7)), "<Keyboard>/s,<Gamepad>/leftShoulder|<Keyboard>/l,<Gamepad>/rightShoulder");
        Check("7-lane has no lane 7", KeyBindings.ForLane(7, 7).Length, 0);
        KeyBindings.SetKey(0, "d", 7);   // d is lane 1's key: swap
        Check("7-lane swap", KeyBindings.KeyName(0, 7) + KeyBindings.KeyName(1, 7), "ds");
        KeyBindings.ResetAll(7);
        Check("7-lane reset", KeyBindings.KeyName(0, 7) + KeyBindings.KeyName(1, 7), "sd");
        Check("5 and 4 untouched by 7", KeyBindings.KeyName(0, 5) + KeyBindings.KeyName(0, 4), "dd");
        Check("defaults text", KeyBindings.DefaultsText(7) + "|" + KeyBindings.DefaultsText(4), "S D F SPACE J K L|D F J K");
        KeyBindings.SetKey(2, "a", 5);
        Check("5-lane rebind", KeyBindings.KeyName(2, 5), "a");
        Check("4-lane unaffected by 5-lane rebind", Keys(), "dfjk");
        KeyBindings.SetKey(0, "a", 5);   // a is lane 2's key: swap, lane 2 gets "d"
        Check("5-lane swap", KeyBindings.KeyName(0, 5) + KeyBindings.KeyName(2, 5), "ad");
        KeyBindings.ResetAll(5);
        Check("5-lane reset", KeyBindings.KeyName(2, 5), "space");
        KeyBindings.SetKey(1, "z");
        KeyBindings.ResetAll(5);
        Check("resetting 5 leaves 4 alone", KeyBindings.KeyName(1), "z");
        KeyBindings.ResetAll();

        // No Fail setting
        Check("nofail default off", GameSettings.NoFail, false);
        GameSettings.NoFail = true;
        Check("nofail on", GameSettings.NoFail, true);
        GameSettings.NoFail = false;

        // Settings persist through GameSettings too
        Check("default speed", GameSettings.NoteSpeed, 7);
        Check("default approach", GameSettings.ApproachSec, 1.5f);
        PlayerPrefs.SetInt(GameSettings.NoteSpeedKey, 10);
        Check("speed 10 approach", GameSettings.ApproachSec, 0.75f);
        PlayerPrefs.SetInt(GameSettings.NoteSpeedKey, 1);
        Check("speed 1 approach", GameSettings.ApproachSec, 3f);

        Console.WriteLine(fails == 0 ? "ALL OK" : fails + " FAILED");
        if (fails != 0) Environment.Exit(1);   // run.sh and the build server stop on a failed suite
    }
}
