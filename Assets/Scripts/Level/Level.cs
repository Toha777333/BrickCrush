using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Level : MonoBehaviour
{
    public ShapeGenerator GeneratorShape;
    public Transform PointSpawnSaw;
    public Crusher Crusher;

    [Space]
    public List<Transporter> ListTransporter;

    private Vector3 _startClicViewport;

    private int _countSaw;
    private Saw _currentSaw;
    private bool _isSawToPlatform;
    private bool _isStartInput;

    public void Init()
    {
        _isSawToPlatform = false;
        GeneratorShape.Init();
        Crusher.Init();
        _isStartInput = false;

        UpdateTransporterSpeed();
        UpdateTransporterSize();
    }

    public void StartGame()
    {
        _countSaw = DataController.CountSaw;

        Invoke("SpawnSaw", 0.5f);
    }


    public void UpdateTransporterSpeed()
    {
        foreach (Transporter tr in ListTransporter)
            tr.UpdateSpeed();
    }

    public void UpdateTransporterSize()
    {
        foreach (Transporter tr in ListTransporter)
            tr.UpdatePosition();
    }

    void Update()
    {
        if (!_isSawToPlatform)
            return;

        if (Input.GetMouseButtonDown(0))
        {
            _startClicViewport = Camera.main.ScreenToViewportPoint(Input.mousePosition);
            _isStartInput = true;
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

            if (_startClicViewport == viewport)
                return;

            _currentSaw.StartInDirection((_startClicViewport - viewport).normalized);
            _isSawToPlatform = false;

            Invoke("SpawnSaw", 0.5f);
        }
    }

    private void SpawnSaw()
    {
        if (_countSaw <= 0)
            return;

        //Saw saw = GameController.Controller.Config.ListSkinSaw[GameData.IndexCurrentSaw].Prefab;

        _currentSaw = Instantiate(
            GameController.Controller.Config.ListSkinSaw[GameData.IndexCurrentSaw].Prefab, 
            PointSpawnSaw.position + new Vector3(0, DataController.SizeSaw / 2, 0), 
            Quaternion.identity, 
            PointSpawnSaw);

        _countSaw--;
        _isSawToPlatform = true;
        _currentSaw.Init();
    }
}
