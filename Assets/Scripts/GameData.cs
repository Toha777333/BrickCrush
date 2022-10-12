using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public static class GameData
{
    public static float Balance { get; private set; }
    public static bool IsSoundEnabled { get; private set; }

    public static int IndexCountSaw { get; private set; }
    public static int IndexSizeSaw { get; private set; }
    public static int IndexDMGSaw { get; private set; }

    public static int IndexTreadmillSize { get; private set; }
    public static int IndexTreadmillSpeed { get; private set; }
    public static int IndexMultiplierMoney { get; private set; }

    public static int IndexCurrentLevel { get; private set; }
    public static int IndexCompletedLevel { get; private set; }
    public static int IndexCurrentSaw { get; private set; }

    public static string[] MassivUnlockSkins { get; private set; }

    public static void Init()
    {
        Balance = PlayerPrefs.GetFloat(Irlix.Constants.BALANCE, 100000000.5f);
        IsSoundEnabled = PlayerPrefs.GetInt(Irlix.Constants.SOUND_ENABLED, 1) == 1 ? true : false;

        IndexCountSaw = PlayerPrefs.GetInt(Irlix.Constants.INDEX_COUNT_SAW, 0);
        IndexSizeSaw = PlayerPrefs.GetInt(Irlix.Constants.INDEX_SIZE_SAW, 0);
        IndexDMGSaw = PlayerPrefs.GetInt(Irlix.Constants.INDEX_DMG_SAW, 0);

        IndexTreadmillSize = PlayerPrefs.GetInt(Irlix.Constants.INDEX_TREADMILL_SIZE, 0);
        IndexTreadmillSpeed = PlayerPrefs.GetInt(Irlix.Constants.INDEX_TREADMILL_SPEED, 0);
        IndexMultiplierMoney = PlayerPrefs.GetInt(Irlix.Constants.INDEX_MULTIPLIER_MONEY, 0);

        IndexCurrentLevel = PlayerPrefs.GetInt(Irlix.Constants.INDEX_CURRENT_LEVEL, 0);
        IndexCompletedLevel = PlayerPrefs.GetInt(Irlix.Constants.INDEX_COMPLETED_LEVEL, 0);
        IndexCurrentSaw = PlayerPrefs.GetInt(Irlix.Constants.INDEX_CURRENT_SAW, 0);

        string temp = PlayerPrefs.GetString(Irlix.Constants.MASSIV_UNLOCK_SKINS, MassToString(GetCleanMassivUnlockSkins()));
        MassivUnlockSkins = StringToMass(temp);
    }

    public static void ResetSaw()
    {
        IndexCountSaw = 0;
        IndexSizeSaw = 0;
        IndexDMGSaw = 0;

        PlayerPrefs.SetInt(Irlix.Constants.INDEX_COUNT_SAW, IndexCountSaw);
        PlayerPrefs.SetInt(Irlix.Constants.INDEX_SIZE_SAW, IndexSizeSaw);
        PlayerPrefs.SetInt(Irlix.Constants.INDEX_DMG_SAW, IndexDMGSaw);
    }

    private static string[] GetCleanMassivUnlockSkins()
    {
        string[] result = new string[DataController.ListSkinSaw.Count];
        for (int i = 0; i < result.Length; i++)
            result[i] = i == 0 ? "1" : "0";

        return result;
    }

    private static string MassToString(string[] mass)
    {
        return string.Join(";", mass);
    }

    private static string[] StringToMass(string str)
    {
        return str.Split(';');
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

    public static void SetSoundEnabled(bool value)
    {
        IsSoundEnabled = value;
        PlayerPrefs.SetInt(Irlix.Constants.SOUND_ENABLED, IsSoundEnabled ? 1:0);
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

    public static void UnlockSkin(int index)
    {
        MassivUnlockSkins[index] = "1";
        PlayerPrefs.SetString(Irlix.Constants.MASSIV_UNLOCK_SKINS, MassToString(MassivUnlockSkins));
    }

    public static void SetIndexCurrentSaw(int index)
    {
        IndexCurrentSaw = index;
        PlayerPrefs.SetInt(Irlix.Constants.INDEX_CURRENT_SAW, IndexCurrentSaw);
    }

    public static void SaveIndexCurrentLevel(int indexLevel)
    {
        IndexCurrentLevel = indexLevel;
        PlayerPrefs.SetInt(Irlix.Constants.INDEX_CURRENT_LEVEL, IndexCurrentLevel);
    }
    
    public static void SaveIndexCompletedLevel(int indexLevel)
    {
        IndexCompletedLevel = indexLevel;
        PlayerPrefs.SetInt(Irlix.Constants.INDEX_COMPLETED_LEVEL, IndexCompletedLevel);
    }
}
