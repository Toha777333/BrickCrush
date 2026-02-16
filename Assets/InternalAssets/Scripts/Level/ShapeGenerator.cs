using System.Collections.Generic;
using System.IO;
using UnityEngine;

public class ShapeGenerator : MonoBehaviour
{
    private Cube PrefabCube => GameController.Controller.Config.PrefabCube;

    public int CountCube { get; private set; }

    [Space]
    public Texture2D ShapeTexture;

    public float StartPosY = 0;
    public float StartPosX = 0;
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

        GenerateTargets();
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

                if (color.a >= .5f)
                {
                    Cube cube = Instantiate(PrefabCube, new Vector3(posX, posY, 0), Quaternion.identity, transform);
                    cube.Init(color, SizeCube);
                    CountCube++;
                }

                posX += _offset;
            }
        }
    }

    #region Генерация текстового файла с данными уровня
    public void Generate()
    {
        List<uint> colors = CalculatePixelColor();

        PixelDataContainer container = new PixelDataContainer
        {
            StartY = Utils.Round(this.StartPosY),
            StartX = Utils.Round(this.StartPosX),
            SizeX = Utils.Round(this.CountX),
            SizeY = Utils.Round(this.CountY),
            SizePixel = SizeCube,

            Colors = colors,
        };

        SaveToFile(container, gameObject.name + ".json");
    }

    /// <summary>
    /// Создаем массив цветов пикселей
    /// </summary>
    private List<uint> CalculatePixelColor()
    {
        _factorX = ShapeTexture.width / CountX;
        _factorY = ShapeTexture.height / CountY;

        _offset = SizeCube;

        Color32[] pixels = ShapeTexture.GetPixels32();
        int width = ShapeTexture.width;

        var result = new List<uint>();

        for (int y = 0; y < CountY; y++)
        {
            float posY = StartPosY + y * _offset;
            float posXStart = -(CountX * _offset / 2f) + StartPosX;

            for (int x = 0; x < CountX; x++)
            {
                int pixelX = GetCoordPixel(x, _factorX);
                int pixelY = GetCoordPixel(y, _factorY);

                Color32 color = pixels[pixelY * width + pixelX];

                if (color.a < 128) // вместо 0.5f
                {
                    result.Add(0);
                    continue;
                }
                else
                {
                    result.Add(Utils.PackColor(color));
                }

                float posX = posXStart + x * _offset;
            }
        }

        return result;
    }

    public void SaveToFile(PixelDataContainer data, string fileName)
    {

        string json = JsonUtility.ToJson(data, true);
        string path = GetFilePath(fileName);

        File.WriteAllText(path, json);
#if UNITY_EDITOR
        Debug.Log($"PixelData saved to: {path}");
#endif
    }

    private static string GetFilePath(string fileName)
    {
        Directory.CreateDirectory(Directory.GetCurrentDirectory() + "/Levels");
        return Path.Combine("Levels", fileName);
    }
    #endregion

    private int GetCoordPixel(int coord, float factor)
    {
        return (int)(coord * factor + factor / 2);
    }
}
