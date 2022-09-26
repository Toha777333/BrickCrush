using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Saw : MonoBehaviour
{
    public Transform TrArrow;

    public float Speed = 10f;
    public float Speed2 = 1;

    private Vector3 _targetDirection;
    private bool _isStart;
    private int _countTrigger = 0;

    public void Init()
    {
        _isStart = false;
        transform.localScale = Vector3.one * GameData.SizeSaw;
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
        if (_countTrigger == 0)
            transform.Translate(_targetDirection * Speed * Time.fixedDeltaTime);
        else
            transform.Translate(_targetDirection * ((Speed / _countTrigger) / 2) * Time.fixedDeltaTime);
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
