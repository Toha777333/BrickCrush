using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameController : MonoBehaviour
{
    public static GameController Controller;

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
        UiController.Init();
        LoadLevel();
    }

    private void LoadLevel()
    {
        LevelController.LoadLevel(0);
    }

    public void StartGame()
    {

    }

    public void RestartLevel()
    {

    }

    public void NextLevel()
    {

    }

    public void Restart()
    {
        UnityEngine.SceneManagement.SceneManager.LoadScene(0);
    }

}
