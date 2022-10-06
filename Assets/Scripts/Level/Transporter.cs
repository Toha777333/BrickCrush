using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Transporter : MonoBehaviour
{
    public bool IsConstantSize = false;
    public float DefaultSize = 1;
    public Transform TargetTransform;
    public Renderer TargetRenderer;

    private float _currentSpeed;
   
    private Vector2 _offset = Vector2.zero;


    public void UpdateSpeed()
    {
        _currentSpeed = -DataController.TreadmillSpeed;
    }

    public void UpdateSize()
    {
        if (DataController.TreadmillSize < 0)
        {
            gameObject.SetActive(false);
        }
        else
        {
            if (IsConstantSize)
            {
                TargetRenderer.material.mainTextureScale = new Vector2(1, DefaultSize);
                return;
            }

            gameObject.SetActive(true);

            TargetTransform.localScale = new Vector3(DataController.TreadmillSize, TargetTransform.localScale.y, TargetTransform.localScale.z);
            TargetRenderer.material.mainTextureScale = new Vector2(1, DataController.TreadmillSize);
        }
    }

    void Update()
    {
        _offset.y += _currentSpeed * Time.unscaledDeltaTime;
        TargetRenderer.material.mainTextureOffset = _offset;
    }
}
