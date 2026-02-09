using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ShopUpgrade : MonoBehaviour
{
    public BuyButton BuyButtonTreadmillSize;
    public BuyButton BuyButtonTreadmillSpeed;
    public BuyButton BuyButtonMultiplierMoney;

    public void Show()
    {
        gameObject.SetActive(true);

        BuyButtonTreadmillSize.UpdateButtonState(GameData.IndexTreadmillSize, DataController.ListTreadmillSize, BuyTreadmillSize);
        BuyButtonTreadmillSpeed.UpdateButtonState(GameData.IndexTreadmillSpeed, DataController.ListTreadmillSpeed, BuyTreadmillSpeed);
        BuyButtonMultiplierMoney.UpdateButtonState(GameData.IndexMultiplierMoney, DataController.ListMultiplierMoney, BuyMultiplierMoney);
    }

    public void Hide()
    {
        gameObject.SetActive(false);
    }

    private void BuyTreadmillSize()
    {
        if (!GameData.ReduceCoins(DataController.ListTreadmillSize[GameData.IndexTreadmillSize + 1].Price))
            return;

        GameData.IncreaseIndexTreadmillSize();
        GameController.Controller.LevelController.CurrentLevel.UpdateTransporterSize();
        BuyButtonTreadmillSize.UpdateButtonState(GameData.IndexTreadmillSize, DataController.ListTreadmillSize, BuyTreadmillSize);
    }

    private void BuyTreadmillSpeed()
    {
        if (!GameData.ReduceCoins(DataController.ListTreadmillSpeed[GameData.IndexTreadmillSpeed + 1].Price))
            return;

        GameData.IncreaseIndexTreadmillSpeed();
        GameController.Controller.LevelController.CurrentLevel.UpdateTransporterSpeed();
        BuyButtonTreadmillSpeed.UpdateButtonState(GameData.IndexTreadmillSpeed, DataController.ListTreadmillSpeed, BuyTreadmillSpeed);
    }

    private void BuyMultiplierMoney()
    {
        if (!GameData.ReduceCoins(DataController.ListMultiplierMoney[GameData.IndexMultiplierMoney + 1].Price))
            return;

        GameData.IncreaseIndexMultiplierMoney();
        BuyButtonMultiplierMoney.UpdateButtonState(GameData.IndexMultiplierMoney, DataController.ListMultiplierMoney, BuyMultiplierMoney);
    }
}
