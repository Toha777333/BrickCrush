using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Level : MonoBehaviour
{
    public Transform PointSpawnSaw;

    private Vector3 _startClicViewport;

    public int _countSaw;
    private Saw _currentSaw;
    private bool _isSawToPlatform;

    public void Init()
    {
        _countSaw = GameData.CountMaxSaw;
        _isSawToPlatform = false;
        SpawnSaw();
    }

    void Update()
    {
        if (!_isSawToPlatform)
            return;

        if (Input.GetMouseButtonDown(0))
        {
            _startClicViewport = Camera.main.ScreenToViewportPoint(Input.mousePosition);
        }

        if (Input.GetMouseButton(0))
        {
            Vector3 viewport = Camera.main.ScreenToViewportPoint(Input.mousePosition);
            _currentSaw.TrArrow.LookAt((_startClicViewport - viewport).normalized + _currentSaw.transform.position, Vector3.forward);
        }

        if (Input.GetMouseButtonUp(0))
        {
            Vector3 viewport = Camera.main.ScreenToViewportPoint(Input.mousePosition);
            _currentSaw.StartInDirection((_startClicViewport - viewport).normalized);
            _isSawToPlatform = false;
            _currentSaw.TrArrow.LookAt(Vector3.forward + _currentSaw.transform.position);

            Invoke("SpawnSaw", 0.5f);
        }
    }

    private void SpawnSaw()
    {
        if (_countSaw <= 0)
            return;

        Saw saw = GameController.Controller.Config.ListSaws[GameData.IndexCurrentSaw];

        _currentSaw = Instantiate(
            saw, 
            PointSpawnSaw.position + new Vector3(0, saw.transform.localScale.x/2, 0), 
            Quaternion.identity, 
            PointSpawnSaw);

        _countSaw--;
        _isSawToPlatform = true;
        _currentSaw.Init();
    }
}
