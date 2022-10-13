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

    public void ShowPanelMenu(bool isClearShow = true)
    {
        if(isClearShow)
            Clear();

        PlGame.Hide();
        PlMenu.Show();
    }

    public void ShowPanelGame()
    {
        Clear();
        PlGame.Show();
    }

    public void ShowPanelResult(float result, bool isRestart, bool isLose)
    {
        PlResult.Show(result, isRestart, isLose);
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

    public void TestLevelNext()
    {
        DataController.IncreaseIndexLevel();
        UnityEngine.SceneManagement.SceneManager.LoadScene(0);
    }

    public void TestLevelBack()
    {
        DataController.DecreaseIndexLevel();
        UnityEngine.SceneManagement.SceneManager.LoadScene(0);
    }

    public void TestAddCoins()
    {
        GameData.AddCoins(90000);
    }
}
