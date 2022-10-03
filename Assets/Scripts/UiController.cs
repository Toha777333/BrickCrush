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

    public void ShowPanelMenu()
    {
        Clear();
        PlMenu.Show();
    }

    public void ShowPanelGame()
    {
        Clear();
        PlGame.Show();
    }

    private void Clear()
    {
        PlMenu.Hide();
        PlGame.Hide();
    }

    public void ResetProgress()
    {
        GameData.Clear();
        UnityEngine.SceneManagement.SceneManager.LoadScene(0);
    }
}
