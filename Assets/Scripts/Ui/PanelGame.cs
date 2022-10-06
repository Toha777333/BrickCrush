using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class PanelGame : MonoBehaviour
{
    public TMP_Text TextLevel;
    public Image ProgressLevel;

    public void Init()
    {
        TextLevel.text = $"Level {GameData.IndexCurrentLevel+1}";
        UpdateProgressLevel(0);
    }

    public void Show()
    {
        SetActive(true);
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
        GameController.Controller.FinishLevel();
    }

    public void UpdateProgressLevel(float value)
    {
        ProgressLevel.fillAmount = value;
    }
}
