using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public static class DataController 
{
    private static Config _config => GameController.Controller.Config;

    public static List<Parameters> ListSizeSaw => _config.ListParametersSizeSaw;
    public static List<Parameters> ListCountSaw => _config.ListParametersCountSaw;
    public static List<Parameters> ListDMGSaw => _config.ListParametersDMGSaw;

    public static float SizeSaw => ListSizeSaw[GameData.IndexSizeSaw].Value;
    public static float DamageSaw => ListDMGSaw[GameData.IndexDMGSaw].Value;
    public static int CountSaw => (int)ListCountSaw[GameData.IndexCountSaw].Value;


}
