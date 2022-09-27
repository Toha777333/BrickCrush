using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public static class GameData
{
    public static int Balance { get; private set; }

    public static float DamageSaw { get; private set; }
    public static float SizeSaw { get; private set; }
    public static int CountSaw { get; private set; }

    public static int IndexCurrentLevel;
    public static int IndexCurrentSaw;

    private static bool _isInit = false;

    public static void Init()
    {
        if (_isInit)
            return;

        _isInit = true;

        IndexCurrentLevel = 0;
        IndexCurrentSaw = 0;

        DamageSaw = 10;
        SizeSaw = 2;
        CountSaw = 3;

        Balance = 0;
    }
}
