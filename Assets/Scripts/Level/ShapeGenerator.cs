using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ShapeGenerator : MonoBehaviour
{
    private Cube PrefabCube => GameController.Controller.Config.PrefabCube;

    public int CountCube { get; private set; }

    //[Space]
    //public Renderer RendererBackgroundTopBase;
    //public Renderer RendererBackgroundBottomBase;

    //[Space]
    //public Texture TextureBackgroundTopBase;
    //public Texture TextureBackgroundBottomBase;

    //[Space]
    //public TextureMovement RendererBackgroundTopMoving;
    //public Texture TextureBackgroundTopMoving;
    //public float Speed;
    //public Vector2 Direction;

    [Space]
    public Texture2D ShapeTexture;

    public float StartPosY = 0;
    public float StartPosX = 0;
    public float StartPosZ = 0;
    public float SizeCube = 0.4f;
    public float CountX = 30;
    public float CountY = 30;

    private float _offset;
    private float _factorX;
    private float _factorY;

    public void Init()
    {
        _factorX = ShapeTexture.width / CountX;
        _factorY = ShapeTexture.height / CountY;

        _offset = SizeCube;
        //_offset = PrefabCube.transform.localScale.x;

        GenerateTargets();

        //RendererBackgroundTopBase.material.mainTexture = TextureBackgroundTopBase;
        //RendererBackgroundTopBase.material.SetTexture("_EmissionMap", TextureBackgroundTopBase);

        //RendererBackgroundBottomBase.sharedMaterial.mainTexture = TextureBackgroundTopBase;
        //if (TextureBackgroundTopMoving != null)
        //{
        //    RendererBackgroundTopMoving.gameObject.SetActive(true);
        //    RendererBackgroundTopMoving.TargetRenderer.material.SetTexture("_BumpMap", TextureBackgroundTopMoving);
        //    RendererBackgroundTopMoving.TargetRenderer.material.SetTexture(0, TextureBackgroundTopMoving);
        //    RendererBackgroundTopMoving.Speed = Speed;
        //    RendererBackgroundTopMoving.Direction = Direction;
        //}
        //else
        //{
        //    RendererBackgroundTopMoving.gameObject.SetActive(false);
        //}
    }

    private void GenerateTargets()
    {
        float posY, posX;
        CountCube = 0;

        for (int y = 0; y < CountY; y++)
        {
            posY = StartPosY + y * _offset;
            posX = -(CountX * _offset / 2) + StartPosX;

            for (int x = 0; x < CountX; x++)
            {
                Color color = ShapeTexture.GetPixel(GetCoordPixel(x, _factorX), GetCoordPixel(y, _factorY));

                if (color.a >=.5f)
                {
                    Cube cube = Instantiate(PrefabCube, new Vector3(posX, posY, StartPosZ), Quaternion.identity, transform);
                    cube.Init(color, SizeCube);
                    CountCube++;
                }

                posX += _offset;
            }
        }
    }

    private int GetCoordPixel(int coord, float factor)
    {
        return (int)(coord * factor + factor / 2);
        //return (int)(coord * factor + factor / 2);
    }
}
