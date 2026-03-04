using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using YG;

public class BuyButton : MonoBehaviour
{
    public Button ButtonBuy;
    public Image Icon;
    public TMP_Text TextPrice;

    private Action _actionPurchase;
    private Action<int> _actionClickSkin;
    private int _price = 0;
    private bool _isActiveButton;
    private bool _isInteractableButton;

    private bool _isSkin;
    private int _currentIndex;

    public void UpdateButtonState(int currentIndex, List<Parameters> listParameters, Action actionPurchase)
    {
        _isSkin = false;

        _isActiveButton = currentIndex < listParameters.Count - 1;
        _isInteractableButton = _isActiveButton;
        SetInteractableButton(_isInteractableButton);

        if (_isActiveButton)
            _price = (int)listParameters[currentIndex +1].Price;

        _actionPurchase = actionPurchase;

        if (!_isActiveButton)
            TextPrice.text = YG2.lang == "ru" ? "Максимум" : "Maximum";
        else
            TextPrice.text = $"$ {_price}";
    }

    public void UpdateButtonState(int currentIndex, Action <int> actionClickSkin)
    {
        _isSkin = true;
        _currentIndex = currentIndex;

        _isActiveButton = currentIndex != GameData.IndexCurrentSaw;

        _isInteractableButton = _isActiveButton;
        SetInteractableButton(_isInteractableButton);

        if (GameData.MassivUnlockSkins[currentIndex] == "0")
            _price = (int)DataController.ListSkinSaw[currentIndex].Price;
        else
            _price = 0;

        _actionClickSkin = actionClickSkin;

        if (_price == 0)
        {
            if (_isActiveButton)
                TextPrice.text = YG2.lang == "ru" ? "Разлочено": "Unlocked";
            else
                TextPrice.text = YG2.lang == "ru" ? "Выбрано" : "Selected";
        }
        else
            TextPrice.text = $"$ {_price}";

        Icon.sprite = DataController.ListSkinSaw[currentIndex].Icon;
    }

    private void FixedUpdate()
    {
        if (!_isActiveButton)
            return;

        if (_isInteractableButton)
        {
            if (_price > GameData.Balance)
                SetInteractableButton(false);
        }
        else
        {
            if (_price <= GameData.Balance)
                SetInteractableButton(true);
        }
    }

    public void OnClickPurchase()
    {
        if (_isSkin)
        {
            _actionClickSkin?.Invoke(_currentIndex);
        }
        else
        {
            if (_price <= GameData.Balance)
                _actionPurchase?.Invoke();
        }
    }

    private void SetInteractableButton(bool value)
    {
        _isInteractableButton = value;
        ButtonBuy.interactable = _isInteractableButton;
    }
}
