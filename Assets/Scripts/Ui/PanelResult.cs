using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class PanelResult : MonoBehaviour
{
    public TMP_Text TextResult;

    public void Show(float result)
    {
        TextResult.text = Mathf.Floor(result).ToString();
        gameObject.SetActive(true);

        Invoke("Hide", 2);
    }

    public void Hide()
    {
        gameObject.SetActive(false);
    }
}
