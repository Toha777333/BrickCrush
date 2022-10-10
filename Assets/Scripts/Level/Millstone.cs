using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Millstone : MonoBehaviour
{
    public Transform TrJoint;
    public float MinSize = 1;
    public float MaxSize = 1.4f;
    public float SpeedChangeSizeUp = 5f;
    public float SpeedChangeSizeDown = 5f;
    public List<Transform> ListPointsSpawn;

    private float _currentSize = 1;

    private float[] _sizeVariants;

    private void Awake()
    {
        _sizeVariants = new float[4];
        _sizeVariants[0] = MinSize;

        float temp = (MaxSize - MinSize)/3;
        _sizeVariants[1] = MinSize + temp;
        _sizeVariants[2] = MinSize + (temp*2);

        _sizeVariants[3] = MaxSize;

    }

    public void UpdateScale(int value)
    {
        var tempSize = _sizeVariants[Mathf.Clamp(value, 0, 3)];

        if (_currentSize == tempSize)
            return;

        TrJoint.localScale = Vector3.one * GetSize(value);
    }

    private float GetSize(float value)
    {
        if (_currentSize < value)
            _currentSize += SpeedChangeSizeUp * Time.fixedDeltaTime;
        else
            _currentSize -= SpeedChangeSizeDown * Time.fixedDeltaTime;

        _currentSize = Mathf.Clamp(_currentSize, MinSize, MaxSize);

        return _currentSize;
    }
}
