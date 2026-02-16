using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "Config", menuName = "Irlix/Config")]
public sealed class Config : ScriptableObject
{
    [Header("Кубики")]
    public Cube PrefabCube;
    public float CubeDurability = 10;

    [Header("Монеты")]
    public int CoinValue = 1;
    public GameObject PrefabCoin_1;
    public GameObject PrefabCoin_2;
    public GameObject PrefabCoin_3;

    [Header("Пилы")]
    public float SpeedSawMax = 15;
    public float SawHP = 10f;
    public float SawSpeedRotation= 300f;
    public float SpeedChangesTime = .5f;
    public float DestructionSaw = 1;
    public float DestroySizeSaw = .5f;

    [Header("Уровни")]
    public List<Level> ListLevels;
    public List<TextAsset> ListLevelsFiles;

    [Space]
    public LayerMask LayerPlayer;
    public LayerMask LayerWall;
    public LayerMask LayerCube;

    [Header("Скины пил")]
    public List<SkinSaw> ListSkinSaw;

    [Header("Количество пил")]
    public List<Parameters> ListParametersCountSaw;
    [Header("Размер пил")]
    public List<Parameters> ListParametersSizeSaw;
    [Header("Урон пил")]
    public List<Parameters> ListParametersDMGSaw;

    [Header("Длина дорожки")]
    public List<Parameters> ListParametersTreadmillSize;
    [Header("Скорость дорожки")]
    public List<Parameters> ListParametersTreadmillSpeed;
    [Header("Множитель монет")]
    public List<Parameters> ListParametersMultiplierMoney;
}

[System.Serializable]
public class Parameters
{
    public int Price;
    public float Value;
    public float Value_2;
}

[System.Serializable]
public class SkinSaw
{
    public int Price;
    public Saw Prefab;
    public Sprite Icon;
}
