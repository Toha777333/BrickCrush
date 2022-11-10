using UnityEngine;

public static class IntegrationManager
{
    public static void OnLevelStart(int level)
    {
        Debug.Log($"OnLevelStart {level}");
        YsoCorp.GameUtils.YCManager.instance.OnGameStarted(level);
    }

    public static void OnLevelFinish(bool isLevelCompleted)
    {
        Debug.Log($"OnLevelFinish {isLevelCompleted}");
        YsoCorp.GameUtils.YCManager.instance.OnGameFinished(isLevelCompleted);
    }

}
