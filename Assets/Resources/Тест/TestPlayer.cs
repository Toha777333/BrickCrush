using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TestPlayer : MonoBehaviour
{
    public Rigidbody RbPlayer;
    public Transform TrArrow;

    public float Speed = 10f;
    public float Speed2 = 1;
    public Vector3 TargetVector;

    private bool _isStart;
    private Vector3 _startClickPosition;
    private Vector3 _startClicViewport;

    public int CountTrigger = 0;

    private void Start()
    {
        _isStart = false;
        //TargetVector = new Vector3(1,1,0);
        // RbPlayer.AddForce(TargetVector * Speed, ForceMode.Impulse);
    }

    void Update()
    {
        //if (_isStart)
        //    return;

        if (Input.GetMouseButtonDown(0))
        {
            _startClickPosition = Camera.main.ScreenToViewportPoint(Input.mousePosition);
            _startClicViewport = Camera.main.ScreenToViewportPoint(Input.mousePosition);
            //Debug.Log(_startClickPosition);
        }

        if (Input.GetMouseButton(0))
        {
            Vector3 viewport = Camera.main.ScreenToViewportPoint(Input.mousePosition);
            //Debug.Log($"{_startClicViewport} - {viewport} = {_startClicViewport - viewport} /// {(_startClicViewport - viewport).normalized}");
            TrArrow.LookAt((_startClicViewport - viewport).normalized + transform.position, Vector3.forward);
            //Debug.Log($"{(_startClickPosition - Camera.main.ScreenToViewportPoint(Input.mousePosition)).magnitude} -- {(_startClickPosition - Camera.main.ScreenToViewportPoint(Input.mousePosition)).sqrMagnitude}");
        }

        if (Input.GetMouseButtonUp(0))
        {
            Vector3 viewport = Camera.main.ScreenToViewportPoint(Input.mousePosition);
            //TrArrow.LookAt((_startClicViewport - viewport) + transform.position, Vector3.forward);
            TargetVector = (_startClicViewport - viewport).normalized;
           // Debug.Log(Camera.main.ScreenToViewportPoint(Input.mousePosition));
            _isStart = true;
            TrArrow.LookAt(Vector3.forward + transform.position);
            // TrArrow.gameObject.SetActive(false);
        }

    }

    void FixedUpdate()
    {
        if (!_isStart)
            return;

        MovementLogic();
    }

    private void MovementLogic()
    {
        if (CountTrigger == 0)
            transform.Translate(TargetVector * Speed * Time.fixedDeltaTime);
        else
            transform.Translate(TargetVector * ((Speed / CountTrigger) / 2) * Time.fixedDeltaTime);

        //float moveHorizontal = Input.GetAxis("Horizontal");

        // Vector3 movement = new Vector3(moveHorizontal, 0f, 0f);

        //RbPlayer.velocity = Vector3.zero;
        //Debug.Log(RbPlayer.velocity); 
        //RbPlayer.velocity = TargetVector * Speed;
        //RbPlayer.AddForce(TargetVector * Speed);

        //RbPlayer.MovePosition(TargetVector * Speed);
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.transform.tag == Irlix.Constants.TAG_WALL)
        {

            Vector3 point = collision.contacts[0].point;
            //Debug.Log($"Player OnCollisionEnter {point} --- {point - transform.position}");

            point = point - transform.position;

            if (point.x > 0)
            {
                TargetVector.x *= -1;
            }
            if (point.x < 0)
            {
                TargetVector.x *= -1;
            }
            if (point.y > 0)
            {
                TargetVector.y *= -1;
            }
            if (point.y < 0)
            {
                TargetVector.y *= -1;
            }
        }
        else
        {
            //Debug.Log($"Player OnTriggerEnter");
            //CountTrigger++;
        }

    }

    private void OnCollisionExit(Collision collision)
    {
        //if (collision.transform.tag == Irlix.Constants.TAG_CUBE)
        //{
        //    Debug.Log($"Player OnTriggerExit");
        //    CountTrigger--;
        //}
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.tag == Irlix.Constants.TAG_CUBE)
        {
           // Debug.Log($"Player OnTriggerEnter");
            CountTrigger++;
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.tag == Irlix.Constants.TAG_CUBE)
        {
           // Debug.Log($"Player OnTriggerExit");
            CountTrigger--;
        }
    }
}
