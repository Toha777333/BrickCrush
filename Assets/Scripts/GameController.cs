using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameController : MonoBehaviour
{
    public static GameController Controller;
    public static bool IsGame { get; private set; }

    public LevelController LevelController;
    public UiController UiController;
    public SoundController SoundController;

    public Config Config;

    public TestPlayer Player;

    public LayerMask LayerTarget;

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
        SoundController.Init();
        
        LoadLevel();

        IsGame = false;
    }

    private void Update()
    {

#if UNITY_EDITOR
        //  Debug.Log(Time.time);

        if (Input.GetKeyDown(KeyCode.C))
            UiController.ResetProgress();

        if (Input.GetKeyDown(KeyCode.V))
            UnityEngine.SceneManagement.SceneManager.LoadScene(0);

        //if (Input.GetKeyDown(KeyCode.Space))
        //    ScreenshotUtils.MakeScrenshot();

        //if (Input.GetKeyDown(KeyCode.W))
        //    Time.timeScale = 1;

        //if (Input.GetKeyDown(KeyCode.E))
        //    Time.timeScale = 0.1f;

        //if (Input.GetKeyDown(KeyCode.R))
        //    Time.timeScale = 0;
#endif
    }

    private void LoadLevel()
    {
        LevelController.LoadLevel(DataController.GetIndexLevel());
        SoundController.StopCrush();
    }

    public void StartGame()
    {
        IsGame = true;
        LevelController.StartGame();
        UiController.ShowPanelGame();
    }

    public void FinishLevel(bool isRestart, bool isLose)
    {
        if (!IsGame)
            return;

        //UiController.ShowPanelMenu();

        UiController.ShowPanelResult(
            LevelController.CurrentLevel.Crusher.CountCubePerLevel * DataController.CoinValue * DataController.MultiplierMoney,
            isRestart,
            isLose);

        IsGame = false;
        SoundController.StopCrush();
        
        Invoke("DelayLoadLevel", 1);
        //LoadLevel();
    }

    private void DelayLoadLevel()
    {
        UiController.ShowPanelMenu(false);
        LoadLevel();
    }

    public void OffSound()
    {
        GameData.SetSoundEnabled(false);
        SoundController.OffSound();
    }

    public void OnSound()
    {
        GameData.SetSoundEnabled(true);
        SoundController.OnSound();
    }

    public void RestartLevel()
    {
        Debug.Log("RestartLevel");
        FinishLevel(true, false);
    }

    public void LoseLevel()
    {
        Debug.Log("LoseLevel");
        FinishLevel(true, true);
    }

    public void NextLevel()
    {
        Debug.Log("NextLevel");

        if (!IsGame)
            return;

        DataController.IncreaseIndexLevel();
        GameData.ResetSaw();
        FinishLevel(false,false);
    }

    public void Restart()
    {
        UnityEngine.SceneManagement.SceneManager.LoadScene(0);
    }

}
