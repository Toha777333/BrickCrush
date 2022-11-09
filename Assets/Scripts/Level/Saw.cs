using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Saw : MonoBehaviour
{
    public Transform TrArrow;
    public Rigidbody RbSaw;
    public Collider CoSaw;
    public RotateUtility RotateSaw;

    [Space]
    public Transform PrefabEffectDestroy;

    private Vector3 _targetDirection;
    private bool _isStart;
    private int _countTrigger = 0;

    private float _speedSawMax;
    private float _speedChangesTime;

    private float _currentSpeed;
    private float _currentSize;
    private float _currentSawHP;

    private Transform _transform;

    private bool _isColision;
    private bool _isTrigger;

    public void Init()
    {
        _isStart = false;
        _isTrigger = false;
        _transform = transform;
        CoSaw.enabled = false;

        _currentSize = DataController.SizeSaw;
        //transform.localScale = Vector3.one * _currentSize;

       // RotateSaw.Speed = GameController.Controller.Config.SawSpeedRotation;
        _speedSawMax = GameController.Controller.Config.SpeedSawMax;
        _currentSawHP = GameController.Controller.Config.SawHP;
        _speedChangesTime = _speedSawMax /  GameController.Controller.Config.SpeedChangesTime;
        _currentSpeed = _speedSawMax;
        SetSize();
        TrArrow.gameObject.SetActive(false);
        //SetHP();
    }

    public void UpdateSizeSaw()
    {
        Vector3 pos = transform.position;
        pos.y += (DataController.SizeSaw - _currentSize) / 2;
        transform.position = pos;
        _currentSize = DataController.SizeSaw;
        SetSize();
    }

    public void StartInDirection(Vector3 direction)
    {
        CoSaw.enabled = true;
        _isStart = true;
        _targetDirection = direction;
    }

    private void SetSize()
    {
        _transform.localScale = Vector3.one * _currentSize;

        if (_currentSize < GameController.Controller.Config.DestroySizeSaw)
        {
            DestroySaw();
        }
    }

    //private void SetHP()
    //{
    //    RotateSaw.Speed = 50 + Mathf.Lerp(0, GameController.Controller.Config.SawSpeedRotation, _currentSawHP / GameController.Controller.Config.SawHP);

    //    if (_currentSawHP < 0)
    //    {
    //        CoSaw.enabled = false;
    //        RbSaw.constraints = RigidbodyConstraints.None;
    //        RbSaw.useGravity = true;
    //        RbSaw.angularVelocity = new Vector3(30,30,30);
    //        RbSaw.AddForce(-Vector3.forward * 20, ForceMode.Impulse);
    //        RotateSaw.Speed = 0;
    //        _isStart = false;
    //        Invoke("DestroySaw", 5f);
    //    }
    //}

    public void StartTriggetCube()
    {
        GameController.Controller.LevelController.CurrentLevel.StartTriggetCube();
    }

    public void StopTriggetCube()
    {
        GameController.Controller.LevelController.CurrentLevel.StopTriggetCube();
    }

    private void DestroySaw()
    {
        Debug.Log($"{Time.time} DestroySaw");
        GameController.Controller.LevelController.CurrentLevel.DestroySaw();
        StopTriggetCube();

        if(PrefabEffectDestroy!=null)
            Instantiate(PrefabEffectDestroy, _transform.position, Quaternion.identity, _transform.parent);

        Destroy(gameObject);
    }

    void FixedUpdate()
    {
        if (!_isStart)
            return;

        Moving();

        if(_countTrigger > 0)
        {
            _currentSize -= GameController.Controller.Config.DestructionSaw * Time.fixedDeltaTime;
            SetSize();

            if (!_isTrigger)
            {
                _isTrigger = true;
                StartTriggetCube();
            }
            //_currentSawHP -= GameController.Controller.Config.DestructionRate * Time.fixedDeltaTime;
            //SetHP();
        }
        else
        {
            if (_isTrigger)
            {
                _isTrigger = false;
                StopTriggetCube();
            }
        }

        if (_transform.position.sqrMagnitude > 500)
            DestroySaw();
        _isColision = false;
    }

    private void Moving()
    {
        _transform.Translate(_targetDirection * GetSpeed() * Time.fixedDeltaTime);
    }

    private float GetSpeed()
    {
        if (_countTrigger == 0)
        {
            if (_currentSpeed < _speedSawMax)
            {
                _currentSpeed += _speedChangesTime * Time.fixedDeltaTime;
            }
        }
        else
        {
            if (_currentSpeed > DataController.MinSpeedSaw)
            {
                _currentSpeed = DataController.MinSpeedSaw;
            }
        }

        _currentSpeed = Mathf.Clamp(_currentSpeed, DataController.MinSpeedSaw, _speedSawMax);

        return _currentSpeed;
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (_isColision)
            return;

        string collisionTag = collision.transform.tag;

        if (collisionTag == Irlix.Constants.TAG_WALL)
        {
            Vector3 point = collision.contacts[0].point;

            point -= _transform.position;

            if (point.x > 0)
            {
                _targetDirection.x *= -1;
            }
            else if (point.x < 0)
            {
                _targetDirection.x *= -1;
            }
            else if (point.y > 0)
            {
                _targetDirection.y *= -1;
            }
            else if (point.y < 0)
            {
                _targetDirection.y *= -1;
            }
            _isColision = true;
        }

        if (collisionTag == Irlix.Constants.TAG_PLAYER)
        {
            Vector3 point = collision.contacts[0].point;
            point -= _transform.position;
            _targetDirection = point * -1;
            _isColision = true;
         //   Debug.Log($"{Time.time} / {_targetDirection}/  TAG_PLAYER - {name}");
            _targetDirection.z = 0;
            _targetDirection = _targetDirection.normalized;
        }

        if (collisionTag == Irlix.Constants.TAG_CORNER)
        {
            Vector3 point = collision.contacts[0].point;
            point -= _transform.position;
            _targetDirection = point * -1;
            _isColision = true;
           // Debug.Log($"{Time.time} / {_targetDirection}/  TAG_CORNER - {name}");
            _targetDirection.z = 0;
            _targetDirection = _targetDirection.normalized;
        }

    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag(Irlix.Constants.TAG_CUBE))
        {
            _countTrigger++;
        }
        if (other.CompareTag(Irlix.Constants.TAG_CRUSHER))
        {
            DestroySaw();
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag(Irlix.Constants.TAG_CUBE))
        {
            _countTrigger--;
        }
    }
}
