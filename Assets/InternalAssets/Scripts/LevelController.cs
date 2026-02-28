using UnityEngine;

public class LevelController : MonoBehaviour
{
    public Level CurrentLevel;

    public void LoadLevel(int indexLevel)
    {
        if(DataController.ListLevelsFiles.Count == 0)
        {
            Debug.LogError("Нет уровней");
            return;
        }

        CurrentLevel.Init(DataController.ListLevelsFiles[indexLevel % DataController.ListLevelsFiles.Count].text);
    }

    public void StartGame()
    {
        CurrentLevel.StartGame();
    }
}
