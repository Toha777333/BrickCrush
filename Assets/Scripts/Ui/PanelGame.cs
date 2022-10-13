using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class PanelGame : MonoBehaviour
{
    public TMP_Text TextCoins;
    public TMP_Text TextLevel;
    public Image ProgressLevel;

    [Space]
    public List<TextIncome> ListTextIncome;

    private float _balance = 0;
    private int _indexTextIncome;

    public void Init()
    {
        _balance = -1;
        _indexTextIncome = 0;
    }

    private void FixedUpdate()
    {
        if (_balance == GameData.Balance)
            return;

        UpdateTextBalance();
        //_balance = GameData.Balance;
        //TextCoins.text = Mathf.Floor(_balance).ToString();
    }

    private void UpdateTextBalance()
    {
        _balance = GameData.Balance;
        TextCoins.text = Mathf.Floor(_balance).ToString();
    }

    public void SetIncome(float value)
    {
        if (value <= 0)
            return;

        ListTextIncome[_indexTextIncome].TextCoins.text = Mathf.Floor(value).ToString();
        ListTextIncome[_indexTextIncome].AnimatorTextIncome.SetTrigger(Irlix.Constants.ANIMATION_TAG_PLAY);

        _indexTextIncome++;
        if (_indexTextIncome >= ListTextIncome.Count)
            _indexTextIncome = 0;
    }

    public void Show()
    {
        if(DataController.IndexCurrentLevel == DataController.IndexCompletedLevel)
            TextLevel.text = $"Level {DataController.IndexCompletedLevel + 1}";
        else
            TextLevel.text = $"New levels coming soon!";

        UpdateProgressLevel(0);
        SetActive(true);
        UpdateTextBalance();
    }

    public void Hide()
    {
        SetActive(false);
    }

    private void SetActive(bool isActive)
    {
        gameObject.SetActive(isActive);
    }

    public void OnClickButtonHome()
    {
        GameController.Controller.RestartLevel();
    }

    public void UpdateProgressLevel(float value)
    {
        ProgressLevel.fillAmount = value;
    }
}
