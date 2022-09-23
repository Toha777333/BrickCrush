using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PanelMenu : MonoBehaviour
{
    public void Init()
    {
        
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

    public void OnClickTapToStart()
    {
        GameController.Controller.StartGame();
    }
}
