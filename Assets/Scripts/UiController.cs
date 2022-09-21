using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class UiController : MonoBehaviour
{
    public PanelMenu PlMenu;
    public PanelGame PlGame;

    public void Init()
    {
        PlMenu.Init();
        PlGame.Init();

        Clear();
    }


    private void Clear()
    {
        PlMenu.Hide();
        PlGame.Hide();
    }
}
