using System;
using UnityEngine;
using Tabtale.TTPlugins;

public static class IntegrationManager
{
    public static void InitAwake()
    {
        TTPCore.Setup();
    }

    public static void InitStart()
    {
    }

    public static void OnLevelStart(int level)
    {
    }

    public static void OnLevelFinish(int level)
    {
    }

    public static void OnLevelLose(int level)
    {
    }

    public static void OnLevelRestart(int level)
    {
    }

    public static void ShowAdsBanner()
    {

    }

    public static bool ShowAdsReward(string placement, int level, Action rewardCallback = null)
    {
        return false;
    }

    public static void ShowAdsInter(string placement, int level)
    {

    }

    public static void OnVideoAdsAvailable(string adType, string placement, string result)
    {

    }

    public static void OnVideoAdsStarted(string adType, string placement, string result)
    {

    }

    public static void OnVideoAdsWatch(string adType, string placement, string result, int level)
    {

    }
}
