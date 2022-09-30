using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public static class DataController 
{
    private static Config _config => GameController.Controller.Config;

    public static int CountSawLength => _config.ListParametersCountSaw.Count;
    public static List<Parameters> ListCountSaw => _config.ListParametersCountSaw;
    public static Parameters CountSaw => _config.ListParametersCountSaw[Mathf.Min(GameData.IndexCountSaw, _config.ListParametersCountSaw.Count - 1)];
    public static int CountSawValue => (int)_config.ListParametersCountSaw[Mathf.Min(GameData.IndexCountSaw, _config.ListParametersCountSaw.Count - 1)].Value;
    
}
