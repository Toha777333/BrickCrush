using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameController : MonoBehaviour
{
    public static GameController Controller;
    public static bool IsGame { get; private set; }

    public LevelController LevelController;
    public UiController UiController;

    public Config Config;

    public TestPlayer Player;

    private void Awake()
    {
        if(Controller != null)
        {
            Destroy(gameObject);
            return;
        }

        Controller = this;
    }

    private void Start()
    {
        GameData.Init();
        DataController.Init();
        
        UiController.Init();
        
        UiController.ShowPanelMenu();
        
        LoadLevel();

        IsGame = false;
    }

    private void LoadLevel()
    {
        LevelController.LoadLevel(DataController.GetIndexLevel());
    }

    public void StartGame()
    {
        IsGame = true;
        LevelController.StartGame();
        UiController.ShowPanelGame();
    }

    public void FinishLevel()
    {
        UiController.ShowPanelMenu();
        float result = LevelController.CurrentLevel.Crusher.CountCubePerLevel;

        if (result > 0)
            UiController.ShowPanelResult(result * DataController.CoinValue * DataController.MultiplierMoney);

        IsGame = false;

        LoadLevel();
    }

    public void RestartLevel()
    {
    }

    public void NextLevel()
    {
        DataController.IncreaseIndexLevel();
        GameData.ResetSaw();
        FinishLevel();
    }

    public void Restart()
    {
        UnityEngine.SceneManagement.SceneManager.LoadScene(0);
    }

}
