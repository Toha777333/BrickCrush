using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public static class GameData
{
    public static float Balance { get; private set; }

    public static int IndexCountSaw { get; private set; }
    public static int IndexSizeSaw { get; private set; }
    public static int IndexDMGSaw { get; private set; }

    public static int IndexTreadmillSize { get; private set; }
    public static int IndexTreadmillSpeed { get; private set; }
    public static int IndexMultiplierMoney { get; private set; }

    public static int IndexCurrentLevel { get; private set; }
    public static int IndexCurrentSaw { get; private set; }

    public static void Init()
    {
        Balance = PlayerPrefs.GetFloat(Irlix.Constants.BALANCE, 100000.5f);

        IndexCountSaw = PlayerPrefs.GetInt(Irlix.Constants.INDEX_COUNT_SAW, 0);
        IndexSizeSaw = PlayerPrefs.GetInt(Irlix.Constants.INDEX_SIZE_SAW, 0);
        IndexDMGSaw = PlayerPrefs.GetInt(Irlix.Constants.INDEX_DMG_SAW, 0);

        IndexTreadmillSize = PlayerPrefs.GetInt(Irlix.Constants.INDEX_TREADMILL_SIZE, 0);
        IndexTreadmillSpeed = PlayerPrefs.GetInt(Irlix.Constants.INDEX_TREADMILL_SPEED, 0);
        IndexMultiplierMoney = PlayerPrefs.GetInt(Irlix.Constants.INDEX_MULTIPLIER_MONEY, 0);

        IndexCurrentLevel = 0;
        IndexCurrentSaw = 0;
    }

    public static void Clear()
    {
        PlayerPrefs.DeleteAll();
    }

    public static void AddCoins(float coins)
    {
        Balance += coins;
        PlayerPrefs.SetFloat(Irlix.Constants.BALANCE, Balance);
    }

    public static bool ReduceCoins(int coins)
    {
        if (coins > Balance)
            return false;

        Balance -= coins;
        PlayerPrefs.SetFloat(Irlix.Constants.BALANCE, Balance);
        return true;
    }

    public static void IncreaseIndexCountSaw()
    {
        IndexCountSaw++;
        PlayerPrefs.SetInt(Irlix.Constants.INDEX_COUNT_SAW, IndexCountSaw);
    }

    public static void IncreaseIndexSizeSaw()
    {
        IndexSizeSaw++;
        PlayerPrefs.SetInt(Irlix.Constants.INDEX_SIZE_SAW, IndexSizeSaw);
    }

    public static void IncreaseIndexDMGSaw()
    {
        IndexDMGSaw++;
        PlayerPrefs.SetInt(Irlix.Constants.INDEX_DMG_SAW, IndexDMGSaw);
    }

    public static void IncreaseIndexTreadmillSize()
    {
        IndexTreadmillSize++;
        PlayerPrefs.SetInt(Irlix.Constants.INDEX_TREADMILL_SIZE, IndexTreadmillSize);
    }

    public static void IncreaseIndexTreadmillSpeed()
    {
        IndexTreadmillSpeed++;
        PlayerPrefs.SetInt(Irlix.Constants.INDEX_TREADMILL_SPEED, IndexTreadmillSpeed);
    }

    public static void IncreaseIndexMultiplierMoney()
    {
        IndexMultiplierMoney++;
        PlayerPrefs.SetInt(Irlix.Constants.INDEX_MULTIPLIER_MONEY, IndexMultiplierMoney);
    }
}
