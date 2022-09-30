using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public static class GameData
{
    public static int Balance { get; private set; }

    public static float DamageSaw { get; private set; }
    public static float SizeSaw { get; private set; }
    public static int CountSaw { get; private set; }
    public static int IndexCountSaw { get; private set; }

    public static int IndexCurrentLevel;
    public static int IndexCurrentSaw;

    private static bool _isInit = false;

    public static void Init()
    {
        if (_isInit)
            return;

        _isInit = true;

        Balance = PlayerPrefs.GetInt(Irlix.Constants.BALANCE, 1000);
        IndexCountSaw = PlayerPrefs.GetInt(Irlix.Constants.INDEX_COUNT_SAW, 0);

        IndexCurrentLevel = 0;
        IndexCurrentSaw = 0;

        DamageSaw = 10;
        SizeSaw = 2;
        CountSaw = 3;

    }

    public static void Clear()
    {
        PlayerPrefs.SetInt(Irlix.Constants.BALANCE, 0);
    }

    public static void AddCoins(int coins)
    {
        Balance += coins;
        PlayerPrefs.SetInt(Irlix.Constants.BALANCE, Balance);
    }

    public static bool ReduceCoins(int coins)
    {
        if (coins > Balance)
            return false;

        Balance -= coins;
        PlayerPrefs.SetInt(Irlix.Constants.BALANCE, Balance);
        return true;
    }

    public static void IncreaseIndexCountSaw()
    {
        IndexCountSaw++;
        PlayerPrefs.SetInt(Irlix.Constants.INDEX_COUNT_SAW, IndexCountSaw);
    }
}
