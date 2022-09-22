using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public static class GameData
{
    public static int IndexCurrentLevel;
    public static int IndexCurrentSaw;
    public static int CountMaxSaw;

    private static bool _isInit = false;

    public static void Init()
    {
        if (_isInit)
            return;

        _isInit = true;

        IndexCurrentLevel = 0;
        IndexCurrentSaw = 0;

        CountMaxSaw = 3;
    }
}
