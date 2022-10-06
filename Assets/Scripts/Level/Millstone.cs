using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Millstone : MonoBehaviour
{
    public Transform TrJoint;
    public float MinSize = 1;
    public float MaxSize = 1.4f;
    public float SpeedChangeSize = 5f;
    public List<Transform> ListPointsSpawn;

    private float _currentSize = 1;

    public void UpdateScale(float scale)
    {
        TrJoint.localScale = Vector3.one * GetSize(MinSize + scale);
    }

    private float GetSize(float size)
    {
        if (_currentSize < size)
            _currentSize += SpeedChangeSize * Time.fixedDeltaTime;
        else
            _currentSize -= SpeedChangeSize * Time.fixedDeltaTime;

        _currentSize = Mathf.Clamp(_currentSize, MinSize, MaxSize);

        return _currentSize;
    }
}
