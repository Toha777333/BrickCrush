using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RotateUtility : MonoBehaviour
{
    public Transform Target;

    public float Speed = 1;
    public Vector3 Direction;

    private void FixedUpdate()
    {
        Target.Rotate(Direction * Speed * Time.fixedDeltaTime);
    }
}
