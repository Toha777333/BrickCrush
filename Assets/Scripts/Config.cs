using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "Config", menuName = "Irlix/Config")]
public sealed class Config : ScriptableObject
{
    [Header("Кубики")]
    public Cube PrefabCube;
    public float CubeDurability = 10;

    [Header("Пилы")]
    public List<Saw> ListSaws;
    public AnimationCurve SawDamageCurve;
    public AnimationCurve SawHealthCurve;

    [Header("Уровни")]
    public List<Level> ListLevels;

    [Space]
    public LayerMask LayerPlayer;
    public LayerMask LayerWall;
    public LayerMask LayerCube;

}
