using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ShapeGenerator : MonoBehaviour
{
    private Cube PrefabCube => GameController.Controller.Config.PrefabCube;

    public int CountCube { get; private set; }

    public Texture2D ShapeTexture;

    public float StartPosY = 0;
    public int CountX = 30;
    public int CountY = 30;

    private float _offset;
    private float _factorX;
    private float _factorY;

    public void Init()
    {
        _factorX = ShapeTexture.width / (CountX * 1f);
        _factorY = ShapeTexture.width / (CountY * 1f);

        _offset = PrefabCube.transform.localScale.x;

        GenerateTargets();
    }

    private void GenerateTargets()
    {
        float posY, posX;
        CountCube = 0;

        for (int y = 0; y < CountY; y++)
        {
            posY = StartPosY + y * _offset;
            posX = -(CountX * _offset / 2);

            for (int x = 0; x < CountX; x++)
            {
                Color color = ShapeTexture.GetPixel(GetCoordPixel(x, _factorX), GetCoordPixel(y, _factorY));

                if (color.a != 0)
                {
                    Cube cube = Instantiate(PrefabCube, new Vector3(posX, posY, 0), Quaternion.identity, transform);
                    cube.Init(color);
                    //cube.RenderCube.material.color = color;
                    CountCube++;
                }

                posX += _offset;
            }
        }
    }

    private int GetCoordPixel(int coord, float factor)
    {
        return (int)(coord * factor + factor / 2);
    }
}
