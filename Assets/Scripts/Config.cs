using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "Config", menuName = "Irlix/Config")]
public sealed class Config : ScriptableObject
{
    public Transform PrefabCube;

    public LayerMask LayerPlayer;
    public LayerMask LayerWall;
    public LayerMask LayerCube;

}
