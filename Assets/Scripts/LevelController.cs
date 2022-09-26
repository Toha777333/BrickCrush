using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LevelController : MonoBehaviour
{
    public List<Level> ListLevels => GameController.Controller.Config.ListLevels;

    public Level CurrentLevel;

    public int CountX = 10;
    public int CountY = 10;
    public float StartPosY = 5;
    public float Offset = 1;

    public void LoadLevel(int indexLevel)
    {
        if(ListLevels.Count == 0)
        {
            Debug.LogError("Нет уровней");
            return;
        }

        if (CurrentLevel != null)
            Destroy(CurrentLevel.gameObject);

        CurrentLevel = Instantiate(ListLevels[indexLevel % ListLevels.Count], transform);
        CurrentLevel.Init();
    }

    public void StartGame()
    {
        CurrentLevel.StartGame();
    }

    //private void GenerateTargets()
    //{
    //    float posY;
    //    float posX;
    //    for (int y = 0; y < CountY; y++)
    //    {
    //        posY = StartPosY + y * Offset;
    //        posX = -(CountX * Offset / 2);
    //        for (int x = 0; x < CountY; x++)
    //        {
    //            Instantiate(GameController.Controller.Config.PrefabCube, new Vector3(posX, posY, 0), Quaternion.identity, transform);
    //            posX += Offset;
    //        }
    //    }
    //}
}
