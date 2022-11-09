using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ShopDefault : MonoBehaviour
{
    public BuyButton BuyButtonSizeSaw;
    public BuyButton BuyButtonCountSaw;
    public BuyButton BuyButtonDMGSaw;

    public void Show()
    {
        gameObject.SetActive(true);
        BuyButtonSizeSaw.UpdateButtonState(GameData.IndexSizeSaw, DataController.ListSizeSaw, BuySizeSaw);
        BuyButtonCountSaw.UpdateButtonState(GameData.IndexCountSaw, DataController.ListCountSaw, BuyCountSaw);
        BuyButtonDMGSaw.UpdateButtonState(GameData.IndexDMGSaw, DataController.ListDMGSaw, BuyDMGSaw);
    }

    public void Hide()
    {
        gameObject.SetActive(false);
    }

    public void BuySizeSaw()
    {
        if (!GameData.ReduceCoins(DataController.ListSizeSaw[GameData.IndexSizeSaw + 1].Price))
            return;

        GameData.IncreaseIndexSizeSaw();
        BuyButtonSizeSaw.UpdateButtonState(GameData.IndexSizeSaw, DataController.ListSizeSaw, BuySizeSaw);
        GameController.Controller.LevelController.CurrentLevel._currentSaw.UpdateSizeSaw();
    }

    private void BuyCountSaw()
    {
        if (!GameData.ReduceCoins(DataController.ListCountSaw[GameData.IndexCountSaw + 1].Price))
            return;

        GameData.IncreaseIndexCountSaw();
        GameController.Controller.LevelController.CurrentLevel.SetMaxCountSaw();
        BuyButtonCountSaw.UpdateButtonState(GameData.IndexCountSaw, DataController.ListCountSaw, BuyCountSaw);
    }

    private void BuyDMGSaw()
    {
        if (!GameData.ReduceCoins(DataController.ListDMGSaw[GameData.IndexDMGSaw + 1].Price))
            return;

        GameData.IncreaseIndexDMGSaw();
        BuyButtonDMGSaw.UpdateButtonState(GameData.IndexDMGSaw, DataController.ListDMGSaw, BuyDMGSaw);
    }
}
