using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TestGenerateLevel : MonoBehaviour
{
    public Texture2D TestTexture;
    public Cube TestCube;

    public int CountX = 30;
    public int CountY = 30;
    public float StartPosY = 5;
    public float Offset = 1;

    [Space]
    public float FactorX;
    public float FactorY;

    private void Start()
    {
        FactorX = TestTexture.width / (CountX * 1f);
        FactorY = TestTexture.width / (CountY * 1f);

        Offset = TestCube.transform.localScale.x;

        GenerateTargets();
    }

    private void GenerateTargets()
    {
        float posY;
        float posX;
        for (int y = 0; y < CountY; y++)
        {
            posY = StartPosY + y * Offset;
            posX = -(CountX * Offset / 2);
            for (int x = 0; x < CountX; x++)
            {
                Color color = TestTexture.GetPixel(GetCoordPixel(x, FactorX), GetCoordPixel(y, FactorY));

                //if (color.a != 0)
                //{
                    Cube cube = Instantiate(TestCube, new Vector3(posX, posY, 0), Quaternion.identity, transform);
                    cube.RenderCube.material.color = color;
                    //PrefabUtility.InstantiatePrefab(object);
                //}

                posX += Offset;
            }
        }
    }

    private int GetCoordPixel(int coord, float factor)
    {
        return (int)(coord * factor + factor / 2);
    }
}
