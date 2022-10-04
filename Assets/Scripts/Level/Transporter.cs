using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Transporter : MonoBehaviour
{
    public Renderer TargetRenderer;
    public float Direction = 0;
    private Vector2 _offset = Vector2.zero;

    [Space]
    public Transform TargetTransform;
    public Vector3 MinPosition;
    public Vector3 MaxPosition;

    private float _currentSpeed = 0;

    public void UpdateSpeed()
    {
        _currentSpeed = Direction * DataController.TreadmillSpeed;
    }

    public void UpdatePosition()
    {
        if(DataController.TreadmillSize < 0)
        {
            gameObject.SetActive(false);
        }
        else
        {
            gameObject.SetActive(true);

            TargetTransform.localPosition = Vector3.Lerp(MinPosition, MaxPosition, DataController.TreadmillSize);
        }
    }

    void Update()
    {
        _offset.y += _currentSpeed * Time.unscaledDeltaTime;
        TargetRenderer.material.mainTextureOffset = _offset;
    }

    //private void OnCollisionStay(Collision collision)
    //{
    //    if (collision.transform.tag == Irlix.Constants.TAG_CUBE)
    //    {
    //        collision.transform.GetComponent<Cube>().RbCube.AddForce(_currentSpeed*10, 2, 0);
    //    }
    //}
}
