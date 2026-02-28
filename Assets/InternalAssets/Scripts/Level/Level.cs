using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class Level : MonoBehaviour
{
    //public ShapeGenerator GeneratorShape;
    public Transform PointSpawnSaw;
    public Crusher Crusher;

    [Space]
    public Image SawIcon;
    public TMP_Text TextCountSaw;

    [Space]
    public List<Transporter> ListTransporter;

    private Vector3 _startClicViewport;

    private int _countSaw;
    private int _countLiveSaw;
    private float _countKnockCubes;
    private Saw _currentSaw;
    private bool _isSawToPlatform;
    private bool _isStartInput;
    private int _countSawTriggerCube;
    private bool _isEndLevel;

    private PixelDataContainer _levelData;
    private int _countCube;

    private Transform _parrentCube;
    private Transform _parrentSaw;

    public void Init(string levelDataJson)
    {
        if (_parrentCube != null)
        {
            Destroy(_parrentCube.gameObject);
            _parrentCube = null;
        }

        if (_parrentSaw != null)
        {
            Destroy(_parrentSaw.gameObject);
            _parrentSaw = null;
        }

        _parrentCube = Instantiate(new GameObject("parrentPixels"), transform).transform;
        _parrentSaw = Instantiate(new GameObject("parrentSaw"), transform).transform;

        _levelData = JsonUtility.FromJson<PixelDataContainer>(levelDataJson);

        _isSawToPlatform = false;
        _isStartInput = false;
        _isEndLevel = false;
        _countLiveSaw = 0;
        _countSawTriggerCube = 0;

        SpawnPixels();
        _countKnockCubes = (int)(_countCube *0.01f);

        Crusher.Init();

        SetMaxCountSaw();
        UpdateSawIcon();

        UpdateTransporterSpeed();
        UpdateTransporterSize();
    }

    public void StartGame()
    {
        SetMaxCountSaw();

        Invoke("SpawnSaw", 0.5f);
    }

    public void UpdateSawIcon()
    {
        SawIcon.sprite = DataController.CurrentSkinSaw.Icon;
    }

    public void SetMaxCountSaw()
    {
        _countSaw = DataController.CountSaw;
        UpdateTextCountSaw();

    }

    public void UpdateTextCountSaw()
    {
        TextCountSaw.text = _countSaw.ToString();
    }

    public void UpdateTransporterSpeed()
    {
        foreach (Transporter tr in ListTransporter)
            tr.UpdateSpeed();
    }

    public void UpdateTransporterSize()
    {
        foreach (Transporter tr in ListTransporter)
            tr.UpdateSize();
    }

    void Update()
    {
        if (!_isSawToPlatform)
            return;

        if (Input.GetMouseButtonDown(0))
        {
            _startClicViewport = Camera.main.ScreenToViewportPoint(Input.mousePosition);
            _isStartInput = true;
            _currentSaw.TrArrow.gameObject.SetActive(true);
        }

        if (Input.GetMouseButton(0) && _isStartInput)
        {
            Vector3 viewport = Camera.main.ScreenToViewportPoint(Input.mousePosition);
            _currentSaw.TrArrow.LookAt((_startClicViewport - viewport).normalized + _currentSaw.transform.position, Vector3.forward);
        }

        if (Input.GetMouseButtonUp(0) && _isStartInput)
        {
            _isStartInput = false;

            Vector3 viewport = Camera.main.ScreenToViewportPoint(Input.mousePosition);
            _currentSaw.TrArrow.LookAt(Vector3.forward + _currentSaw.transform.position);
            _currentSaw.TrArrow.gameObject.SetActive(false);

            if (_startClicViewport == viewport)
                return;

            _currentSaw.StartInDirection((_startClicViewport - viewport).normalized);
            _isSawToPlatform = false;

            Invoke("SpawnSaw", 0.5f);
        }
    }

    private void SpawnPixels()
    {
        float posY, posX;
        _countCube = 0;
        int indexPixel = -1;

        for (int y = 0; y < _levelData.SizeY; y++)
        {
            posY = _levelData.StartY + y * _levelData.SizePixel;
            posX = -(_levelData.SizeX * _levelData.SizePixel / 2) + _levelData.StartX;

            for (int x = 0; x < _levelData.SizeX; x++)
            {
                indexPixel++;
                Color32 color = Utils.UnpackColor(_levelData.Colors[indexPixel]);

                if (color.a >= .5f)
                {
                    Cube cube = Instantiate(GameController.Controller.Config.PrefabCube, new Vector3(posX, posY, 0), Quaternion.identity, _parrentCube);
                    cube.Init(color, _levelData.SizePixel);
                    _countCube++;
                }

                posX += _levelData.SizePixel;
            }
        }
    }

    private void SpawnSaw()
    {
        if (_countSaw <= 0)
            return;

        //Saw saw = GameController.Controller.Config.ListSkinSaw[GameData.IndexCurrentSaw].Prefab;

        _currentSaw = Instantiate(
            DataController.CurrentSkinSaw.Prefab, 
            PointSpawnSaw.position + new Vector3(0, DataController.SizeSaw / 2, 0), 
            Quaternion.identity,
            _parrentSaw);

        _countSaw--;
        _countLiveSaw++;
        UpdateTextCountSaw();
        _isSawToPlatform = true;
        _currentSaw.Init();
    }

    public void DestroySaw()
    {
        _countLiveSaw--;

        if(_countLiveSaw + _countSaw <= 0)
        {
            _isEndLevel = true;

            GameController.Controller.LoseLevel();
        }
    }

    public void KnockCubes()
    {
        _countKnockCubes++;
        GameController.Controller.UiController.PlGame.UpdateProgressLevel(_countKnockCubes / _countCube);

        if (_countKnockCubes >= _countCube)
            GameController.Controller.NextLevel();
    }

    public void StartTriggetCube()
    {
        if (_isEndLevel)
            return;

        _countSawTriggerCube++;

        GameController.Controller.SoundController.StartCrush();
    }

    public void StopTriggetCube()
    {
        if (_isEndLevel)
            return;

        _countSawTriggerCube--;

        if (_countSawTriggerCube <= 0)
            GameController.Controller.SoundController.StopCrush();
    }


}
