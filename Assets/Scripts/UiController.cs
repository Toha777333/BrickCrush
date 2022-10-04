using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class UiController : MonoBehaviour
{
    public PanelMenu PlMenu;
    public PanelGame PlGame;
    public PanelResult PlResult;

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

    public void ShowPanelResult(float result)
    {
        PlResult.Show(result);
    }

    private void Clear()
    {
        PlMenu.Hide();
        PlGame.Hide();
        PlResult.Hide();
    }

    public void ResetProgress()
    {
        GameData.Clear();
        UnityEngine.SceneManagement.SceneManager.LoadScene(0);
    }
}
