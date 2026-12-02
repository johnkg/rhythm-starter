using System;
using UnityEngine;

static class LaneStyleTests
{
    static int fails;
    static void Check(string name, object got, object want)
    {
        bool ok = got.ToString() == want.ToString();
        if (!ok) fails++;
        Console.WriteLine((ok ? "PASS " : "FAIL ") + name + "  got=" + got + " want=" + want);
    }
    static string Key(Color c) => c.r + "," + c.g + "," + c.b;

    static void Main()
    {
        var seen = new System.Collections.Generic.HashSet<string>();
        for (int i = 0; i < 5; i++) seen.Add(Key(LaneStyle.NoteColor(i, 5)));
        Check("5 lanes: 5 different colours", seen.Count, 5);

        Check("4 lanes: outer lanes match", Key(LaneStyle.NoteColor(0, 4)), Key(LaneStyle.NoteColor(3, 4)));
        Check("4 lanes: inner lanes match", Key(LaneStyle.NoteColor(1, 4)), Key(LaneStyle.NoteColor(2, 4)));
        Check("4 lanes: outer differs from inner", Key(LaneStyle.NoteColor(0, 4)) != Key(LaneStyle.NoteColor(1, 4)), true);
        // 7 lanes: white blue white yellow white blue white
        Check("7 lanes: mirrored", Key(LaneStyle.NoteColor(0, 7)) + Key(LaneStyle.NoteColor(1, 7)) + Key(LaneStyle.NoteColor(2, 7)),
              Key(LaneStyle.NoteColor(6, 7)) + Key(LaneStyle.NoteColor(5, 7)) + Key(LaneStyle.NoteColor(4, 7)));
        Check("7 lanes: centre is its own colour", Key(LaneStyle.NoteColor(3, 7)) != Key(LaneStyle.NoteColor(2, 7)) && Key(LaneStyle.NoteColor(3, 7)) != Key(LaneStyle.NoteColor(1, 7)), true);
        Check("7 lanes: blue differs from white", Key(LaneStyle.NoteColor(1, 7)) != Key(LaneStyle.NoteColor(0, 7)), true);
        Check("opaque", LaneStyle.NoteColor(2, 5).a, 1f);
        Check("odd lane count does not crash", Key(LaneStyle.NoteColor(1, 3)) != "", true);

        Console.WriteLine(fails == 0 ? "ALL OK" : fails + " FAILED");
        if (fails != 0) Environment.Exit(1);
    }
}
