using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TextureMovement : MonoBehaviour
{
    public Renderer TargetRenderer;
    public float Speed;
    public Vector2 Direction;

    private Vector2 _offset = Vector2.zero;

    void Update()
    {
        _offset += Direction * Speed * Time.unscaledDeltaTime;
        TargetRenderer.material.mainTextureOffset = _offset;
    }
}
