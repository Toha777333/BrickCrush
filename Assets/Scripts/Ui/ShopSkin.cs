using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ShopSkin : MonoBehaviour
{
    public List<BuyButton> ListButtons;

    public void Show()
    {
        gameObject.SetActive(true);

        for(int i =0; i< ListButtons.Count; i++)
            ListButtons[i].UpdateButtonState(i, BuySizeSaw);
    }

    public void Hide()
    {
        gameObject.SetActive(false);
    }

    private void BuySizeSaw(int index)
    {
        if (GameData.MassivUnlockSkins[index] == "0")
        {
            if (GameData.ReduceCoins(DataController.ListSkinSaw[index].Price))
                GameData.UnlockSkin(index);
        }

        GameData.SetIndexCurrentSaw(index);
        GameController.Controller.LevelController.CurrentLevel.UpdateSawIcon();
        Show();
    }
}
