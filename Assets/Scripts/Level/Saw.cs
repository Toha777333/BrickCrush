using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Saw : MonoBehaviour
{
    public Transform TrArrow;

    private Vector3 _targetDirection;
    private bool _isStart;
    private int _countTrigger = 0;

    private float _speedSawMax;
    private float _speedSawMin;
    private float _speedChangesTime;

    private float _currentSpeed;

    public void Init()
    {
        _isStart = false;
        transform.localScale = Vector3.one * GameData.SizeSaw;

        _speedSawMax = GameController.Controller.Config.SpeedSawMax;
        _speedSawMin = GameController.Controller.Config.SpeedSawMin;
        _speedChangesTime = (_speedSawMax - _speedSawMin) /  GameController.Controller.Config.SpeedChangesTime;
        _currentSpeed = _speedSawMax;
    }

    public void StartInDirection(Vector3 direction)
    {
        _isStart = true;
        _targetDirection = direction;
    }

    void FixedUpdate()
    {
        if (!_isStart)
            return;

        Moving();
    }

    private void Moving()
    {
        transform.Translate(_targetDirection * GetSpeed() * Time.fixedDeltaTime);

        //if (_countTrigger == 0)
        //    transform.Translate(_targetDirection * _speedSaw * Time.fixedDeltaTime);
        //else
        //    transform.Translate(_targetDirection * _speedSawOverObstacles * Time.fixedDeltaTime);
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
            if (_currentSpeed > _speedSawMin)
            {
                _currentSpeed = _speedSawMin;
            }
        }

        _currentSpeed = Mathf.Clamp(_currentSpeed, _speedSawMin, _speedSawMax);

        return _currentSpeed;
    }

    private void OnCollisionEnter(Collision collision)
    {
        string collisionTag = collision.transform.tag;

        if (collisionTag == Irlix.Constants.TAG_WALL)
        {

            Vector3 point = collision.contacts[0].point;

            point -= transform.position;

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
        }

        if (collisionTag == Irlix.Constants.TAG_PLAYER)
        {
            Vector3 point = collision.contacts[0].point;
            point -= transform.position;
            _targetDirection = point * -1;
        }

        if (collisionTag == Irlix.Constants.TAG_CORNER)
        {
            Vector3 point = collision.contacts[0].point;
            point -= transform.position;
            _targetDirection = point * -1;
        }

    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag(Irlix.Constants.TAG_CUBE))
        {
            _countTrigger++;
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
