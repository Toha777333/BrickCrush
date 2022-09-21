using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class ShimmeringTextColors : MonoBehaviour
{
    public TMP_Text Target;

    public Color ColorOne;
    public Color ColorTwo;

    public AnimationCurve ColorCurve;

    void Update()
    {
        Target.color = Color.Lerp(ColorOne, ColorTwo, ColorCurve.Evaluate(Time.time));
    }
}
