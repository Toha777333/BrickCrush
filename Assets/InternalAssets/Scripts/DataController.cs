using System.Collections.Generic;
using UnityEngine;

public static class DataController 
{
    private static Config _config => GameController.Controller.Config;

    public static float CoinValue => _config.CoinValue;
    public static int IndexCurrentLevel => GameData.IndexCurrentLevel;
    public static int IndexCompletedLevel => GameData.IndexCompletedLevel;

    public static List<SkinSaw> ListSkinSaw => _config.ListSkinSaw;

    //public static List<Level> ListLevels => _config.ListLevels;
    public static List<TextAsset> ListLevelsFiles => _config.ListLevelsFiles;

    public static List<Parameters> ListSizeSaw => _config.ListParametersSizeSaw;
    public static List<Parameters> ListCountSaw => _config.ListParametersCountSaw;
    public static List<Parameters> ListDMGSaw => _config.ListParametersDMGSaw;

    public static List<Parameters> ListTreadmillSize => _config.ListParametersTreadmillSize;
    public static List<Parameters> ListTreadmillSpeed => _config.ListParametersTreadmillSpeed;
    public static List<Parameters> ListMultiplierMoney => _config.ListParametersMultiplierMoney;

    public static SkinSaw CurrentSkinSaw => ListSkinSaw[GameData.IndexCurrentSaw];

    public static float SizeSaw => ListSizeSaw[GameData.IndexSizeSaw].Value;
    public static int CountSaw => (int)ListCountSaw[GameData.IndexCountSaw].Value;
    public static float DamageSaw => ListDMGSaw[GameData.IndexDMGSaw].Value;
    public static float MinSpeedSaw => ListDMGSaw[GameData.IndexDMGSaw].Value_2;

    public static float TreadmillSize => ListTreadmillSize[GameData.IndexTreadmillSize].Value;
    public static float TreadmillSpeed => ListTreadmillSpeed[GameData.IndexTreadmillSpeed].Value;
    public static float MultiplierMoney => ListMultiplierMoney[GameData.IndexMultiplierMoney].Value;

    public static void Init()
    {
        if (IndexCompletedLevel != IndexCurrentLevel)
        {
            if (IndexCompletedLevel < ListLevelsFiles.Count -1)
            {
                GameData.SaveIndexCurrentLevel(IndexCompletedLevel + 1);
            }
        }
    }

    public static int GetIndexLevel()
    {
        //Debug.Log($"IndexCurrentLevel {IndexCurrentLevel} - IndexCompletedLevel {IndexCompletedLevel} // {IndexCurrentLevel % ListLevelsFiles.Count}");

        if (IndexCompletedLevel == IndexCurrentLevel)
            return IndexCompletedLevel;

        return IndexCurrentLevel % ListLevelsFiles.Count;
    }

    public static void IncreaseIndexLevel()
    {
        int temp = IndexCompletedLevel + 1;
        if (temp >= ListLevelsFiles.Count)
        {
            GameData.SaveIndexCurrentLevel(IndexCurrentLevel + 1);
           // GameData.SaveIndexLevel(0);
        }
        else
        {
            GameData.SaveIndexCurrentLevel(temp);
            GameData.SaveIndexCompletedLevel(temp);
        }
    }

    public static void DecreaseIndexLevel()
    {
        int temp = IndexCompletedLevel - 1;
        if (temp >= 0)
        {
            GameData.SaveIndexCurrentLevel(temp);
            GameData.SaveIndexCompletedLevel(temp);
        }
    }
}
