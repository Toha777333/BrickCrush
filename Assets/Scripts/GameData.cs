using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public static class GameData
{
    private static bool _isInit = false;

    public static void Init()
    {
        if (_isInit)
            return;

        _isInit = true;

    }
}
