using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System;

public class BuyButton : MonoBehaviour
{
    public Button ButtonBuy;
    public TMP_Text TextPrice;

    private Action _actionPurchase;
    private int _price = 0;
    private bool _isActiveButton;
    private bool _isInteractableButton;


    public void UpdateButtonState(int currentIndex, List<Parameters> listParameters, Action actionPurchase)
    {
        _isActiveButton = currentIndex < listParameters.Count - 1;
        _isInteractableButton = _isActiveButton;
        SetInteractableButton(_isInteractableButton);

        if (_isActiveButton)
            _price = (int)listParameters[currentIndex +1].Price;

        _actionPurchase = actionPurchase;

        if (!_isActiveButton)
            TextPrice.text = "Maximum";
        else
            TextPrice.text = $"$ {_price}";
    }

    public void UpdateButtonState(bool isActiveSkin, SkinSaw listSkins, Action actionPurchase)
    {
        _isActiveButton = isActiveSkin;
        _isInteractableButton = _isActiveButton;
        SetInteractableButton(_isInteractableButton);

        if (_isActiveButton)
            _price = (int)listSkins.Price;

        _actionPurchase = actionPurchase;

        if (!_isActiveButton)
            TextPrice.text = "Maximum";
        else
            TextPrice.text = $"$ {_price}";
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
        if (_price <= GameData.Balance)
            _actionPurchase?.Invoke();
    }

    private void SetInteractableButton(bool value)
    {
        _isInteractableButton = value;
        ButtonBuy.interactable = _isInteractableButton;
    }
}
