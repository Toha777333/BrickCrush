using TMPro;
using UnityEngine;
using YG;

public class PanelResult : MonoBehaviour
{
    public GameObject GoPanelRestartLevel;
    public GameObject GoTitleRestartLevel;
    public Animator AnimatorPanelRestartLevel;
    
    public GameObject GoPanelNextLevel;
    public Animator AnimatorPanelNextLevel;

    public TMP_Text TextResult;

    public void Show(float result, bool isRestart, bool isLose)
    {
        gameObject.SetActive(true);
        TextResult.text = Mathf.Floor(result).ToString();

        if (isRestart)
        {
            GoPanelRestartLevel.SetActive(true);
            GoPanelNextLevel.SetActive(false);

            if(isLose)
                GoTitleRestartLevel.SetActive(true);
            else
                GoTitleRestartLevel.SetActive(false);
        }
        else
        {
            GoPanelRestartLevel.SetActive(false);
            GoPanelNextLevel.SetActive(true);
        }

       // Invoke("Hide", 2);
    }

    public void Hide()
    {
        gameObject.SetActive(false);
    }

    public void OnClickRestart()
    {
        ShowAdv();
        Hide();
    }

    public void OnClickNext()
    {
        ShowAdv();
        Hide();
    }

    public void ShowAdv()
    {
        YG2.InterstitialAdvShow();
    }
}
