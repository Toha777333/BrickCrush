using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameController : MonoBehaviour
{
    public static GameController Controller;

    public Transform PrefabCube;
    public int CountX = 10;
    public int CountY = 10;
    public float StartPosY = 5;
    public float Offset = 1;

    public TestPlayer Player;
    public LayerMask LayerPlayer;
    public LayerMask LayerWall;
    public LayerMask LayerCube;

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
        float posY;
        float posX;
        for(int y =0; y < CountY; y++)
        {
            posY = StartPosY + y * Offset;
            posX = -(CountX * Offset / 2);
            for (int x = 0; x < CountY; x++)
            {
                Instantiate(PrefabCube, new Vector3(posX, posY, 0), Quaternion.identity, transform);
                posX += Offset;
            }
        }
    }

    public void Restart()
    {
        UnityEngine.SceneManagement.SceneManager.LoadScene(0);
    }

}
